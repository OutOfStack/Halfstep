using System.Numerics;
using NUnit.Framework;

namespace Halfstep;

[TestFixture(true)]
[TestFixture(false)]
public class DuelChecks(bool asPlayer)
{
    const float Dt = 0.125f;
    readonly Command fire = new() { Aim = Vector3.UnitZ, Fire = true };
    DuelRules duel;
    Fighter Shooter => asPlayer ? duel.Player : duel.Bot;
    Fighter Target => asPlayer ? duel.Bot : duel.Player;

    [SetUp]
    public void Start()
    {
        duel = new DuelRules(new Tuning
        {
            countdown = Dt,
            raiseTime = Dt,
            commitTime = Dt,
            recoveryTime = Dt,
            dodgeTime = 2 * Dt,
            holdTime = Dt,
            returnTime = Dt,
            dodgeRecovery = Dt
        });
        Step(fire);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready), "A countdown click must be ignored");
        Assert.That(duel.Countdown, Is.Zero);
    }

    void Step(Command input, Part hit = Part.Miss)
    {
        duel.Tick(Dt, asPlayer ? input : default, asPlayer ? default : input, (_, _) => hit);
    }

    void Shoot(Part hit)
    {
        Step(fire);
        Step(fire);
        Step(default, hit);
        Assert.That(Shooter.Fired, Is.True);
        Assert.That(Shooter.Hit, Is.EqualTo(hit));
        Step(default);
    }

    [TestCase(Part.Torso, 65)]
    [TestCase(Part.GunArm, 82)]
    [TestCase(Part.GuardArm, 85)]
    [TestCase(Part.Leg, 80)]
    public void OnlyTheTargetTakesDamage(Part location, int remaining)
    {
        Shoot(location);
        Assert.That(Target.HP, Is.EqualTo(remaining));
        Assert.That(Shooter.HP, Is.EqualTo(100));
    }

    [Test]
    public void TwoHeadHitsEndTheRound()
    {
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.EqualTo(45));
        Assert.That(duel.Finished, Is.False);
        Shoot(Part.Head);
        Assert.That(duel.Finished, Is.True);
        Assert.That(Target.HP, Is.Zero);
        duel.Reset();
        Assert.That(duel.Countdown, Is.EqualTo(Dt));
        Assert.That(duel.Finished, Is.False);
        Assert.That(Target.HP, Is.EqualTo(100));
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void LegFinishesAfterHeadAndTorso()
    {
        Shoot(Part.Head);
        Shoot(Part.Torso);
        Assert.That(Target.HP, Is.EqualTo(10));
        Shoot(Part.Leg);
        Assert.That(duel.Finished, Is.True);
    }

    [Test]
    public void TrackUntilCommitAndIgnoreFireWhileRecoveringFromMiss()
    {
        Step(fire);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
        Step(new Command { Aim = Vector3.UnitX });
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        duel.Tick(Dt, fire, fire, (player, direction) =>
        {
            Assert.That(player, Is.EqualTo(asPlayer));
            Assert.That(direction, Is.EqualTo(Vector3.UnitX));
            return Part.Miss;
        });
        Assert.That(Shooter.Fired, Is.True);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Recover));
        Step(fire);
        Assert.That(Target.HP, Is.EqualTo(100));
        Assert.That(Shooter.Fired, Is.False);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void DodgeReturnsToNeutralBeforeAnotherDodge()
    {
        Step(new Command { Dodge = -1 });
        Assert.That(Shooter.Lean, Is.EqualTo(-0.5f));
        Step(new Command { Dodge = 2 });
        Assert.That(Shooter.Lean, Is.EqualTo(-1));
        Assert.That(Shooter.Duck, Is.Zero);
        Step(default);
        Step(default);
        Assert.That(Shooter.Lean, Is.Zero);
        Assert.That(Shooter.CanDodge, Is.False);
        Step(default);
        Assert.That(Shooter.CanDodge, Is.True);
    }

    [Test]
    public void SimultaneousShotsSeeBothCurrentPoses()
    {
        duel.Tick(Dt, fire, fire, null);
        duel.Tick(Dt, default, default, null);
        duel.Tick(Dt, default, default, (_, _) => Part.Head);
        Step(default);
        duel.Tick(Dt, fire, fire, null);
        duel.Tick(Dt, fire, fire, null);
        var lean = new Command { Dodge = asPlayer ? -1 : 1 };
        duel.Tick(Dt, lean, new Command { Dodge = 2 }, (_, _) =>
        {
            Assert.That(duel.Player.Lean, Is.EqualTo(lean.Dodge * 0.5f));
            Assert.That(duel.Bot.Duck, Is.EqualTo(0.5f));
            return Part.Head;
        });
        Assert.That(Shooter.HP, Is.Zero);
        Assert.That(Target.HP, Is.Zero);
        duel.Reset();
        Assert.That(duel.Player.Lean, Is.Zero);
        Assert.That(duel.Bot.Duck, Is.Zero);
        Assert.That(Shooter.CanDodge, Is.True);
    }
}
