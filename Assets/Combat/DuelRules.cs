using System;
using System.Collections.Generic;
using System.Numerics;

namespace Halfstep;

public enum Part { Miss, Head, Torso, GunArm, GuardArm, Leg, Shield }
public enum Phase { Ready, Raise, Commit, Recover, Inject, Feint, Reload }
public enum Footwork { Strafe, Steps, Leans }
public enum Weapon { Pistol, Revolver, Shotgun }

[Serializable]
public sealed class Tuning
{
    // Keep the field names shared by Unity scene serialization and the playtest scripts.
#pragma warning disable CA1051
    public int hp = 100, head = 40, torso = 25, gunArm = 13, guardArm = 11, leg = 15;
    public int roundsToWin = 3;
    public int stimHealth = 20;
    public float stimTime = 1f;
    public float countdown = 3f;
    public float raiseTime = .10f, commitTime = .26f, recoveryTime = .75f;
    public float fireBufferTime = .15f;
    public float feintRecovery = .32f;
    public float dodgeTime = 0.08f, leanTime = 0.12f;
    public float holdTime = 0.30f, returnTime = 0.18f, dodgeRecovery = 0.32f;
    public Footwork footwork = Footwork.Strafe;
    public float strafeTime = .26f; // Seconds from center to either edge at full input.
    public float footSettleTime = .10f;
    public float strafeLean = .32f; // Fraction of one step, about 15 cm at the default spacing.
    public bool shields = true;
    public float guardTime = .15f, guardCooldown = 2f;
    public float revolverCommitTime = .35f, revolverRecoveryTime = .90f, revolverReloadTime = 1.8f;
    public int revolverHead = 48, revolverTorso = 34, revolverGunArm = 17, revolverGuardArm = 15, revolverLeg = 20;
    public float shotgunCommitTime = .35f, shotgunRecoveryTime = .9f, shotgunReloadTime = 2f;
    public float spreadDegrees = 2.1f;
    public int centerDamage = 10, pelletDamage = 5;
    public float shotgunDuckCap = .12f;
    public float quickHandsTime = .6f;
#pragma warning restore CA1051

    public Weapon Gun { get; set; }
    public bool RotateWeapons { get; set; }
    public bool QuickHands { get; set; }
    public bool Easy { get; set; }
    public int Capacity => Gun switch { Weapon.Revolver => 6, Weapon.Shotgun => 2, _ => 0 };
    public float ActiveCommitTime => Gun switch { Weapon.Revolver => revolverCommitTime, Weapon.Shotgun => shotgunCommitTime, _ => commitTime };
    public float ActiveRecoveryTime => Gun switch { Weapon.Revolver => revolverRecoveryTime, Weapon.Shotgun => shotgunRecoveryTime, _ => recoveryTime };
    public float ReloadTime => Gun switch { Weapon.Revolver => revolverReloadTime, Weapon.Shotgun => shotgunReloadTime, _ => 0 };
    public Weapon NextGun => Gun switch { Weapon.Pistol => Weapon.Revolver, Weapon.Revolver => Weapon.Shotgun, _ => Weapon.Pistol };

    public float BotDuckChance(float chance) => Gun == Weapon.Shotgun ? MathF.Min(chance, shotgunDuckCap) : chance;

    public Tuning Preview()
    {
        var preview = (Tuning)MemberwiseClone();
        if (RotateWeapons) preview.Gun = Weapon.Pistol;
        return preview;
    }

    public void CycleWeapon()
    {
        bool rotate = !RotateWeapons && Gun == Weapon.Shotgun;
        Gun = RotateWeapons ? Weapon.Pistol : NextGun;
        RotateWeapons = rotate;
    }

    public bool ApplyLoadout(Tuning choice)
    {
        bool changed = RotateWeapons != choice.RotateWeapons || (!RotateWeapons && Gun != choice.Gun)
            || QuickHands != choice.QuickHands || shields != choice.shields || Easy != choice.Easy;
        Gun = choice.Gun;
        RotateWeapons = choice.RotateWeapons;
        QuickHands = choice.QuickHands;
        shields = choice.shields;
        Easy = choice.Easy;
        return changed;
    }

