using System.Numerics;
using NUnit.Framework;

namespace Halfstep;

[TestFixture(true)]
[TestFixture(false)]
public class DuelChecks(bool asPlayer)
{
    const float Dt = 0.125f;
    readonly Command fire = new() { Aim = Vector3.UnitZ, Fire = true };
    readonly Command guard = new() { Guard = true };
    readonly Command stim = new() { UseSkill = true };
    readonly Command fake = new() { Feint = true };
    readonly Command duck = new() { Dodge = 2 };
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

    [TestCase(Part.Head, 60)]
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
    public void SixthShotReloadsOnlyTheEmptyRevolverAndBuffersTheNextShot()
    {
        var t = new Tuning { Gun = Weapon.Revolver, countdown = 0, raiseTime = Dt, revolverCommitTime = Dt, revolverRecoveryTime = Dt };
        duel = new DuelRules(t);
        for (int cycle = 0; cycle < 2; cycle++)
        {
            for (int left = 5; left >= 0; left--)
            {
                Step(fire);
                Step(default);
                Step(default, left == 0 ? Part.Shield : Part.Miss);
                Assert.That(Shooter.Fired, Is.True);
                Assert.That(Shooter.RoundsLeft, Is.EqualTo(left));
                if (left > 0) Step(default);
            }
            Assert.That(Shooter.Phase, Is.EqualTo(Phase.Reload));
            Assert.That(Target.RoundsLeft, Is.EqualTo(6));
            Assert.That(Shooter.CanGuard, Is.False);
            const float tick = .019999992f;
            void Tick(Command c) => duel.Tick(tick, asPlayer ? c : default, asPlayer ? default : c, null);
            Tick(new Command { Move = 1, Fire = true });
            Assert.That(Shooter.Step, Is.GreaterThan(0));
            Assert.That(Shooter.FireQueued, Is.False);
            for (int i = 1; i < 89; i++) Tick(default);
            Assert.That(Shooter.Phase, Is.EqualTo(Phase.Reload));
            Tick(fire);
            Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
            Assert.That(Shooter.RoundsLeft, Is.EqualTo(6));
            Assert.That(Shooter.FireQueued, Is.True);
        }
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
    }

    [Test]
    public void ScatterUsesTheLockedAimAndCountsOnlyExposedPelletsOnce()
    {
        var t = new Tuning { Gun = Weapon.Shotgun, countdown = 0, shotgunCommitTime = Dt };
        duel = new DuelRules(t);
        Step(fire);
        Step(fire);
        int rays = 0;
        var ring = Vector3.Zero;
        duel.Tick(Dt, default, default, (local, direction) =>
        {
            Assert.That(local, Is.EqualTo(asPlayer));
            if (rays++ == 0)
            {
                Assert.That(direction, Is.EqualTo(Vector3.UnitZ));
                return Part.Shield;
            }
            Assert.That(direction.Length(), Is.EqualTo(1).Within(.00001));
            Assert.That(direction.Z, Is.EqualTo(System.MathF.Cos(t.spreadDegrees * System.MathF.PI / 180)).Within(.00001));
            ring += direction;
            return rays switch { 2 => Part.Head, 3 => Part.Leg, 4 => Part.Torso, 5 => Part.Shield, _ => Part.Miss };
        });
        Assert.That(rays, Is.EqualTo(7));
        Assert.That(ring.X, Is.Zero.Within(.00001));
        Assert.That(ring.Y, Is.Zero.Within(.00001));
        Assert.That(Shooter.RoundsLeft, Is.EqualTo(1));
        Assert.That(Shooter.PelletsHit, Is.EqualTo(3));
        Assert.That(Target.HP, Is.EqualTo(100 - 3 * t.pelletDamage));
        Assert.That(duel.History.Count, Is.EqualTo(1));
        Assert.That(duel.History[0].Pellets, Is.EqualTo(3));
    }

    [Test]
    public void FullShotgunBlastHasOneCenterAndSixOuterPellets()
    {
        var t = new Tuning { Gun = Weapon.Shotgun, countdown = 0, shotgunCommitTime = Dt };
        duel = new DuelRules(t);
        Step(fire);
        Step(fire);
        Step(default, Part.Head);
        Assert.That(Shooter.PelletsHit, Is.EqualTo(7));
        Assert.That(Shooter.ShotDamage, Is.EqualTo(40));
        Assert.That(duel.History[0].HpChange, Is.EqualTo(-40));
        Assert.That(Target.HP, Is.EqualTo(60));
    }

