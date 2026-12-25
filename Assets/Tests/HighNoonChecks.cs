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
                guest.Receive(toGuest.Dequeue());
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