    public int Damage(Part part) => part switch
    {
        Part.Shield or Part.Miss => 0,
        _ when Gun == Weapon.Shotgun => centerDamage,
        Part.Head => Gun == Weapon.Revolver ? revolverHead : head,
        Part.Torso => Gun == Weapon.Revolver ? revolverTorso : torso,
        Part.GunArm => Gun == Weapon.Revolver ? revolverGunArm : gunArm,
        Part.GuardArm => Gun == Weapon.Revolver ? revolverGuardArm : guardArm,
        Part.Leg => Gun == Weapon.Revolver ? revolverLeg : leg,
        _ => 0
    };
}

public struct Command
{
    public Vector3 Aim { get; set; }
    public bool Fire { get; set; }
    public bool Feint { get; set; }
    public bool UseSkill { get; set; }
    public bool Guard { get; set; }
    public float Move { get; set; } // Held horizontal input, -1 to 1.
    public float Lean { get; set; } // Held independently of travel in free movement.
    public int Dodge { get; set; } // -1 left, 1 right, 2 duck
}

// One lead-and-follow cycle per step. Reversing travel retraces the current stride.
public readonly record struct FootPose(float Spread, float LeftLift, float RightLift,
    Vector2 LeftBoot = default, Vector2 RightBoot = default)
{
    public static FootPose At(float travel, float weight)
    {
        if (weight == 0) return default;
        float phase = travel - MathF.Floor(travel);
        float edge = Math.Min(phase, 1 - phase);
        // Plant the supporting foot for the outer fifths, rounding the changeover.
        float bend = Math.Max(0, edge - .2f);
        float spread = edge - bend * bend / .6f;
        float left = Lift(1 - phase), right = Lift(phase);
        // Share the settling motion between both boots where the support foot changes.
        float bias = Math.Min(1, 4 * (.5f - edge));
        bias *= bias * (3 - 2 * bias);
        return new(spread * weight, left * weight, right * weight, Boot(phase < .5f), Boot(phase >= .5f));

        // Visual offsets only. Keep the sole fixed through the rounded crossover.
        // On a stop, land the free foot first, then pick up the trailing boot.
        Vector2 Boot(bool planted)
        {
            float reach = Math.Clamp(2 * weight - (planted ? 0 : 1), 0, 1);
            float lift = Math.Abs(left - right);
            float pickup = 4 * reach * (1 - reach) * edge * bias;
            float extension = weight + (reach - weight) * bias;
            return new(edge * extension - spread * weight, pickup - (planted ? 0 : lift * (weight - reach)));
        }

        static float Lift(float t)
        {
            const float swing = .59f;
            if (t >= swing) return 0;
            float arc = MathF.Sin(MathF.PI * t / swing);
            return arc * arc;
        }
    }

    public static FootPose Lerp(FootPose a, FootPose b, float t) =>
        new(float.Lerp(a.Spread, b.Spread, t), float.Lerp(a.LeftLift, b.LeftLift, t), float.Lerp(a.RightLift, b.RightLift, t),
            Vector2.Lerp(a.LeftBoot, b.LeftBoot, t), Vector2.Lerp(a.RightBoot, b.RightBoot, t));
}

