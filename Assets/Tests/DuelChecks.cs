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
    public void Start() => StartRound(Footwork.Leans);

    void StartRound(Footwork footwork, bool shields = false)
    {
        duel = new DuelRules(new Tuning
        {
            footwork = footwork,
            strafeTime = 4 * Dt,
            shields = shields,
            guardTime = 2 * Dt,
            guardCooldown = 3 * Dt,
            countdown = Dt,
            raiseTime = Dt,
            commitTime = Dt,
            recoveryTime = Dt,
            feintRecovery = 2 * Dt,
            dodgeTime = 2 * Dt,
            leanTime = 2 * Dt,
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

    [TestCase(Part.Torso, 75)]
    [TestCase(Part.GunArm, 87)]
    [TestCase(Part.GuardArm, 89)]
    [TestCase(Part.Leg, 85)]
    public void OnlyTheTargetTakesDamage(Part location, int remaining)
    {
        Shoot(location);
        Assert.That(Target.HP, Is.EqualTo(remaining));
        Assert.That(Shooter.HP, Is.EqualTo(100));
    }

    [Test]
    public void FeintLowersWithoutCommitOrDamageAndResetsNextRound()
    {
        StartRound(Footwork.Strafe);
        var fake = new Command { Feint = true };
        Step(fake);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
        Assert.That(Shooter.FeintUsed, Is.False);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Feint));
        Assert.That(Shooter.FeintUsed, Is.True);
        Assert.That(Target.FeintUsed, Is.False);
        Step(new Command { Move = 1, Fire = true }, Part.Head);
        Assert.That(Shooter.Step, Is.EqualTo(.25f));
        Assert.That(Shooter.Fired, Is.False);
        Assert.That(Target.HP, Is.EqualTo(100));
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Step(fake);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(duel.History, Is.EqualTo(new[] { new RoundEvent(2 * Dt, asPlayer, null, 0, Feint: true) }));
        Step(fire);
        Step(fake);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        Step(default, Part.Head);
        Step(default);
        Shoot(Part.Head);
        Shoot(Part.Head);
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(Shooter.FeintUsed, Is.False);
    }

    [Test]
    public void CancelOnlyDuringRaiseAndNeverAfterLock()
    {
        var fake = new Command { Feint = true };
        Step(fire);
        Step(default);
        Step(fake, Part.Torso);
        Assert.That(Shooter.Fired, Is.True);
        Assert.That(Target.HP, Is.EqualTo(75));
        Step(fake);
        Assert.That(Shooter.FeintUsed, Is.False);
        Step(fire);
        Step(fake);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Feint));
        Assert.That(Shooter.FeintUsed, Is.True);
    }

    [Test]
    public void FeintCannotInterruptAGuardOrStim()
    {
        StartRound(Footwork.Strafe, true);
        var fake = new Command { Feint = true, Guard = true };
        Step(fake);
        Assert.That(Shooter.Guard, Is.Positive);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Step(default);
        Shoot(Part.Torso);
        var heal = new Command { Stim = true, Feint = true };
        duel.Tick(Dt, heal, heal, null);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Inject));
        Assert.That(Target.FeintUsed, Is.False);
    }

    [Test]
    public void HistoryCountsOnlyLiveTimeAndActualHealthChanges()
    {
        Shoot(Part.Miss);
        Shoot(Part.Shield);
        Shoot(Part.Head);
        Shoot(Part.Head);
        Step(fire);
        Step(default);
        var stim = new Command { Stim = true };
        duel.Tick(Dt, stim, stim, (_, _) => Part.Head);
        Assert.That(duel.History, Is.EqualTo(new RoundEvent[]
        {
            new(3 * Dt, asPlayer, Part.Miss, 0),
            new(7 * Dt, asPlayer, Part.Shield, 0),
            new(11 * Dt, asPlayer, Part.Head, -40),
            new(15 * Dt, asPlayer, Part.Head, -40),
            new(19 * Dt, !asPlayer, null, 2),
            new(19 * Dt, asPlayer, Part.Head, -22)
        }));
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(duel.History, Is.Empty);
        Assert.That(duel.RoundTime, Is.Zero);
    }

    [Test]
    public void ShotDuringInjectionSplitsHealingInTimeOrder()
    {
        Shoot(Part.Head);
        var stim = new Command { Stim = true };
        duel.Tick(Dt, stim, stim, null);
        Shoot(Part.Leg);
        for (int i = 0; i < 3; i++) Step(default);
        Assert.That(duel.History, Is.EqualTo(new RoundEvent[]
        {
            new(3 * Dt, asPlayer, Part.Head, -40),
            new(5 * Dt, !asPlayer, null, 10),
            new(8 * Dt, asPlayer, Part.Leg, -15),
            new(9 * Dt, !asPlayer, null, 10)
        }));
        duel.Reset();
        Assert.That(duel.History, Is.Empty);
    }

    [Test]
    public void StimRestoresTwentyOverOneSecondAndLocksActionsForBothFighters()
    {
        StartRound(Footwork.Strafe, true);
        var inject = new Command { Stim = true };
        Step(inject);
        Assert.That(Shooter.StimUsed, Is.False);
        Shoot(Part.Head);
        var busy = new Command { Stim = true, Guard = true, Move = 1, Lean = -1, Dodge = 2, Fire = true };
        for (int i = 1; i <= 8; i++)
        {
            duel.Tick(Dt, busy, busy, null);
            Assert.That(Target.HP, Is.EqualTo(60 + i * 20 / 8));
            Assert.That(Target.Phase, Is.EqualTo(i == 8 ? Phase.Ready : Phase.Inject));
            Assert.That((Target.Guard, Target.Duck, Target.Step, Target.Lean), Is.EqualTo((0f, 0f, 0f, 0f)));
        }
        Assert.That(Target.StimUsed, Is.True);
        Assert.That(Shooter.StimUsed, Is.False);
        duel.Tick(Dt, inject, inject, null);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Ready));
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.EqualTo(40));
        Shoot(Part.Torso);
        Assert.That(Target.HP, Is.EqualTo(15));
        Shoot(Part.Leg);
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(Target.StimUsed, Is.True);
        Assert.That(Target.StimProgress, Is.Zero);
        duel.Reset();
        Assert.That(Target.StimUsed, Is.False);
    }

    [TestCase(.02f)]
    [TestCase(.019999992f)]
    public void StimRestoresHalfAtTwentyFiveCombatTicks(float dt)
    {
        Shoot(Part.Head);
        var stim = new Command { Stim = true };
        for (int tick = 1; tick <= 50; tick++)
        {
            duel.Tick(dt, stim, stim, null);
            if (tick == 25) Assert.That(Target.HP, Is.EqualTo(70));
        }
        Assert.That(Target.HP, Is.EqualTo(80));
        Assert.That(Target.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void StimCapsHealthAndCannotOverwriteDamageOrRevive()
    {
        Shoot(Part.GuardArm);
        var stim = new Command { Stim = true };
        for (int i = 0; i < 8; i++) duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.HP, Is.EqualTo(100));
        Assert.That(duel.History, Has.Count.EqualTo(2));
        Assert.That(duel.History[1], Is.EqualTo(new RoundEvent(5 * Dt, !asPlayer, null, 11)));
        StartRound(Footwork.Strafe);
        Shoot(Part.Head);
        Shoot(Part.Head);
        duel.Tick(Dt, stim, stim, null);
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.Zero);
        Assert.That(duel.Finished, Is.True);
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(Target.StimUsed, Is.True);
    }

    [Test]
    public void StimCannotInterruptGuardDodgeOrShot()
    {
        StartRound(Footwork.Strafe, true);
        Shoot(Part.Torso);
        var stim = new Command { Stim = true };
        var block = new Command { Guard = true };
        duel.Tick(Dt, block, block, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.StimUsed, Is.False);
        var duck = new Command { Dodge = 2 };
        duel.Tick(Dt, duck, duck, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.StimUsed, Is.False);
        for (int i = 0; i < 6; i++) Step(default);
        duel.Tick(Dt, fire, fire, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Commit));
        Assert.That(Target.StimUsed, Is.False);
    }

    [Test]
    public void TwoHeadHitsLeaveTwentyAndTheThirdEndsTheRound()
    {
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.EqualTo(60));
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.EqualTo(20));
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
    public void FirstToThreeResetsFightersBetweenRoundsAndScoreOnRematch()
    {
        Assert.That(duel.NextRound(), Is.False);
        for (int round = 1; round <= 3; round++)
        {
            for (int shot = 0; shot < 4; shot++) Shoot(Part.Torso);
            Step(fire);
            Assert.That(duel.PlayerWins, Is.EqualTo(asPlayer ? round : 0));
            Assert.That(duel.BotWins, Is.EqualTo(asPlayer ? 0 : round));
            Assert.That(duel.MatchFinished, Is.EqualTo(round == 3));
            Assert.That(duel.NextRound(), Is.EqualTo(round < 3));
            if (round < 3)
            {
                Assert.That(Target.HP, Is.EqualTo(100));
                Assert.That(duel.Countdown, Is.EqualTo(Dt));
                Step(fire);
                Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
            }
        }
        duel.Reset();
        Assert.That(duel.PlayerWins + duel.BotWins, Is.Zero);
        Assert.That(duel.MatchFinished, Is.False);
        Assert.That(duel.Finished, Is.False);
    }

    [Test]
    public void LegFinishesAfterHeadAndTwoTorsoHits()
    {
        Shoot(Part.Head);
        Shoot(Part.Torso);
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

    [TestCase(Footwork.Leans)]
    [TestCase(Footwork.Steps)]
    [TestCase(Footwork.Strafe)]
    public void ReturningLeanTimingIsIndependentOfDuckStepAndStrafe(Footwork mode)
    {
        var lateral = new Command { Dodge = 1, Move = 1 };
        var duck = new Command { Dodge = 2 };
        duel = new DuelRules(new Tuning { countdown = 0, footwork = mode });
        duel.Tick(.08f, asPlayer ? lateral : duck, asPlayer ? duck : lateral, null);
        Assert.That(Target.Duck, Is.EqualTo(1));
        if (mode == Footwork.Leans)
        {
            Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
            Assert.That(Shooter.Lean, Is.EqualTo(2f / 3).Within(.0001f));
            duel.Tick(.04f, default, default, null);
            Assert.That(Shooter.Lean, Is.EqualTo(1));
        }
        else Assert.That(Shooter.Step, Is.EqualTo(mode == Footwork.Steps ? 1f : .08f / .26f).Within(.0001f));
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
    public void GuardBlocksActionsUntilLoweredAndSpendsCooldown()
    {
        StartRound(Footwork.Steps, true);
        var guard = new Command { Guard = true, Dodge = 1, Fire = true };
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(.5f));
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(1));
        Assert.That(Shooter.CanDodge, Is.False);
        Step(new Command { Dodge = 1, Fire = true });
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(Shooter.Lane, Is.Zero);
        Step(default);
        Assert.That(Shooter.Guard, Is.Zero);
        Assert.That(Shooter.CanDodge, Is.True);
        Step(new Command { Guard = true });
        Assert.That(Shooter.Guard, Is.Zero);
        Step(default);
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(.5f));
        duel.Reset();
        Assert.That(Shooter.Guard, Is.Zero);
        Assert.That(Shooter.GuardCooldown, Is.Zero);
    }

    [Test]
    public void GuardCannotCancelAShotOrInterruptMovement()
    {
        StartRound(Footwork.Leans, true);
        Step(fire);
        var guard = new Command { Guard = true };
        Step(guard);
        Step(guard, Part.Shield);
        Assert.That(Shooter.Guard, Is.Zero);
        Assert.That(Shooter.Fired, Is.True);
        Assert.That(Target.HP, Is.EqualTo(100));
        Step(new Command { Dodge = -1 });
        Step(guard);
        Assert.That(Shooter.Guard, Is.Zero);
        Assert.That(Shooter.Lean, Is.EqualTo(-1));
    }

    [Test]
    public void ShieldOffIgnoresGuardInput()
    {
        Step(new Command { Guard = true, Fire = true });
        Assert.That(Shooter.Guard, Is.Zero);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
    }

    [Test]
    public void StepStaysAtEdgeAndDuckReturnsThere()
    {
        StartRound(Footwork.Steps);
        Step(new Command { Dodge = 1 });
        Assert.That(Shooter.Step, Is.EqualTo(.5f));
        Step(new Command { Dodge = -1 });
        Assert.That(Shooter.Step, Is.EqualTo(1));
        Assert.That(Shooter.Lean, Is.Zero);
        for (int i = 0; i < 3; i++) Step(default);
        Step(new Command { Dodge = 1 });
        Assert.That(Shooter.CanDodge, Is.True, "An outward tap must not cost recovery");
        Step(new Command { Dodge = 2 });
        Assert.That(Shooter.Duck, Is.EqualTo(.5f));
        for (int i = 0; i < 4; i++) Step(default);
        Assert.That(Shooter.Duck, Is.Zero);
        Assert.That(Shooter.Step, Is.EqualTo(1));
        Step(new Command { Dodge = -1 });
        Assert.That(Shooter.Lane, Is.Zero);
        Assert.That(Shooter.Step, Is.EqualTo(.5f));
        duel.Reset();
        Assert.That(Shooter.Step, Is.Zero);
        Assert.That(Shooter.Lane, Is.Zero);
    }

    [Test]
    public void StepAfterCommitMovesBothFightersWithoutTurningTheShot()
    {
        StartRound(Footwork.Steps);
        Step(fire);
        Step(fire);
        var left = new Command { Dodge = -1, Aim = Vector3.UnitX };
        duel.Tick(Dt, left, left, (_, direction) =>
        {
            Assert.That(Shooter.Step, Is.EqualTo(-.5f));
            Assert.That(Target.Step, Is.EqualTo(-.5f));
            Assert.That(Shooter.Feet.Spread, Is.Positive);
            Assert.That(Shooter.Feet, Is.EqualTo(Target.Feet));
            Assert.That(direction, Is.EqualTo(Vector3.UnitZ));
            return Part.Miss;
        });
        Assert.That(Shooter.Fired, Is.True);
    }

    [Test]
    public void HoldToMoveReleaseToStopAndReverseAtEitherEdge()
    {
        StartRound(Footwork.Strafe);
        var right = new Command { Move = 1 };
        var left = new Command { Move = -1 };
        Step(right);
        Step(default);
        Assert.That(Shooter.Step, Is.EqualTo(.25f));
        Step(new Command { Move = -.5f });
        Assert.That(Shooter.Step, Is.EqualTo(.125f));
        for (int i = 0; i < 6; i++) Step(left);
        Assert.That(Shooter.Step, Is.EqualTo(-1));
        Step(right);
        Assert.That(Shooter.Step, Is.EqualTo(-.75f));
        for (int i = 0; i < 8; i++) Step(right);
        Assert.That(Shooter.Step, Is.EqualTo(1));
        Assert.That(Shooter.CanDodge, Is.True);
        Assert.That(Target.Step, Is.Zero);
        duel.Reset();
        Assert.That(Shooter.Step, Is.Zero);
    }

    [Test]
    public void StrafePlantsTheSupportFootAndRetracesOnReversal()
    {
        StartRound(Footwork.Strafe);
        var right = new Command { Move = .5f };
        var left = new Command { Move = -.5f };
        Step(right);
        var first = Shooter.Feet;
        Assert.That(first.RightLift, Is.Positive);
        Assert.That(first.LeftLift, Is.Zero);
        Assert.That(Shooter.Step - first.Spread, Is.Zero, "Left boot stays on the deck");
        Step(right);
        Step(left);
        Assert.That(Shooter.Feet, Is.EqualTo(first));
        Step(left);
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
        Step(left);
        Assert.That(Shooter.Feet, Is.EqualTo(new FootPose(first.Spread, first.RightLift, 0)));
        Assert.That(Shooter.Step + Shooter.Feet.Spread, Is.Zero);
        Assert.That(Target.Feet, Is.EqualTo(default(FootPose)));
    }

    [Test]
    public void TrailingBootLandsAtTheRailAndStaysStill()
    {
        StartRound(Footwork.Strafe);
        var right = new Command { Move = 1 };
        for (int i = 0; i < 3; i++) Step(right);
        Assert.That(Shooter.Feet.LeftLift, Is.Positive);
        Assert.That(Shooter.Feet.RightLift, Is.Zero);
        Step(right);
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
        Step(right);
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
    }

    [Test]
    public void StoppingSettlesTheBootsWithoutMovingTheBody()
    {
        StartRound(Footwork.Strafe);
        Step(new Command { Move = 1 });
        var lift = Shooter.Feet.RightLift;
        duel.Tick(.05f, default, default, null);
        Assert.That(Shooter.Feet.RightLift, Is.EqualTo(lift * .5f).Within(.0001f));
        duel.Tick(.05f, default, default, null);
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
        Assert.That(Shooter.Step, Is.EqualTo(.25f));
        Step(new Command { Move = -.5f });
        Assert.That(Shooter.Feet.LeftLift, Is.Positive);
        duel.Reset();
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
    }

    [Test]
    public void GuardAndDuckHoldTheCurrentPosition()
    {
        StartRound(Footwork.Strafe, true);
        Step(new Command { Move = -1 });
        Step(new Command { Guard = true, Move = 1 });
        Step(new Command { Guard = true, Move = 1 });
        Assert.That(Shooter.Guard, Is.EqualTo(1));
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
        Assert.That(Shooter.Step, Is.EqualTo(-.25f));
        Step(default);
        Step(default);
        Step(new Command { Dodge = 2, Move = 1 });
        Assert.That(Shooter.Duck, Is.EqualTo(.5f));
        for (int i = 0; i < 4; i++) Step(new Command { Move = 1 });
        Assert.That(Shooter.Step, Is.EqualTo(-.25f));
        Step(new Command { Move = 1 });
        Assert.That(Shooter.Step, Is.Zero);
    }

    [Test]
    public void LeanCanOpposeTravelAndReturnsOverTheNewFootPosition()
    {
        StartRound(Footwork.Strafe);
        var right = new Command { Move = 1, Lean = -1 };
        Step(right);
        Assert.That(Shooter.Step, Is.EqualTo(.25f));
        Assert.That(Shooter.Lean, Is.EqualTo(-.16f));
        Step(right);
        Assert.That(Shooter.HeadOffset, Is.EqualTo(.18f).Within(1e-5f));
        Step(new Command { Lean = -1 });
        Assert.That(Shooter.Lean, Is.EqualTo(-.32f));
        Step(default);
        Step(default);
        Assert.That(Shooter.Lean, Is.Zero);
        Assert.That(Shooter.Step, Is.EqualTo(.5f));
    }

    [TestCase(-1)]
    [TestCase(1)]
    public void OnlyTheOutwardLeanIsLimitedAtTheRail(int side)
    {
        StartRound(Footwork.Strafe);
        var outward = new Command { Move = side, Lean = side };
        for (int tick = 0; tick < 4; tick++)
        {
            Step(outward);
            Assert.That(Shooter.HeadOffset, Is.InRange(-1f, 1f));
        }
        Assert.That(Shooter.Step, Is.EqualTo(side));
        Assert.That(Shooter.Lean, Is.Zero);
        Step(new Command { Lean = -side });
        Assert.That(Shooter.Lean, Is.EqualTo(-side * .16f));
        duel.Reset();
        Assert.That(Shooter.Lean, Is.Zero);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void GuardAndDuckBringALeanBackToCenter(bool guard)
    {
        StartRound(Footwork.Strafe, true);
        Step(new Command { Lean = 1 });
        Step(new Command { Lean = 1 });
        var defense = new Command { Lean = 1, Guard = guard, Dodge = guard ? 0 : 2 };
        Step(defense);
        Assert.That(Shooter.Lean, Is.EqualTo(.16f));
        Step(defense);
        Assert.That(Shooter.Lean, Is.Zero);
    }

    [TestCase(Footwork.Steps)]
    [TestCase(Footwork.Leans)]
    public void HeldLeanDoesNotChangeTheComparisonModes(Footwork footwork)
    {
        StartRound(footwork);
        Step(new Command { Lean = 1 });
        Assert.That(Shooter.HeadOffset, Is.Zero);
    }

    [Test]
    public void StrafingMovesTheShotOriginButPreservesTheLockedDirection()
    {
        StartRound(Footwork.Strafe);
        Step(fire);
        Step(fire);
        var moving = new Command { Move = 1, Lean = -1, Aim = Vector3.UnitX };
        duel.Tick(Dt, moving, moving, (_, direction) =>
        {
            Assert.That(Shooter.Step, Is.EqualTo(.25f));
            Assert.That(Target.Step, Is.EqualTo(.25f));
            Assert.That(Shooter.HeadOffset, Is.EqualTo(.09f).Within(1e-5f));
            Assert.That(Target.HeadOffset, Is.EqualTo(.09f).Within(1e-5f));
            Assert.That(direction, Is.EqualTo(Vector3.UnitZ));
            return Part.Miss;
        });
        Assert.That(Shooter.Fired, Is.True);
    }

    [Test]
    public void SimultaneousShotsSeeBothCurrentPoses()
    {
        for (int shot = 0; shot < 2; shot++)
        {
            duel.Tick(Dt, fire, fire, null);
            duel.Tick(Dt, default, default, null);
            duel.Tick(Dt, default, default, (_, _) => Part.Head);
            Step(default);
        }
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
        Assert.That(duel.PlayerWins + duel.BotWins, Is.Zero);
        Assert.That(duel.History[^2], Is.EqualTo(new RoundEvent(11 * Dt, true, Part.Head, -20)));
        Assert.That(duel.History[^1], Is.EqualTo(new RoundEvent(11 * Dt, false, Part.Head, -20)));
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(duel.Player.Lean, Is.Zero);
        Assert.That(duel.Bot.Duck, Is.Zero);
        Assert.That(Shooter.CanDodge, Is.True);
    }
}

