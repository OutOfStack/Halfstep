using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using NUnit.Framework;

namespace Halfstep;

public class HighNoonChecks
{
    const float Step = .02f;

    [TestCase(Weapon.Pistol, 40)]
    [TestCase(Weapon.Revolver, 48)]
    [TestCase(Weapon.Shotgun, 40)]
    public void SimultaneousShotsUseTheHostsRaysEvenWhenTheGuestDisagrees(Weapon gun, int damage)
    {
        var gear = new Tuning { Gun = gun, countdown = 0 };
        var first = new DuelRules(gear);
        var second = new DuelRules(gear);
        Queue<byte[]> toGuest = [], toHost = [];
        var host = new HighNoonRound(true, 1, first, gear, toGuest.Enqueue);
        var guest = new HighNoonRound(false, 1, second, gear, toHost.Enqueue);
        var fire = new Command { Aim = Vector3.Normalize(new(.1f, -.1f, 1)), Fire = true };
        for (int i = 0; i < 30; i++)
        {
            host.Submit(fire, 100);
            guest.Submit(fire, 100);
            guest.Receive(toGuest.Dequeue());
            host.Receive(toHost.Dequeue());
            Assert.That(host.Advance(Step, (local, _) => local ? Part.Head : Part.Shield), Is.True);
            bool advanced = guest.Advance(Step, (_, _) => Part.Leg);
            if (first.Player.Fired)
            {
                Assert.That(advanced, Is.False);
                var impact = toGuest.Dequeue();
                guest.Receive(impact);
                Assert.Throws<InvalidDataException>(() => guest.Receive(impact));
                Assert.That(guest.Advance(Step, (_, _) => Part.Leg), Is.True);
            }
            else Assert.That(advanced, Is.True);
        }
        Assert.That(first.Bot.Direction, Is.EqualTo(new Vector3(-fire.Aim.X, fire.Aim.Y, -fire.Aim.Z)));
        Assert.That(first.Bot.HP, Is.EqualTo(gear.hp - damage));
        Assert.That(second.Player.HP, Is.EqualTo(first.Bot.HP));
        Assert.That(second.Bot.HP, Is.EqualTo(first.Player.HP));
        Assert.That(second.History[0].Hit, Is.EqualTo(Part.Shield));
        Assert.That(second.History[1].Hit, Is.EqualTo(Part.Head));
        Assert.That(second.History[1].Pellets, Is.EqualTo(gun == Weapon.Shotgun ? 7 : 0));
    }

    [Test]
    public void DelayedPeersTradeLethalShotsAndRotateAfterADraw()
    {
        var hostGear = new Tuning { hp = 40, RotateWeapons = true, countdown = .1f };
        var guestGear = hostGear.Preview();
        var hostRules = new DuelRules(hostGear);
        var guestRules = new DuelRules(guestGear);
        Queue<(int Due, byte[] Frame)> toHost = [], toGuest = [];
        int now = 0;
        var host = new HighNoonRound(true, 1, hostRules, hostGear, frame => toGuest.Enqueue((now + 3, frame)));
        var guest = new HighNoonRound(false, 1, guestRules, guestGear, frame => toHost.Enqueue((now + 3, frame)));
        for (; now < 80 && !guestRules.Finished; now++)
        {
            while (toHost.TryPeek(out var h) && h.Due <= now) host.Receive(toHost.Dequeue().Frame);
            while (toGuest.TryPeek(out var g) && g.Due <= now) guest.Receive(toGuest.Dequeue().Frame);
            host.Submit(new Command { Fire = true }, 120);
            guest.Submit(new Command { Fire = true }, 120);
            host.Advance(Step, (_, _) => Part.Head);
            guest.Advance(Step, (_, _) => Part.Miss);
        }
        Assert.That(hostRules.Finished && guestRules.Finished, Is.True);
        Assert.That(guestRules.RoundTime, Is.EqualTo(hostRules.RoundTime));
        Assert.That(hostRules.PlayerWins + hostRules.BotWins + guestRules.PlayerWins + guestRules.BotWins, Is.Zero);
        Assert.That(hostRules.NextRound() && guestRules.NextRound(), Is.True);
        Assert.That(hostGear.Gun, Is.EqualTo(Weapon.Revolver));
        Assert.That(guestGear.Gun, Is.EqualTo(hostGear.Gun));
    }