public sealed class Fighter
{
    // Unity's 0.019999992 s tick accumulates about 1.5 microseconds of error over a 90-tick reload.
    const float TimingTolerance = .000002f;
    public int HP { get; internal set; }
    public Phase Phase { get; private set; }
    public Vector3 Direction { get; private set; }
    public bool Entered(Phase phase) => Phase == phase && lastPhase != phase; // On this combat tick.
    public bool Fired { get; internal set; }
    public int ShotsFired { get; private set; }
    public int RoundsLeft { get; private set; }
    public int PelletsHit { get; internal set; }
    public int ShotDamage { get; internal set; }
    public int RayIndex { get; internal set; }
    public float ReloadProgress(Tuning t) => Phase == Phase.Reload && t.ReloadTime > 0
        ? Math.Clamp(1 - remaining / t.ReloadTime, 0, 1) : 0;
    public float RecoveryProgress(Tuning t) => Phase == Phase.Recover && t.ActiveRecoveryTime > 0
        ? Math.Clamp(1 - remaining / t.ActiveRecoveryTime, 0, 1) : 0;
    public float CommitProgress(Tuning t) => Phase == Phase.Commit && t.ActiveCommitTime > 0
        ? Math.Clamp(1 - remaining / t.ActiveCommitTime, 0, 1) : 0;
    public Equipment Kit { get; set; }
    public int FeintsLeft { get; private set; }
    public bool FeintUsed => FeintsLeft == 0;
    public Part Hit { get; internal set; }
    public float Lean { get; private set; }
    public float Duck { get; private set; }
    public int Lane { get; private set; }
    public float Step { get; private set; } // Continuous offset in step lengths, -1 to 1.
    public FootPose Feet { get; private set; }
    public float HeadOffset => Step + Lean;
    public bool AtBoundary(int move) => move is -1 or 1 && Lane == move;
    public float Guard { get; private set; }
    public float GuardCooldown { get; private set; }
    public bool CanGuard => dodge is 0 or 2 && GuardCooldown == 0 && Phase is Phase.Ready or Phase.Recover;
    public bool CanDodge => dodge == 0 && Guard == 0 && Phase != Phase.Inject;
    public bool SkillUsed { get; private set; }
    public bool Hastened => boost > 0;
    public bool Activated { get; private set; }
    public float StimProgress { get; private set; }
    public bool CanInject => !SkillUsed && HP > 0 && HP < maxHP && Phase == Phase.Ready && CanDodge;
    public bool FireQueued { get; private set; }
    public bool CanQueueFire(Tuning t) => Phase is Phase.Recover or Phase.Reload && Guard == 0 &&
        t.fireBufferTime > 0 && remaining - Math.Min(boost, remaining * .5f) <= t.fireBufferTime + TimingTolerance;
    public void CancelQueuedFire() => FireQueued = false;

    internal bool FiresNextTick(float dt) => Phase == Phase.Commit && remaining <= dt + Math.Min(boost, dt);

    // The local view can lead the confirmed simulation. Never trace a shot against this copy.
    internal Fighter Predict(Queue<Command> pending, float dt, Tuning tuning)
    {
        var copy = (Fighter)MemberwiseClone();
        foreach (var command in pending)
        {
            copy.Fired = false;
            copy.Advance(dt, command, tuning);
        }
        return copy;
    }

    Phase lastPhase;
    int dodge, maxHP;
    bool plannedFeint, guardReachedFull, duckInterrupted;
    float dodgeAge, remaining, stride, strideWeight, boost;
    double stimElapsed;

    internal void Reset(Tuning t, bool newMatch)
    {
        HP = maxHP = t.hp;
        RoundsLeft = t.Capacity;
        PelletsHit = RayIndex = ShotDamage = 0;
        if (newMatch || (Kit & Equipment.ReserveCell) != 0) SkillUsed = false;
        Activated = false;
        boost = 0;
        stimElapsed = 0;
        StimProgress = 0;
        Phase = lastPhase = Phase.Ready;
        Direction = default;
        Fired = false;
        ShotsFired = 0;
        FireQueued = false;
        FeintsLeft = (Kit & Equipment.DoubleBluff) != 0 ? 2 : 1;
        plannedFeint = false;
        guardReachedFull = false;
        Hit = Part.Miss;
        dodge = 0;
        Lane = 0;
        Step = 0;
        Feet = default;
        stride = strideWeight = 0;
        dodgeAge = remaining = Lean = Duck = Guard = GuardCooldown = 0;
    }