public class MatchChecks
{
    [Test]
    public void DrawAtMatchPointReplaysTheDecider()
    {
        var duel = new DuelRules(new Tuning { hp = 25, countdown = 0, roundsToWin = 2 });
        void Round(Part player, Part bot)
        {
            var fire = new Command { Fire = true };
            duel.Tick(1, fire, fire, null);
            duel.Tick(1, default, default, null);
            duel.Tick(1, default, default, (local, _) => local ? player : bot);
        }

        Round(Part.Torso, Part.Miss);
        Assert.That(duel.NextRound(), Is.True);
        Round(Part.Miss, Part.Torso);
        Assert.That(duel.NextRound(), Is.True);
        Round(Part.Torso, Part.Torso);
        Assert.That((duel.PlayerWins, duel.BotWins), Is.EqualTo((1, 1)));
        Assert.That(duel.NextRound(), Is.True);
        Round(Part.Torso, Part.Miss);
        Assert.That((duel.PlayerWins, duel.BotWins), Is.EqualTo((2, 1)));
        Assert.That(duel.MatchFinished, Is.True);
    }
}

public class MoveReadChecks
{
    [Test]
    public void DefaultStrafeTakes260MillisecondsForBothFighters()
    {
        var duel = new DuelRules(new Tuning { countdown = 0 });
        var right = new Command { Move = 1 };
        var left = new Command { Move = -1 };
        for (int tick = 1; tick <= 13; tick++)
        {
            duel.Tick(.02f, right, left, null);
            Assert.That(duel.Player.Step, Is.EqualTo(tick / 13f).Within(1e-5f));
            Assert.That(duel.Bot.Step, Is.EqualTo(-tick / 13f).Within(1e-5f));
        }
    }

