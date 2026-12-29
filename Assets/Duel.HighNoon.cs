using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Halfstep;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1001", Justification = "Unity owns the component. CloseRoom and OnDestroy dispose the room link.")]
public sealed partial class Duel
{
    const byte Hello = 3, Gear = 4, Ready = 5, Begin = 6, Continue = 7;
    const byte Protocol = 1;
    HighNoonLobby lobby;
    HighNoonLink link;
    HighNoonRound onlineRound;
    Tuning sharedGear;
    string noonAction, opponent;
    bool privateRoom, sentHello, hasGear, peerSable, ready, peerReady, peerNext, leaving;
    int roundId, seriesWins, seriesLosses;
    byte offer;
    float startAt, lastFrame, continueAt;
    Fighter predicted;
    FighterPose previousLocal, currentLocal;
    float localSnapTime;

    internal bool Online => onlineRound != null;
    internal int NoonPing => link?.PingMs ?? -1;
    internal bool WaitingForPeer { get; private set; }
    internal Fighter LocalView => predicted ?? Rules.Player;

    void InitHighNoon()
    {
        lobby = gameObject.AddComponent<HighNoonLobby>();
        lobby.Init(loadout, posters);
        lobby.Choose = action => noonAction = action;
    }

    bool UpdateHighNoon()
    {
        var action = noonAction;
        noonAction = null;
        if (!privateRoom)
        {
            if (action != "noon" || !Choosing) return false;
            privateRoom = true;
            loadout.gameObject.SetActive(false);
            lobby.Open(loadout.Sable, Environment.GetEnvironmentVariable("HALFSTEP_RELAY") ?? "");
            return true;
        }

        bool escape = cancel.WasPressedThisFrame() && !lobby.Editing;
        if (action == "mainMenu" && link != null) CloseRoom(null);
        if (link == null)
        {
            if (escape || action is "back" or "mainMenu")
            {
                privateRoom = false;
                lobby.Hide();
                loadout.gameObject.SetActive(true);
            }
            else if (action is "create" or "join")
            {
                sharedGear = loadout.Choice.Preview();
                sharedGear.Easy = false;
                sharedGear.footwork = Footwork.Strafe;
                sharedGear.roundsToWin = 3;
                link = new HighNoonLink(action == "create", lobby.Code, lobby.Relay);
                hasGear = link.IsHost;
                lobby.Wait(link.IsHost ? "Opening private room..." : "Finding your rival...");
            }
            return true;
        }

        if (action == "back" || (!Online && escape))
        {
            CloseRoom(null);
            return true;
        }
        if (link.Error != null)
        {
            CloseRoom(link.Error);
            return true;
        }
        try
        {
            if (!sentHello && link.Connected)
            {
                sentHello = true;
                link.Send([Hello, Protocol, (byte)(lobby.Sable ? 1 : 0), .. Encoding.ASCII.GetBytes(lobby.PlayerName)]);
                if (link.IsHost) SendGear();
            }
            // Once both players continue, leave the next round's packets queued until it starts.
            while (!(WaitingForPeer && peerNext) && link.TryReceive(out var packet))
            {
                ReadRoom(packet);
                // A click belongs to the rules displayed before this frame's network updates.
                if (packet[0] == Gear && action == "ready")
                {
                    lobby.RequireReady();
                    action = null;
                }
            }
        }
        catch (InvalidDataException)
        {
            CloseRoom("Duel out of sync. Check that both players have the same build.");
            return true;
        }

        if (!Online)
        {
            // Hello and the first Gear can arrive on separate frames. Revision zero is valid.
            if (!hasGear) return true;
            if (link.IsHost && !ready && action is "weapon" or "skill" or "shield")
            {
                if (action == "weapon") sharedGear.CycleWeapon();
                if (action == "skill") sharedGear.QuickHands = !sharedGear.QuickHands;
                if (action == "shield") sharedGear.shields = !sharedGear.shields;
                peerReady = false;
                offer++;
                if (sentHello) SendGear();
            }
            if (action == "ready" && opponent != null)
            {
                ready = !ready;
                link.Send([Ready, offer, (byte)(ready ? 1 : 0)]);
            }
            if (link.IsHost && peerReady && ready)
            {
                link.Send([Begin, offer]);
                StartPrivateRound(true);
            }
            else if (link.Listening || opponent != null)
                lobby.Room(link.Code, link.IsHost, opponent, peerSable, ready, peerReady, sharedGear,
                    seriesWins, seriesLosses, NoonPing);
            return true;
        }

        if (!Rules.Finished && Time.unscaledTime - lastFrame > 10)
        {
            CloseRoom("Rival stopped responding. Create a new room to reconnect.");
            return true;
        }
        if (Rules.Finished && WaitingForPeer && peerNext)
        {
            if (Rules.MatchFinished)
            {
                if (Rules.PlayerWins > Rules.BotWins) seriesWins++;
                else seriesLosses++;
                WaitingForPeer = peerNext = leaving = false;
                onlineRound = null;
                hud.SetVisible(false);
                lobby.Room(link.Code, link.IsHost, opponent, peerSable, false, false, sharedGear,
                    seriesWins, seriesLosses, NoonPing);
            }
            else StartPrivateRound(false);
            return true;
        }
        if (leaving && (escape || action == "resume"))
        {
            leaving = false;
            lobby.Hide();
            if (!Rules.Finished) Focus(true);
            return true;
        }
        if (!leaving && (escape || choose.WasPressedThisFrame()))
        {
            leaving = true;
            input = default;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            lobby.ConfirmLeave();
        }
        return leaving;
    }