    [TestCase(3)]
    [TestCase(5)]
    [TestCase(8)]
    public void DelayedShotsNeverHoldBackEitherPlayersInput(int delay)
    {
        var gear = new Tuning { countdown = 0 };
        var hostRules = new DuelRules(gear);
        var guestRules = new DuelRules(gear);
        Queue<(int Due, byte[] Frame)> toHost = [], toGuest = [];
        int now = 0, ping = delay * 2 * 20;
        var host = new HighNoonRound(true, 1, hostRules, gear, frame => toGuest.Enqueue((now + delay, frame)));
        var guest = new HighNoonRound(false, 1, guestRules, gear, frame => toHost.Enqueue((now + delay, frame)));
        var fire = new Command { Fire = true };
        for (; now < 300; now++)
        {
            while (toHost.TryPeek(out var h) && h.Due <= now) host.Receive(toHost.Dequeue().Frame);
            while (toGuest.TryPeek(out var g) && g.Due <= now) guest.Receive(toGuest.Dequeue().Frame);
            Assert.That(host.Submit(fire, ping), Is.True, $"Host input refused on tick {now}");
            Assert.That(guest.Submit(fire, ping), Is.True, $"Guest input refused on tick {now}");
            // Two ticks per step to catch up, like Duel.TickHighNoon.
            for (int i = 0; i < 2; i++)
            {
                host.Advance(Step, (_, _) => Part.Miss);
                guest.Advance(Step, (_, _) => Part.Miss);
            }
        }
        Assert.That(guestRules.Player.ShotsFired, Is.GreaterThan(2));
    }

    [TestCase(40, 0, 0)]
    [TestCase(120, 0, 0)]
    [TestCase(200, 0, 0)]
    [TestCase(120, 20, 120)]
    [TestCase(120, 20, 240)]
    [TestCase(200, 20, 240)]
    public void OnlineTapsMatchOfflineTimingAndResults(int pingMs, int jitterMs, int stallMs)
    {
        foreach (var gun in Enum.GetValues<Weapon>())
        {
            var host = Simulate(gun, true, pingMs, jitterMs, stallMs);
            var guest = Simulate(gun, false, pingMs, jitterMs, stallMs);
            Assert.That(guest, Is.EqualTo(host), $"Swapping shooter changed timing for {gun}.");
        }
    }

