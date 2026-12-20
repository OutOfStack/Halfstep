using System;
using System.Numerics;

namespace Halfstep;

public enum Part { Miss, Head, Torso, GunArm, GuardArm, Leg }
public enum Phase { Ready, Raise, Commit, Recover }

[Serializable]
public sealed class Tuning
{
    // Keep the field names shared by Unity scene serialization and the playtest scripts.
#pragma warning disable CA1051
    public int hp = 100, head = 55, torso = 35, gunArm = 18, guardArm = 15, leg = 20;
    public float countdown = 3f;
    public float raiseTime = 0.24f, commitTime = 0.26f, recoveryTime = 1.1f;
    public float dodgeTime = 0.08f, holdTime = 0.30f, returnTime = 0.18f, dodgeRecovery = 0.32f;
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
    public int Dodge { get; set; } // -1 left, 1 right, 2 duck
}

public sealed class Fighter
{
    public int HP { get; internal set; }
    public Phase Phase { get; private set; }
    public Vector3 Direction { get; private set; }
    public bool Fired { get; internal set; }
    public Part Hit { get; internal set; }
    public float Lean { get; private set; }
    public float Duck { get; private set; }
    public bool CanDodge => dodge == 0;

    int dodge;
    float dodgeAge, remaining;

    internal void Reset(int hp)
    {
        HP = hp;
        Phase = Phase.Ready;
        Direction = default;
        Fired = false;
        Hit = Part.Miss;
        dodge = 0;
        dodgeAge = remaining = Lean = Duck = 0;
    }

    internal void Advance(float dt, Command input, Tuning t)
    {
        if (CanDodge && input.Dodge != 0)
        {
            dodge = input.Dodge;
            dodgeAge = 0;
        }
        if (!CanDodge)
        {
            dodgeAge += dt;
            float returning = dodgeAge - t.dodgeTime - t.holdTime;
            float reach = 1f;
            if (dodgeAge < t.dodgeTime) reach = dodgeAge / t.dodgeTime;
            else if (returning >= t.returnTime) reach = 0;
            else if (returning > 0) reach -= returning / t.returnTime;
            Duck = dodge == 2 ? reach : 0;
            Lean = dodge == 2 ? 0 : dodge * reach;
            if (returning >= t.returnTime + t.dodgeRecovery)
                dodge = 0;
        }

        if (Phase is Phase.Ready or Phase.Raise)
            Direction = input.Aim;

        remaining -= dt;
        switch (Phase)
        {
            case Phase.Ready when input.Fire:
                Phase = Phase.Raise;
                remaining = t.raiseTime;
                break;
            case Phase.Raise when remaining <= 0:
                Phase = Phase.Commit;
                remaining = t.commitTime;
                break;
            case Phase.Commit when remaining <= 0:
                Fired = true;
                Phase = Phase.Recover;
                remaining = t.recoveryTime;
                break;
            case Phase.Recover when remaining <= 0:
                Phase = Phase.Ready;
                break;
        }
    }
}

public sealed class DuelRules
{
    readonly Tuning tuning;
    public Fighter Player { get; } = new Fighter();
    public Fighter Bot { get; } = new Fighter();
    public float Countdown { get; private set; }
    public bool Finished => Player.HP == 0 || Bot.HP == 0;

    public DuelRules(Tuning tuning)
    {
        this.tuning = tuning;
        Reset();
    }

    public void Reset()
    {
        Countdown = tuning.countdown;
        Player.Reset(tuning.hp);
        Bot.Reset(tuning.hp);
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

        // Both rays see this tick's poses, even if the first hit would be lethal.
        Player.Advance(dt, player, tuning);
        Bot.Advance(dt, bot, tuning);
        if (Player.Fired) Player.Hit = trace(true, Player.Direction);
        if (Bot.Fired) Bot.Hit = trace(false, Bot.Direction);
        Bot.HP = Math.Max(0, Bot.HP - tuning.Damage(Player.Hit));
        Player.HP = Math.Max(0, Player.HP - tuning.Damage(Bot.Hit));
    }
}