    internal void Advance(float dt, Command input, Tuning t)
    {
        lastPhase = Phase;
        float start = Step;
        AdvanceActions(dt, input, t);
        float blend = t.footSettleTime > 0 ? dt / t.footSettleTime : 1;
        if (Step != start)
        {
            stride += Step - start;
            strideWeight = strideWeight == 0 ? 1 : Math.Min(1, strideWeight + blend);
        }
        else
        {
            strideWeight = Math.Max(0, strideWeight - blend);
            if (strideWeight == 0) stride = 0;
        }
        Feet = FootPose.At(stride, strideWeight);
    }

    void AdvanceActions(float dt, Command input, Tuning t)
    {
        GuardCooldown = Math.Max(0, GuardCooldown - dt);
        Activated = t.QuickHands && input.UseSkill && !SkillUsed && t.quickHandsTime > 0 &&
            Phase is Phase.Recover or Phase.Reload && remaining > t.fireBufferTime + TimingTolerance;
        if (Activated)
        {
            SkillUsed = true;
            boost = t.quickHandsTime;
        }
        // P27: remember only the trigger press. Use live aim on the first ordinary ready tick.
        // Holding guard while the shield can't move leaves the press alone.
        if ((!t.QuickHands && input.UseSkill) || input.Feint || (t.shields && input.Guard && (Guard > 0 || CanGuard)))
            FireQueued = false;
        else if (FireQueued && Phase == Phase.Ready)
        {
            input.Fire = true;
            FireQueued = false;
        }
        else if (input.Fire && CanQueueFire(t))
            FireQueued = true;

        if (!t.QuickHands && input.UseSkill && CanInject && t.stimHealth > 0 && t.stimTime > 0)
        {
            SkillUsed = true;
            Phase = Phase.Inject;
        }
        if (Phase == Phase.Inject)
        {
            if (t.footwork == Footwork.Strafe) LeanTowards(0, dt, t);
            // Apply just this tick's gain so a hit during the injection still counts.
            int previous = (int)(StimProgress * t.stimHealth);
            stimElapsed += dt;
            // Unity reports the 20 ms tick as 0.019999992 s. Round before awarding whole HP.
            StimProgress = Math.Min(1, (float)Math.Round(stimElapsed / t.stimTime, 6));
            HP = Math.Min(maxHP, HP + (int)(StimProgress * t.stimHealth) - previous);
            if (StimProgress == 1) Phase = Phase.Ready;
            return;
        }
        bool guarding = t.shields && input.Guard && CanGuard;
        if (guarding)
        {
            Guard = Math.Min(1, Guard + dt / t.guardTime);
            guardReachedFull |= Guard == 1;
        }
        else if (Guard > 0)
        {
            Guard = Math.Max(0, Guard - dt / t.guardTime);
            if (Guard == 0 && guardReachedFull)
            {
                GuardCooldown = (Kit & Equipment.FlashCoil) != 0 ? t.guardCooldown / 2 : t.guardCooldown;
                guardReachedFull = false;
            }
        }

        if (CanDodge && t.footwork == Footwork.Strafe && input.Dodge != 2)
        {
            float travel = t.strafeTime > 0 ? Math.Clamp(input.Move, -1, 1) * dt / t.strafeTime : 0;
            Step = Math.Clamp(Step + travel, -1, 1);
        }
        else if (CanDodge && input.Dodge is -1 or 1 or 2 && !AtBoundary(input.Dodge))
        {
            dodge = input.Dodge;
            dodgeAge = 0;
            duckInterrupted = false;
            if (t.footwork == Footwork.Steps && dodge != 2) Lane += dodge;
        }
        if (dodge != 0)
        {
            dodgeAge += dt;
            float duration = t.footwork == Footwork.Leans && dodge != 2 ? t.leanTime : t.dodgeTime;
            float returning = dodgeAge - duration - t.holdTime;
            float reach = dodgeAge < duration ? dodgeAge / duration : 1;
            if (t.footwork == Footwork.Steps && dodge != 2)
                Step = Lane - dodge * (1 - reach);
            else
            {
                if (returning >= t.returnTime) reach = 0;
                else if (returning > 0) reach -= returning / t.returnTime;
                if (dodge == 2)
                {
                    // Stand up with the shield, even on a tap. Keep the original dodge recovery.
                    duckInterrupted |= guarding;
                    Duck = duckInterrupted ? Math.Clamp(Duck - dt / t.guardTime, 0, reach) : reach;
                }
                else Lean = dodge * reach;
            }
            if (returning >= t.returnTime + t.dodgeRecovery)
                dodge = 0;
        }

        if (t.footwork == Footwork.Strafe)
            LeanTowards(CanDodge ? input.Lean : 0, dt, t);

        if (Phase is Phase.Ready or Phase.Raise)
            Direction = input.Aim;

        // Speed up the existing recovery or reload animation without skipping its cues.
        float saved = Math.Min(boost, dt);
        remaining -= dt + saved;
        boost -= saved;
        switch (Phase)
        {
            case Phase.Ready when Guard == 0 && (input.Fire || (input.Feint && !FeintUsed)):
                plannedFeint = input.Feint && !FeintUsed;
                Phase = Phase.Raise;
                remaining = t.raiseTime;
                break;
            case Phase.Raise when !FeintUsed && (input.Feint || (plannedFeint && remaining <= TimingTolerance)):
                FeintsLeft--;
                Phase = Phase.Feint;
                remaining = t.feintRecovery;
                break;
            case Phase.Raise when remaining <= TimingTolerance:
                Phase = Phase.Commit;
                remaining = t.ActiveCommitTime;
                break;
            case Phase.Commit when remaining <= 0:
                Fired = true;
                ShotsFired++;
                if (RoundsLeft > 0) RoundsLeft--;
                bool reload = t.Capacity > 0 && RoundsLeft == 0;
                Phase = reload ? Phase.Reload : Phase.Recover;
                remaining = reload ? t.ReloadTime : t.ActiveRecoveryTime;
                break;
            case Phase.Feint when remaining <= 0:
            case Phase.Recover or Phase.Reload when remaining <= TimingTolerance:
                if (Phase == Phase.Reload) RoundsLeft = t.Capacity;
                boost = 0;
                Phase = Phase.Ready;
                break;
        }
    }