    static (int HostGap, int GuestGap, int ConfirmationLag) Simulate(Weapon gun, bool hostFires, int pingMs, int jitterMs, int stallMs)
    {
        const int TickMs = 20;
        var random = new Random(1729);
        var gear = new Tuning { Gun = gun, countdown = 0 };
        var offline = new DuelRules(gear);
        var host = new DuelRules(gear);
        var guest = new DuelRules(gear);
        Queue<(int Due, byte[] Frame)> toHost = [], toGuest = [];
        int now = 0;
        void Send(Queue<(int Due, byte[] Frame)> wire, byte[] packet)
        {
            // Both directions stop every 90 ticks. FIFO delivery holds later frames behind delayed ones.
            int jitter = jitterMs / TickMs;
            int travel = pingMs / (2 * TickMs) + random.Next(-jitter, jitter + 1);
            int hold = Math.Max(0, stallMs / TickMs - now % 90);
            wire.Enqueue((now + travel + hold, packet));
        }

        var first = new HighNoonRound(true, 1, host, gear, p => Send(toGuest, p));
        var second = new HighNoonRound(false, 1, guest, gear, p => Send(toHost, p));
        var shooter = hostFires ? first : second;
        // As in TickHighNoon, catch up at most two ticks, stopping on each shot.
        static bool AdvanceToShot(HighNoonRound round, DuelRules rules, Func<bool, Vector3, Part> trace)
        {
            for (int i = 0; i < 2 && round.Advance(Step, trace); i++)
                if (rules.Player.Fired || rules.Bot.Fired) return true;
            return false;
        }

        int refused = 0, hostGap = 0, guestGap = 0, hostMax = 0, guestMax = 0, lastHostShot = 0, lag = 0;
        bool pending = false;
        for (; now < 500 && !guest.Finished; now++)
        {
            while (toHost.TryPeek(out var h) && h.Due <= now) first.Receive(toHost.Dequeue().Frame);
            while (toGuest.TryPeek(out var g) && g.Due <= now) second.Receive(toGuest.Dequeue().Frame);
            // Single taps, including one during an interruption and one whose impact crosses it.
            var input = new Command { Fire = now is 100 or 250 or 400, Move = now % 70 < 35 ? 1 : -1 };
            offline.Tick(Step, input, default, (_, _) => Part.Head);
            pending |= input.Fire;
            input.Fire = pending;
            bool hostSent = host.Finished || first.Submit(hostFires ? input : default, pingMs);
            bool guestSent = second.Submit(hostFires ? default : input, pingMs);
            if (hostFires ? hostSent : guestSent) pending = false;
            if (!hostSent || !guestSent) refused++;

            var before = (host.RoundTime, guest.RoundTime);
            if (AdvanceToShot(first, host, (_, _) => Part.Head)) lastHostShot = now;
            if (AdvanceToShot(second, guest, (_, _) => Part.Miss)) lag = Math.Max(lag, now - lastHostShot);
            if (now > 10)
            {
                hostGap = !host.Finished && host.RoundTime == before.Item1 ? hostGap + 1 : 0;
                guestGap = guest.RoundTime == before.Item2 ? guestGap + 1 : 0;
                hostMax = Math.Max(hostGap, hostMax);
                guestMax = Math.Max(guestGap, guestMax);
            }
            var predicted = shooter.View;
            Assert.That(shooter.TakeLocalShot(predicted), Is.EqualTo(offline.Player.Fired), $"{gun} local shot on tick {now}");
            if (offline.Player.Fired) Assert.That(shooter.TakeLocalShot(shooter.View), Is.False);
            if (!offline.Finished) Assert.That(predicted.Step, Is.EqualTo(offline.Player.Step));
        }

        var metrics = (HostGap: hostMax * TickMs, GuestGap: guestMax * TickMs, ConfirmationLag: lag * TickMs);
        TestContext.WriteLine($"{gun} hostFires={hostFires}, RTT={pingMs}ms jitter=±{jitterMs}ms stall={stallMs}ms: " +
            $"peak confirmed stalls {metrics.HostGap}/{metrics.GuestGap}ms, guest shot confirmation lag {metrics.ConfirmationLag}ms, refused ticks {refused}");
        Assert.That(refused, Is.Zero);
        Assert.That(metrics.ConfirmationLag, Is.LessThanOrEqualTo(pingMs / 2 + jitterMs + stallMs));
        Assert.That(host.Finished && guest.Finished, Is.True);
        Assert.That((host.PlayerWins, host.BotWins), Is.EqualTo(hostFires ? (1, 0) : (0, 1)));
        Assert.That((guest.PlayerWins, guest.BotWins), Is.EqualTo((host.BotWins, host.PlayerWins)));
        Assert.That((guest.Player.HP, guest.Bot.HP), Is.EqualTo((host.Bot.HP, host.Player.HP)));
        Assert.That((host.History.Count, guest.History.Count), Is.EqualTo((3, 3)));
        for (int i = 0; i < 3; i++)
        {
            Assert.That(host.History[i], Is.EqualTo(offline.History[i] with { Local = hostFires }));
            Assert.That(guest.History[i], Is.EqualTo(offline.History[i] with { Local = !hostFires }));
        }
        return metrics;
    }

    [Test]
    public void OneWayStallCanDeliverBothPredictionWindowsAtOnce()
    {
        var gear = new Tuning { countdown = 0 };
        var first = new DuelRules(gear);
        var second = new DuelRules(gear);
        Queue<byte[]> held = [];
        var host = new HighNoonRound(true, 1, first, gear, held.Enqueue);
        var guest = new HighNoonRound(false, 1, second, gear, packet => host.Receive(packet));
        for (int i = 0; i < 80; i++)
        {
            guest.Submit(default, 300);
            host.Submit(default, 300);
            host.Advance(Step, null);
            guest.Advance(Step, null);
        }
        Assert.That(held.Count, Is.EqualTo(64));
        foreach (var packet in held) guest.Receive(packet);
        Assert.Throws<InvalidDataException>(() => guest.Receive(held.Peek()));
        for (int i = 0; i < held.Count; i++)
        {
            Assert.That(guest.Advance(Step, null), Is.True);
            guest.Submit(default, 300);
            host.Advance(Step, null);
        }
        Assert.That(second.RoundTime, Is.EqualTo(first.RoundTime));
    }