    [Test]
    public void SecondBarrelTriggersReloadEvenIfBothBlastsWereBlocked()
    {
        var t = new Tuning { Gun = Weapon.Shotgun, countdown = 0, shotgunCommitTime = Dt, shotgunRecoveryTime = Dt };
        duel = new DuelRules(t);
        Shoot(Part.Shield);
        Step(fire);
        Step(fire);
        Step(default, Part.Shield);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Reload));
        Assert.That(Shooter.RoundsLeft, Is.Zero);
        Assert.That(Target.HP, Is.EqualTo(100));
        Assert.That(Target.RoundsLeft, Is.EqualTo(2));
        for (int i = 0; i < 100; i++) duel.Tick(.019999992f, default, default, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(Shooter.RoundsLeft, Is.EqualTo(2));
    }

    [Test]
    public void RotationAdvancesOnDrawsAndResetsOnRematch()
    {
        var t = new Tuning { hp = 1, RotateWeapons = true, countdown = 0 };
        duel = new DuelRules(t);
        foreach (var gun in new[] { Weapon.Pistol, Weapon.Revolver, Weapon.Shotgun, Weapon.Pistol })
        {
            Assert.That(t.Gun, Is.EqualTo(gun));
            Assert.That(Shooter.RoundsLeft, Is.EqualTo(t.Capacity));
            Assert.That(Target.RoundsLeft, Is.EqualTo(t.Capacity));
            duel.Tick(Dt, fire, fire, null);
            duel.Tick(Dt, fire, fire, null);
            duel.Tick(t.ActiveCommitTime, default, default, (_, _) =>
            {
                Assert.That(Shooter.HP, Is.EqualTo(1));
                Assert.That(Target.HP, Is.EqualTo(1));
                return Part.Head;
            });
            Assert.That(duel.PlayerWins + duel.BotWins, Is.Zero);
            Assert.That(duel.NextRound(), Is.True);
        }
        duel.Reset();
        Assert.That(t.Gun, Is.EqualTo(Weapon.Pistol));
    }

    [Test]
    public void QuickHandsShortensReloadBySixTenthsAndKeepsTheBuffer()
    {
        var t = new Tuning { countdown = 0, Gun = Weapon.Shotgun, QuickHands = true, shotgunCommitTime = Dt, shotgunRecoveryTime = Dt };
        duel = new DuelRules(t);
        Shoot(Part.Miss);
        Step(fire);
        Step(fire);
        Step(default);
        Step(stim);
        duel.Tick(.475f, default, default, null);
        Assert.That(Shooter.ReloadProgress(t), Is.EqualTo(.6f).Within(.0001f));
        duel.Tick(.665f, default, default, null);
        Assert.That(Shooter.CanQueueFire(t), Is.True);
        Step(fire);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Reload));
        Assert.That(Shooter.FireQueued, Is.True);
        duel.Tick(.01f, default, default, null);
        Assert.That(Shooter.RoundsLeft, Is.EqualTo(2));
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void QuickHandsOnlySpeedsTheCurrentRecoveryAndIsSpentForTheMatch()
    {
        var t = new Tuning { countdown = 0, QuickHands = true, commitTime = Dt, recoveryTime = .75f };
        duel = new DuelRules(t);
        Step(fire);
        Step(stim);
        Assert.That(Shooter.SkillUsed, Is.False);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        Step(default);
        Step(stim);
        Assert.That(Shooter.Hastened, Is.True);
        Assert.That(Shooter.SkillUsed, Is.True);
        Assert.That(Target.SkillUsed, Is.False);
        Assert.That(duel.History[^1].QuickHands, Is.True);
        Assert.That(Shooter.RecoveryProgress(t), Is.EqualTo(1f / 3).Within(.0001f));
        Step(default);
        Assert.That(Shooter.CanQueueFire(t), Is.True);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(Shooter.Hastened, Is.False);
        Assert.That(Shooter.RecoveryProgress(t), Is.Zero);
        t.head = t.hp;
        Step(fire);
        Step(default);
        Step(default, Part.Head);
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(Shooter.SkillUsed, Is.True);
        duel.Reset();
        Assert.That(Shooter.SkillUsed, Is.False);
    }

    [Test]
    public void PistolStillFiresPastSixShots()
    {
        for (int i = 0; i < 7; i++) Shoot(Part.Miss);
        Assert.That(Shooter.ShotsFired, Is.EqualTo(7));
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void RevolverKeepsTheRaiseAndLocksThroughTheLongerCommit()
    {
        var t = new Tuning { Gun = Weapon.Revolver, countdown = 0 };
        duel = new DuelRules(t);
        Step(fire);
        var aim = new Command { Aim = Vector3.UnitZ };
        duel.Tick(.10f, aim, aim, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        var turn = new Command { Aim = Vector3.UnitX };
        duel.Tick(.26f, turn, turn, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        Assert.That(Shooter.CommitProgress(t), Is.EqualTo(.26f / .35f).Within(.001f));
        duel.Tick(.09f, turn, turn, (_, direction) =>
        {
            Assert.That(direction, Is.EqualTo(Vector3.UnitZ));
            return Part.Torso;
        });
        Assert.That(Shooter.ShotsFired, Is.EqualTo(1));
        Assert.That(Target.HP, Is.EqualTo(66));
        const float tick = .019999992f;
        for (int i = 0; i < 44; i++) duel.Tick(tick, default, default, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Recover));
        Assert.That(Shooter.CanQueueFire(t), Is.True);
        duel.Tick(tick, asPlayer ? fire : default, asPlayer ? default : fire, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Step(turn);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
        Assert.That(Shooter.Direction, Is.EqualTo(Vector3.UnitX));
    }

    [TestCase(Part.Head, 48)]
    [TestCase(Part.Torso, 34)]
    [TestCase(Part.GunArm, 17)]
    [TestCase(Part.GuardArm, 15)]
    [TestCase(Part.Leg, 20)]
    [TestCase(Part.Shield, 0)]
    [TestCase(Part.Miss, 0)]
    public void RevolverIndexesOnlyOnRealShots(Part hit, int damage)
    {
        var t = new Tuning { Gun = Weapon.Revolver, countdown = 0 };
        duel = new DuelRules(t);
        Step(fake);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Feint));
        Assert.That(Shooter.ShotsFired, Is.Zero);
        duel.Tick(t.feintRecovery, default, default, null);
        Step(fire);
        Step(default);
        duel.Tick(t.ActiveCommitTime, default, default, (_, _) => hit);
        Assert.That(Target.HP, Is.EqualTo(100 - damage));
        Assert.That(Shooter.ShotsFired, Is.EqualTo(1));
        t.Gun = Weapon.Pistol;
        duel.Reset();
        Assert.That(Shooter.ShotsFired, Is.Zero);
        Assert.That(t.ActiveCommitTime, Is.EqualTo(.26f));
        Assert.That(t.ActiveRecoveryTime, Is.EqualTo(.75f));
    }

    [Test]
    public void DefaultRaiseLocksOrFeintsAfterFiveCombatTicks()
    {
        const float tick = .019999992f;
        duel = new DuelRules(new Tuning { countdown = 0 });
        duel.Tick(tick, asPlayer ? fire : fake, asPlayer ? fake : fire, null);
        for (int i = 0; i < 4; i++) duel.Tick(tick, default, default, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
        Assert.That(Target.Phase, Is.EqualTo(Phase.Raise));
        duel.Tick(tick, default, default, null);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        Assert.That(Target.Phase, Is.EqualTo(Phase.Feint));
    }

    [Test]
    public void FeintLowersWithoutCommitOrDamageAndResetsNextRound()
    {
        StartRound(Footwork.Strafe);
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
        var heal = new Command { UseSkill = true, Feint = true };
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
        Step(stim);
        Assert.That(Shooter.SkillUsed, Is.False);
        Shoot(Part.Head);
        var busy = new Command { UseSkill = true, Guard = true, Move = 1, Lean = -1, Dodge = 2, Fire = true };
        for (int i = 1; i <= 8; i++)
        {
            duel.Tick(Dt, busy, busy, null);
            Assert.That(Target.HP, Is.EqualTo(60 + i * 20 / 8));
            Assert.That(Target.Phase, Is.EqualTo(i == 8 ? Phase.Ready : Phase.Inject));
            Assert.That((Target.Guard, Target.Duck, Target.Step, Target.Lean), Is.EqualTo((0f, 0f, 0f, 0f)));
        }
        Assert.That(Target.SkillUsed, Is.True);
        Assert.That(Shooter.SkillUsed, Is.False);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Ready));
        Shoot(Part.Head);
        Assert.That(Target.HP, Is.EqualTo(40));
        Shoot(Part.Torso);
        Assert.That(Target.HP, Is.EqualTo(15));
        Shoot(Part.Leg);
        Assert.That(duel.NextRound(), Is.True);
        Assert.That(Target.SkillUsed, Is.True);
        Assert.That(Target.StimProgress, Is.Zero);
        duel.Reset();
        Assert.That(Target.SkillUsed, Is.False);
    }

    [TestCase(.02f)]
    [TestCase(.019999992f)]
    public void StimRestoresHalfAtTwentyFiveCombatTicks(float dt)
    {
        Shoot(Part.Head);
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
        Assert.That(Target.SkillUsed, Is.True);
    }

    [Test]
    public void StimCannotInterruptGuardDodgeOrShot()
    {
        StartRound(Footwork.Strafe, true);
        Shoot(Part.Torso);
        duel.Tick(Dt, guard, guard, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.SkillUsed, Is.False);
        duel.Tick(Dt, duck, duck, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.SkillUsed, Is.False);
        for (int i = 0; i < 6; i++) Step(default);
        duel.Tick(Dt, fire, fire, null);
        duel.Tick(Dt, stim, stim, null);
        Assert.That(Target.Phase, Is.EqualTo(Phase.Commit));
        Assert.That(Target.SkillUsed, Is.False);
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
    public void TrackUntilCommitAndKeepFullRecoveryAfterMiss()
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
        Assert.That(Shooter.FireQueued, Is.True);
    }

    [TestCase(.151f, false)]
    [TestCase(.150f, true)]
    [TestCase(.020f, true)]
    public void OnlyLatePressesQueueOneShotWithLiveAim(float left, bool accepted)
    {
        var tuning = new Tuning { countdown = 0, raiseTime = Dt, commitTime = Dt, recoveryTime = .5f };
        duel = new DuelRules(tuning);
        Step(fire);
        Step(default);
        Step(default);
        duel.Tick(tuning.recoveryTime - left, default, default, null);
        Assert.That(Shooter.CanQueueFire(tuning), Is.EqualTo(accepted));
        duel.Tick(left / 2, fire, fire, null);
        Assert.That(Shooter.FireQueued, Is.EqualTo(accepted));
        Step(accepted ? fire : default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Step(new Command { Aim = Vector3.UnitX });
        Assert.That(Shooter.FireQueued, Is.False);
        Assert.That(Shooter.Phase, Is.EqualTo(accepted ? Phase.Raise : Phase.Ready));
        if (!accepted) return;
        Assert.That(Shooter.Direction, Is.EqualTo(Vector3.UnitX));
        Step(new Command { Aim = Vector3.UnitY });
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Commit));
        Step(default);
        Assert.That(Shooter.Fired, Is.True);
        Assert.That(Shooter.Direction, Is.EqualTo(Vector3.UnitY));
        for (int i = 0; i < 5; i++) Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [Test]
    public void ChangingIntentClearsAnEarlyPress()
    {
        foreach (var cancel in new[] { guard, stim, fake })
        {
            StartRound(Footwork.Strafe, true);
            Step(fire);
            Step(default);
            Step(default);
            duel.Tick(Dt / 2, fire, fire, null);
            Assert.That(Shooter.FireQueued, Is.True);
            duel.Tick(Dt / 2, cancel, cancel, null);
            Assert.That(Shooter.FireQueued, Is.False);
            Step(default);
            Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        }
    }

    [Test]
    public void GuardHeldDuringCooldownKeepsAnEarlyPress()
    {
        duel = new DuelRules(new Tuning
        {
            countdown = 0,
            raiseTime = Dt,
            commitTime = Dt,
            recoveryTime = Dt,
            guardTime = Dt,
            guardCooldown = 20 * Dt
        });
        Step(guard);
        Step(default);
        Step(fire);
        Step(default);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Recover));
        Assert.That(Shooter.CanGuard, Is.False);
        var both = new Command { Guard = true, Fire = true };
        duel.Tick(Dt, both, both, null);
        Assert.That(Shooter.FireQueued, Is.True);
        Step(guard);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
    }

    [Test]
    public void LosingTheRoundDiscardsAQueuedShot()
    {
        duel = new DuelRules(new Tuning { hp = 25, countdown = 0, raiseTime = Dt, commitTime = Dt, recoveryTime = 3 * Dt });
        Step(fire);
        Step(default);
        Step(default);
        duel.Tick(Dt, fire, fire, null);
        duel.Tick(Dt, default, default, null);
        duel.Tick(Dt, fire, fire, (_, _) => Part.Torso);
        Assert.That(duel.Finished, Is.True);
        Assert.That(Shooter.FireQueued, Is.False);
        Assert.That(duel.NextRound(), Is.True);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
    }

    [TestCase(Footwork.Leans)]
    [TestCase(Footwork.Steps)]
    [TestCase(Footwork.Strafe)]
    public void ReturningLeanTimingIsIndependentOfDuckStepAndStrafe(Footwork mode)
    {
        var lateral = new Command { Dodge = 1, Move = 1 };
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
        Step(duck);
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
    public void PartialGuardCanBeRetriedWithoutCooldown()
    {
        StartRound(Footwork.Strafe, true);
        for (int i = 0; i < 3; i++)
        {
            Step(guard);
            Assert.That(Shooter.Guard, Is.EqualTo(.5f));
            Step(default);
            Assert.That(Shooter.Guard, Is.Zero);
            Assert.That(Shooter.GuardCooldown, Is.Zero);
        }
        Step(guard);
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(1));
    }

    [Test]
    public void FullGuardCostsCooldownEvenWhenLoweringIsInterrupted()
    {
        StartRound(Footwork.Strafe, true);
        Step(guard);
        Step(guard);
        Step(default);
        Assert.That(Shooter.GuardCooldown, Is.Zero);
        duel.Tick(Dt / 2, guard, guard, null);
        Assert.That(Shooter.Guard, Is.EqualTo(.75f));
        Step(default);
        Step(default);
        Assert.That(Shooter.GuardCooldown, Is.EqualTo(3 * Dt));
        Assert.That(Target.GuardCooldown, Is.Zero);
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
    public void DefaultRecoveryAllowsGuardImmediatelyAndAnotherRaiseAfter750ms()
    {
        var tuning = new Tuning { countdown = 0 };
        duel = new DuelRules(tuning);
        Step(fire);
        Step(default);
        duel.Tick(tuning.commitTime, default, default, (_, _) => Part.Miss);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Recover));
        Assert.That(Shooter.CanGuard, Is.True);
        for (int i = 0; i < 5; i++) Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Recover));
        Step(fire);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Ready));
        Assert.That(Shooter.FireQueued, Is.True);
        Step(default);
        Assert.That(Shooter.Phase, Is.EqualTo(Phase.Raise));
    }

    [Test]
    public void GuardCannotCancelAShotOrInterruptASideLean()
    {
        StartRound(Footwork.Leans, true);
        Step(fire);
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
    public void GuardRaisesWhileStandingUpFromADuck()
    {
        StartRound(Footwork.Strafe, true);
        Step(duck);
        Step(default);
        Assert.That(Shooter.Duck, Is.EqualTo(1));
        Assert.That(Shooter.CanGuard, Is.True);
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(.5f));
        Assert.That(Shooter.Duck, Is.EqualTo(.5f));
        Step(guard);
        Assert.That(Shooter.Guard, Is.EqualTo(1));
        Assert.That(Shooter.Duck, Is.Zero);
    }

    [Test]
    public void GuardTapEndsDuckWithoutResettingDodgeRecovery()
    {
        StartRound(Footwork.Strafe, true);
        Step(duck);
        Step(guard);
        Step(default);
        Assert.That(Shooter.Duck, Is.Zero);
        Assert.That(Shooter.GuardCooldown, Is.Zero);
        Step(duck);
        Assert.That(Shooter.CanDodge, Is.False);
        Assert.That(Shooter.CanGuard, Is.True);
        Step(default);
        Assert.That(Shooter.CanDodge, Is.True);
        Step(duck);
        Assert.That(Shooter.Duck, Is.EqualTo(.5f));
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
        Step(duck);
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
        var feet = Shooter.Feet;
        Assert.That(feet.Spread + feet.LeftBoot.X, Is.EqualTo(.25f).Within(.0001f));
        Assert.That(feet.Spread + feet.RightBoot.X, Is.Zero.Within(.0001f));
        Assert.That(feet.RightLift + feet.RightBoot.Y, Is.Zero.Within(.0001f));
        duel.Tick(.05f, default, default, null);
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
        Assert.That(Shooter.Step, Is.EqualTo(.25f));
        Step(new Command { Move = -.5f });
        Assert.That(Shooter.Feet.LeftLift, Is.Positive);
        duel.Reset();
        Assert.That(Shooter.Feet, Is.EqualTo(default(FootPose)));
    }

    [TestCase(1f)]
    [TestCase(-1f)]
    public void ResumingMidStrideDoesNotSwapBootsInOneTick(float direction)
    {
        StartRound(Footwork.Strafe);
        Step(new Command { Move = .96f * direction });
        Step(new Command { Move = .96f * direction });
        duel.Tick(.06f, default, default, null);
        var before = Shooter.Feet;
        var move = new Command { Move = direction };
        duel.Tick(.02f, asPlayer ? move : default, asPlayer ? default : move, null);
        var after = Shooter.Feet;
        Assert.That(Shooter.Step, Is.EqualTo(.52f * direction).Within(.0001f));
        // From 40% to 60% stride weight, each boot gains about a tenth of a step.
        Assert.That(after.Spread + after.LeftBoot.X - before.Spread - before.LeftBoot.X, Is.EqualTo(.1f).Within(.02f));
        Assert.That(after.Spread + after.RightBoot.X - before.Spread - before.RightBoot.X, Is.EqualTo(.1f).Within(.02f));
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
        duel.Tick(Dt, lean, duck, (_, _) =>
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
    public void DifficultyIsPreviewedAndOnlyAChangeClearsTheBotRead()
    {
        var current = new Tuning();
        var choice = current.Preview();
        choice.Easy = true;
        Assert.That(current.Easy, Is.False);
        Assert.That(current.ApplyLoadout(choice), Is.True);
        Assert.That(current.Easy, Is.True);
        Assert.That(current.ApplyLoadout(current.Preview()), Is.False);
        Assert.That(current.ApplyLoadout(new Tuning()), Is.True);
        Assert.That(current.Easy, Is.False);
    }

    [Test]
    public void PreviewLeavesTheLiveRoundAloneUntilConfirmed()
    {
        var t = new Tuning { Gun = Weapon.Revolver, revolverTorso = 37 };
        var choice = t.Preview();
        Assert.That(choice.Damage(Part.Torso), Is.EqualTo(37));
        choice.CycleWeapon();
        choice.QuickHands = true;
        choice.shields = false;
        Assert.That((t.Gun, t.QuickHands, t.shields), Is.EqualTo((Weapon.Revolver, false, true)));
        Assert.That(t.ApplyLoadout(choice), Is.True);
        Assert.That((t.Gun, t.QuickHands, t.shields), Is.EqualTo((Weapon.Shotgun, true, false)));
        choice.CycleWeapon();
        Assert.That(choice.RotateWeapons, Is.True);
        Assert.That(t.ApplyLoadout(choice), Is.True);
        t.Gun = Weapon.Revolver;
        Assert.That(t.ApplyLoadout(t.Preview()), Is.False);
        Assert.That(t.Gun, Is.EqualTo(Weapon.Pistol));
        t.CycleWeapon();
        Assert.That((t.Gun, t.RotateWeapons), Is.EqualTo((Weapon.Pistol, false)));
    }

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

public class FireReadChecks
{
    [TestCase(Weapon.Shotgun, .68f, .12f)]
    [TestCase(Weapon.Shotgun, .24f, .12f)]
    [TestCase(Weapon.Shotgun, .05f, .05f)]
    [TestCase(Weapon.Pistol, .68f, .68f)]
    [TestCase(Weapon.Revolver, .24f, .24f)]
    public void OnlyTheShotgunCapsTheBotsDuckChance(Weapon gun, float chance, float expected)
    {
        var tuning = new Tuning { Gun = gun };
        Assert.That(tuning.BotDuckChance(chance), Is.EqualTo(expected));
    }

    [Test]
    public void OnlyTheLatestPairOfShotsInThisRoundCounts()
    {
        var read = new FireRead();
        read.Record(.5f, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.Zero);
        read.Record(1.65f, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.EqualTo(1));
        read.Record(3.08f, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.EqualTo(.5f).Within(1e-5f));
        read.Record(5, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.Zero);
        read.Record(6.2f, 1.22f, 1.64f);
        read.Reset();
        Assert.That(read.Strength, Is.Zero);
        read.Record(.5f, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.Zero);
    }

    [Test]
    public void FixedTicksAtTheIntervalLimitsGiveTheExactResponse()
    {
        var read = new FireRead();
        float time = 20;
        read.Record(time, 1.22f, 1.64f);
        for (int i = 0; i < 61; i++) time += .019999992f;
        read.Record(time, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.EqualTo(1));
        for (int i = 0; i < 82; i++) time += .019999992f;
        read.Record(time, 1.22f, 1.64f);
        Assert.That(read.Strength, Is.Zero);
    }

    [Test]
    public void ZeroIntervalsDisableTheRapidFireResponse()
    {
        var read = new FireRead();
        read.Record(1, 0, 0);
        read.Record(2, 0, 0);
        Assert.That(read.Strength, Is.Zero);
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