    void LeanTowards(float input, float dt, Tuning t)
    {
        float reach = Math.Clamp(t.strafeLean, 0, 1);
        float target = Math.Clamp(input, -1, 1) * reach;
        float delta = t.leanTime > 0 ? reach * dt / t.leanTime : float.PositiveInfinity;
        // Feet keep their full travel. Only the upper body runs out of room at the rail.
        float next = Math.Clamp(target, Lean - delta, Lean + delta);
        Lean = Math.Clamp(next, -1 - Step, 1 - Step);
    }
}

// Shots report the target's actual HP change. Stims and feints have no hit location.
public readonly record struct RoundEvent(float Time, bool Local, Part? Hit, int HpChange, bool Feint = false, int Pellets = 0, bool QuickHands = false);

public sealed class DuelRules
{
    readonly Tuning tuning;
    readonly List<RoundEvent> history = [];
    public IReadOnlyList<RoundEvent> History => history;
    public float RoundTime { get; private set; }
    public Fighter Player { get; } = new Fighter();
    public Fighter Bot { get; } = new Fighter();
    public float Countdown { get; private set; }
    public bool Finished => Player.HP == 0 || Bot.HP == 0;
    public int PlayerWins { get; private set; }
    public int BotWins { get; private set; }
    public int WinsRequired { get; private set; }
    public bool MatchFinished => PlayerWins >= WinsRequired || BotWins >= WinsRequired;

    public DuelRules(Tuning tuning)
    {
        this.tuning = tuning;
        Reset();
    }

    public void Reset()
    {
        if (tuning.RotateWeapons) tuning.Gun = Weapon.Pistol;
        PlayerWins = BotWins = 0;
        WinsRequired = Math.Max(1, tuning.roundsToWin);
        ResetFighters(newMatch: true);
    }

    public bool NextRound()
    {
        if (!Finished || MatchFinished) return false;
        if (tuning.RotateWeapons) tuning.Gun = tuning.NextGun;
        ResetFighters(newMatch: false);
        return true;
    }