    [Test]
    public void LateDamageMakesStimCancelPredictedShotWithoutSilencingTheNextOne()
    {
        var gear = new Tuning { countdown = 0 };
        var rules = new DuelRules(gear);
        Queue<byte[]> wire = [];
        var guest = new HighNoonRound(false, 1, new DuelRules(gear), gear, wire.Enqueue);
        var host = new HighNoonRound(true, 1, rules, gear, packet => guest.Receive(packet));
        int flashes = 0;
        // Hide the rival's first hit until we have predicted firing at full health.
        for (int tick = 0; tick < 120; tick++)
        {
            host.Submit(new Command { UseSkill = tick == 22, Fire = tick is 23 or 85 }, 300);
            guest.Submit(new Command { Fire = tick == 0 }, 300);
            if (tick < 16 || tick >= 44)
                while (wire.TryDequeue(out var packet)) host.Receive(packet);
            for (int i = 0; i < 2; i++)
            {
                guest.Advance(Step, (_, _) => Part.Miss);
                if (!host.Advance(Step, (_, _) => Part.Torso) || rules.Bot.Fired) break;
            }
            if (host.TakeLocalShot(host.View)) flashes++;
            if (tick == 43) Assert.That(flashes, Is.EqualTo(1));
            if (tick == 50) Assert.That(host.View.Phase, Is.EqualTo(Phase.Inject));
        }
        Assert.That(rules.Player.ShotsFired, Is.EqualTo(1));
        Assert.That(flashes, Is.EqualTo(2));
    }

    [Test]
    public void LostPeerCannotCauseUnboundedInputPrediction()
    {
        var gear = new Tuning { countdown = 0 };
        int sent = 0;
        var round = new HighNoonRound(true, 1, new DuelRules(gear), gear, _ => sent++);
        for (int i = 0; i < 500; i++) round.Submit(default, 9999);
        Assert.That(sent, Is.InRange(1, 50));
        Assert.That(round.Submit(default, 9999), Is.False);
    }

    [Test]
    public void PredictedMovementNeverChangesTheConfirmedHitPose()
    {
        var gear = new Tuning { countdown = 0 };
        var rules = new DuelRules(gear);
        Queue<byte[]> wire = [];
        var round = new HighNoonRound(true, 2, rules, gear, wire.Enqueue);
        round.Submit(new Command { Move = 1, Lean = 1 }, 100);
        Assert.That(round.Advance(Step, null), Is.False);
        var expected = round.View.HeadOffset;
        Assert.That(expected, Is.Positive);
        Assert.That(rules.Player.HeadOffset, Is.Zero);
        round.Receive(wire.Dequeue());
        Assert.That(round.Advance(Step, null), Is.True);
        Assert.That(rules.Player.HeadOffset, Is.EqualTo(expected));
        Assert.That(round.View, Is.SameAs(rules.Player));
    }

    [Test]
    public void GuestRejectsInvalidHitZonesExtraPelletsAndImpactsWithoutShots()
    {
        var gear = new Tuning { countdown = 0 };
        Queue<byte[]> wire = [];
        var guest = new HighNoonRound(false, 1, new DuelRules(gear), gear, wire.Enqueue);
        var impact = new byte[17];
        impact[0] = HighNoonRound.Impact;
        impact[1] = impact[5] = 1;
        impact[9] = 7;
        Assert.Throws<InvalidDataException>(() => guest.Receive(impact));
        impact[9] = 8;
        Assert.Throws<InvalidDataException>(() => guest.Receive(impact));
        impact[9] = (byte)Part.Head;
        guest.Receive(impact);
        guest.Submit(default, 0);
        guest.Receive(wire.Dequeue());
        Assert.Throws<InvalidDataException>(() => guest.Advance(Step, null));
    }

    [Test]
    public void RejectsWrongRoundInvalidInputAndGuestHitClaims()
    {
        var gear = new Tuning();
        Queue<byte[]> wire = [];
        var round = new HighNoonRound(true, 1, new DuelRules(gear), gear, wire.Enqueue);
        round.Submit(default, 0);
        var bytes = wire.Dequeue();
        bytes[1] = 2;
        Assert.Throws<InvalidDataException>(() => round.Receive(bytes));
        bytes[1] = 1;
        BitConverter.TryWriteBytes(bytes.AsSpan(5), float.NaN);
        Assert.Throws<InvalidDataException>(() => round.Receive(bytes));
        Assert.Throws<InvalidDataException>(() => round.Receive([HighNoonRound.Impact, 1, 0, 0, 0]));
        Assert.Throws<InvalidDataException>(() => round.Receive([]));
    }
}