    [Test]
    public void PredictsTheSameAnswerInTheSameSituation()
    {
        var read = new MoveRead();
        read.Record(0, .3f, false); // From the center with no history: right.
        Assert.That(read.Predict(0, 1), Is.EqualTo((0f, false)), "A right after a right hasn't been seen yet");
        read.Record(0, .3f, false); // From the center after a right: right.
        Assert.That(read.Predict(0, 1).step, Is.EqualTo(.3f).Within(1e-5f), "Center after a right leads right");
        Assert.That(read.Predict(0, 2), Is.EqualTo((0f, false)), "Two repeats need a second sighting");
        Assert.That(read.Predict(0, 0), Is.EqualTo((0f, false)), "0 turns the read off");
        Assert.That(read.Predict(1, 1), Is.EqualTo((1f, false)), "The right edge has its own memory");
    }

    [Test]
    public void ReadsARightDuckLeftCycle()
    {
        var read = new MoveRead();
        for (int lap = 0; lap < 3; lap++)
        {
            if (lap == 2) Assert.That(read.Predict(0, 1).step, Is.EqualTo(.3f).Within(1e-5f), "Center after a left: right");
            read.Record(0, .3f, false);
            if (lap == 2) Assert.That(read.Predict(1, 1), Is.EqualTo((1f, true)), "Right edge after a right: duck");
            read.Record(1, 1, true);
            if (lap == 2) Assert.That(read.Predict(1, 1).step, Is.EqualTo(.7f).Within(1e-5f), "Right edge after a duck: left");
            read.Record(1, .7f, false);
        }
    }

    [Test]
    public void ChangingTheAnswerRestartsTheCount()
    {
        var read = new MoveRead();
        for (int i = 0; i < 3; i++) read.Record(.2f, 1, false);
        Assert.That(read.Predict(.4f, 2).step, Is.EqualTo(1), "The lead stops at the edge");
        read.Record(0, 0, false); // Center after a right: stood still.
        read.Record(0, .3f, false); // Center after standing still: right.
        Assert.That(read.Predict(0, 2).step, Is.EqualTo(0), "Center after a right last answered still, once");
        read.Reset();
        Assert.That(read.Predict(0, 1), Is.EqualTo((0f, false)));
    }
}