    void SendGear() => link.Send([Gear, offer, (byte)(sharedGear.RotateWeapons ? 3 : (int)sharedGear.Gun),
        (byte)(sharedGear.QuickHands ? 1 : 0), (byte)(sharedGear.shields ? 1 : 0)]);

    void ReadRoom(byte[] packet)
    {
        switch (packet)
        {
            case [Hello, Protocol, <= 1, ..] when opponent == null && packet.Length is >= 4 and <= 15:
                peerSable = packet[2] == 1;
                opponent = Encoding.ASCII.GetString(packet, 3, packet.Length - 3).Trim();
                if (opponent.Length == 0) throw new InvalidDataException();
                foreach (char c in opponent)
                    if (!char.IsAsciiLetterOrDigit(c) && c is not (' ' or '-' or '_')) throw new InvalidDataException();
                break;
            case [Gear, var revision, <= 3, <= 1, <= 1] when !Online && !link.IsHost && opponent != null:
                hasGear = true;
                if (ready) lobby.RequireReady();
                offer = revision;
                sharedGear.RotateWeapons = packet[2] == 3;
                sharedGear.Gun = sharedGear.RotateWeapons ? Weapon.Pistol : (Weapon)packet[2];
                sharedGear.QuickHands = packet[3] == 1;
                sharedGear.shields = packet[4] == 1;
                ready = peerReady = false;
                break;
            case [Ready, var revision, <= 1] when opponent != null && hasGear:
                if (!Online && revision == offer) peerReady = packet[2] == 1;
                break;
            case [Begin, var revision] when !Online && !link.IsHost && opponent != null && offer == revision && peerReady:
                StartPrivateRound(true);
                break;
            case [Continue] when Online:
                peerNext = true;
                break;
            case [HighNoonRound.Input or HighNoonRound.Impact, ..] when Online:
                onlineRound.Receive(packet);
                break;
            default:
                throw new InvalidDataException();
        }
    }

    void StartPrivateRound(bool newMatch)
    {
        lobby.Hide();
        ready = peerReady = WaitingForPeer = peerNext = leaving = false;
        predicted = null;
        if (newMatch)
        {
            if (standalone == null)
            {
                standalone = tuning;
                previousSable = Sable;
            }
            tuning = sharedGear.Preview();
            Rules = new DuelRules(tuning);
            SelectRival(peerSable);
            hud.SetVisible(true);
            Restart();
            introduction = true;
        }
        else NextRound();
        onlineRound = new HighNoonRound(link.IsHost, ++roundId, Rules, tuning, link.Send);
        // The player sending the last ready signal gives it half a round trip to arrive.
        startAt = newMatch ? Time.unscaledTime + (link.IsHost ? OneWayDelay : 0) : Mathf.Max(Time.unscaledTime, continueAt);
        lastFrame = startAt;
        previousLocal = currentLocal = currentPose.Player;
    }

    float OneWayDelay => Mathf.Clamp(NoonPing, 0, 500) * .0005f;

    internal void NoonContinue()
    {
        if (!Online || WaitingForPeer || !Rules.Finished) return;
        WaitingForPeer = true;
        continueAt = Time.unscaledTime + OneWayDelay;
        link.Send([Continue]);
    }

    void CloseRoom(string reason)
    {
        link.Dispose();
        link = null;
        sentHello = ready = peerReady = leaving = WaitingForPeer = peerNext = false;
        opponent = null;
        offer = 0;
        seriesWins = seriesLosses = roundId = 0;
        onlineRound = null;
        predicted = null;
        if (standalone != null)
        {
            tuning = standalone;
            standalone = null;
            SelectRival(previousSable);
            ForgetPlayer();
            Rules = new DuelRules(tuning);
            Restart();
            OpenLoadout();
            loadout.gameObject.SetActive(false);
        }
        lobby.Open(lobby.Sable, message: reason);
    }

    void TickHighNoon(float dt)
    {
        if (Time.unscaledTime < startAt) return;
        if (onlineRound.Submit(input, NoonPing))
        {
            input.Fire = input.Feint = input.UseSkill = false;
            input.Dodge = 0;
        }
        // Limit catch-up to avoid playing an entire warning or recovery in one frame.
        for (int i = 0; i < 2; i++)
        {
            bool waiting = Rules.Countdown > 0;
            try
            {
                if (!onlineRound.Advance(dt, trace)) break;
            }
            catch (InvalidDataException)
            {
                CloseRoom("Shot timing mismatch. Check that both players have the same build.");
                return;
            }
            lastFrame = Time.unscaledTime;
            MatchTime += dt;
            if (waiting)
            {
                if (Rules.Countdown <= 0) bot.FaceOff(0);
                SetLamps(Mathf.CeilToInt(lamps.Length * Rules.Countdown / tuning.countdown));
                continue;
            }
            var p = Rules.Player;
            var b = Rules.Bot;
            if (p.Entered(Phase.Commit)) botAtLock = (b.Step, b.Lean, b.Feet);
            if (b.Entered(Phase.Commit)) playerAtLock = (p.Step, p.Lean, p.Feet);
            PresentTick(p, b);
            if (p.Fired || b.Fired) break;
        }
        predicted = onlineRound.View;
        previousLocal = currentLocal;
        float target = predicted.Phase is Phase.Raise or Phase.Commit ? 1 : 0;
        float raise = Mathf.MoveTowards(previousLocal.Raise, target, dt / tuning.raiseTime);
        currentLocal = Capture(predicted, raise, playerKick);
        localSnapTime = Time.time;
    }
}
