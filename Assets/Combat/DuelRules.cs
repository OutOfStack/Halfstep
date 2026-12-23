using System;
using System.Collections.Generic;
using System.Numerics;

namespace Halfstep;

public enum Part { Miss, Head, Torso, GunArm, GuardArm, Leg, Shield }
public enum Phase { Ready, Raise, Commit, Recover, Inject, Feint }
public enum Footwork { Strafe, Steps, Leans }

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
#pragma warning restore CA1051

    internal int Damage(Part part) => part switch
    {
        Part.Head => head,
        Part.Torso => torso,
        Part.GunArm => gunArm,
        Part.GuardArm => guardArm,
        Part.Leg => leg,
        _ => 0
    };
}

public struct Command
{
    public Vector3 Aim { get; set; }
    public bool Fire { get; set; }
    public bool Feint { get; set; }
    public bool Stim { get; set; }
    public bool Guard { get; set; }
    public float Move { get; set; } // Held horizontal input, -1 to 1.
    public float Lean { get; set; } // Held independently of travel in free movement.
    public int Dodge { get; set; } // -1 left, 1 right, 2 duck
}

// One lead-and-follow cycle per step. Reversing travel retraces the current stride.
public readonly record struct FootPose(float Spread, float LeftLift, float RightLift)
{
    public static FootPose At(float travel, float weight)
    {
        if (weight == 0) return default;
        float phase = travel - MathF.Floor(travel);
        float edge = Math.Min(phase, 1 - phase);
        // Plant the supporting foot for the outer fifths, rounding the changeover.
        float bend = Math.Max(0, edge - .2f);
        float spread = edge - bend * bend / .6f;
        return new(spread * weight, Lift(1 - phase) * weight, Lift(phase) * weight);

        static float Lift(float t)
        {
            const float swing = .59f;
            if (t >= swing) return 0;
            float arc = MathF.Sin(MathF.PI * t / swing);
            return arc * arc;
        }
    }

    public static FootPose Lerp(FootPose a, FootPose b, float t) =>
        new(float.Lerp(a.Spread, b.Spread, t), float.Lerp(a.LeftLift, b.LeftLift, t), float.Lerp(a.RightLift, b.RightLift, t));
}

public sealed class Fighter
{
    // Five Unity ticks of 0.019999992 s should finish a 100 ms raise.
    const float TimingTolerance = .000001f;
    public int HP { get; internal set; }
    public Phase Phase { get; private set; }
    public Vector3 Direction { get; private set; }
    public bool Entered(Phase phase) => Phase == phase && lastPhase != phase; // On this combat tick.
    public bool Fired { get; internal set; }
    public bool FeintUsed { get; private set; }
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
    public bool StimUsed { get; private set; }
    public float StimProgress { get; private set; }
    public bool CanInject => !StimUsed && HP > 0 && HP < maxHP && Phase == Phase.Ready && CanDodge;
    public bool FireQueued { get; private set; }
    public bool CanQueueFire(Tuning t) => Phase == Phase.Recover && Guard == 0 &&
        t.fireBufferTime > 0 && remaining <= t.fireBufferTime + TimingTolerance;
    public void CancelQueuedFire() => FireQueued = false;

    Phase lastPhase;
    int dodge, maxHP;
    bool plannedFeint, guardReachedFull, duckInterrupted;
    float dodgeAge, remaining, stride, strideWeight;
    double stimElapsed;

    internal void Reset(int hp, bool newMatch)
    {
        HP = maxHP = hp;
        if (newMatch) StimUsed = false;
        stimElapsed = 0;
        StimProgress = 0;
        Phase = lastPhase = Phase.Ready;
        Direction = default;
        Fired = false;
        FireQueued = false;
        FeintUsed = plannedFeint = false;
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
        // P27: remember only the trigger press. Use live aim on the first ordinary ready tick.
        // Holding guard while the shield can't move leaves the press alone.
        if (input.Stim || input.Feint || (t.shields && input.Guard && (Guard > 0 || CanGuard)))
            FireQueued = false;
        else if (FireQueued && Phase == Phase.Ready)
        {
            input.Fire = true;
            FireQueued = false;
        }
        else if (input.Fire && CanQueueFire(t))
            FireQueued = true;

        if (input.Stim && CanInject && t.stimHealth > 0 && t.stimTime > 0)
        {
            StimUsed = true;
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
                GuardCooldown = t.guardCooldown;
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

        remaining -= dt;
        switch (Phase)
        {
            case Phase.Ready when Guard == 0 && (input.Fire || (input.Feint && !FeintUsed)):
                plannedFeint = input.Feint && !FeintUsed;
                Phase = Phase.Raise;
                remaining = t.raiseTime;
                break;
            case Phase.Raise when !FeintUsed && (input.Feint || (plannedFeint && remaining <= TimingTolerance)):
                FeintUsed = true;
                Phase = Phase.Feint;
                remaining = t.feintRecovery;
                break;
            case Phase.Raise when remaining <= TimingTolerance:
                Phase = Phase.Commit;
                remaining = t.commitTime;
                break;
            case Phase.Commit when remaining <= 0:
                Fired = true;
                Phase = Phase.Recover;
                remaining = t.recoveryTime;
                break;
            case Phase.Feint or Phase.Recover when remaining <= 0:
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
public readonly record struct RoundEvent(float Time, bool Local, Part? Hit, int HpChange, bool Feint = false);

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
        PlayerWins = BotWins = 0;
        WinsRequired = Math.Max(1, tuning.roundsToWin);
        ResetFighters(newMatch: true);
    }

    public bool NextRound()
    {
        if (!Finished || MatchFinished) return false;
        ResetFighters(newMatch: false);
        return true;
    }

    void ResetFighters(bool newMatch)
    {
        history.Clear();
        RoundTime = 0;
        Countdown = tuning.countdown;
        Player.Reset(tuning.hp, newMatch);
        Bot.Reset(tuning.hp, newMatch);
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
        if (Player.Fired) Player.Hit = trace(true, Player.Direction);
        if (Bot.Fired) Bot.Hit = trace(false, Bot.Direction);
        if (Player.Fired) ApplyShot(true, Player.Hit, Bot);
        if (Bot.Fired) ApplyShot(false, Bot.Hit, Player);
        if (!Finished) return;
        Player.CancelQueuedFire();
        Bot.CancelQueuedFire();
        if (Player.HP > 0) PlayerWins++;
        if (Bot.HP > 0) BotWins++;
    }

    void ApplyShot(bool local, Part hit, Fighter target)
    {
        int before = target.HP;
        target.HP = Math.Max(0, before - tuning.Damage(hit));
        history.Add(new(RoundTime, local, hit, target.HP - before));
    }

    void Advance(Fighter fighter, Command input, float dt, bool local)
    {
        int before = fighter.HP;
        fighter.Advance(dt, input, tuning);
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