    void ResetFighters(bool newMatch)
    {
        history.Clear();
        RoundTime = 0;
        Countdown = tuning.countdown;
        Player.Reset(tuning, newMatch);
        Bot.Reset(tuning, newMatch);
    }

    public void Tick(float dt, Command player, Command bot, Func<bool, Vector3, Part> trace)
    {
        Player.Fired = Bot.Fired = false;
        Player.Hit = Bot.Hit = Part.Miss;
        if (Finished) return;
        if (Countdown > 0)
        {
            Countdown = Math.Max(0, Countdown - dt);
            return;
        }

        RoundTime += dt;
        Advance(Player, player, dt, true);
        Advance(Bot, bot, dt, false);

        // Both rays see this tick's poses, even if the first hit would be lethal.
        if (Player.Fired) TraceShot(Player, true, trace);
        if (Bot.Fired) TraceShot(Bot, false, trace);
        if (Player.Fired) ApplyShot(true, Player, Bot);
        if (Bot.Fired) ApplyShot(false, Bot, Player);
        if (!Finished) return;
        Player.CancelQueuedFire();
        Bot.CancelQueuedFire();
        if (Player.HP > 0) PlayerWins++;
        if (Bot.HP > 0) BotWins++;
    }

    public const int PelletCount = 7;

    void TraceShot(Fighter shooter, bool local, Func<bool, Vector3, Part> trace)
    {
        shooter.RayIndex = shooter.PelletsHit = 0;
        var aim = shooter.Direction;
        shooter.Hit = trace(local, aim);
        shooter.ShotDamage = tuning.Damage(shooter.Hit);
        if (tuning.Gun != Weapon.Shotgun) return;

        // A fixed hexagon around the locked ray. A shield occludes only the pellets it catches.
        if (shooter.Hit is not (Part.Miss or Part.Shield)) shooter.PelletsHit++;
        if (aim == default) aim = Vector3.UnitZ;
        var axis = Math.Abs(aim.Y) > .99f ? Vector3.UnitZ : Vector3.UnitY;
        var right = Vector3.Normalize(Vector3.Cross(axis, aim));
        var up = Vector3.Cross(aim, right);
        float spread = MathF.Tan(tuning.spreadDegrees * MathF.PI / 180);
        for (int i = 1; i < PelletCount; i++)
        {
            shooter.RayIndex = i;
            var (sin, cos) = MathF.SinCos((i - 1) * MathF.Tau / (PelletCount - 1));
            var part = trace(local, Vector3.Normalize(aim + spread * (right * cos + up * sin)));
            if (part == Part.Miss) continue;
            if (shooter.Hit is Part.Miss or Part.Shield) shooter.Hit = part;
            if (part == Part.Shield) continue;
            shooter.PelletsHit++;
            shooter.ShotDamage += tuning.pelletDamage;
        }
    }

    void ApplyShot(bool local, Fighter shooter, Fighter target)
    {
        int before = target.HP;
        target.HP = Math.Max(0, before - shooter.ShotDamage);
        history.Add(new(RoundTime, local, shooter.Hit, target.HP - before, Pellets: shooter.PelletsHit));
    }

    void Advance(Fighter fighter, Command input, float dt, bool local)
    {
        int before = fighter.HP;
        fighter.Advance(dt, input, tuning);
        if (fighter.Activated)
            history.Add(new(RoundTime, local, null, 0, QuickHands: true));
        if (fighter.Entered(Phase.Feint))
            history.Add(new(RoundTime, local, null, 0, Feint: true));
        int gain = fighter.HP - before;
        if (gain <= 0) return;
        // Combine healing ticks until a shot or feint intervenes.
        for (int i = history.Count - 1; i >= 0 && history[i].HpChange > 0; i--)
        {
            var heal = history[i];
            if (heal.Local != local) continue;
            history[i] = heal with { HpChange = heal.HpChange + gain };
            return;
        }
        history.Add(new(RoundTime, local, null, gain));
    }
}
