using System;

namespace Halfstep;

public enum RunPage { Board, Ride, Fight, Victory, Result }

[Flags]
public enum Equipment { None = 0, FlashCoil = 1, DoubleBluff = 2, ReserveCell = 4 }

public sealed class BountyRun
{
    static readonly (string Name, string Station, int Pay)[] Contracts =
    [
        ("RUST JACK", "REDROCK STATION", 100),
        ("SABLE", "NIGHTFALL MINE", 150),
        ("THE WARDEN", "THE FOUNDRY", 250)
    ];
    static readonly (Equipment Item, string Name, string Effect, int Price)[] Shop =
    [
        (Equipment.FlashCoil, "FLASH COIL", "Halve shield cooldown", 100),
        (Equipment.DoubleBluff, "DOUBLE BLUFF", "Two feints per round", 100),
        (Equipment.ReserveCell, "RESERVE CELL", "Refresh skill each round", 200)
    ];

    public BountyRun(Tuning choice, int best)
    {
        Loadout = choice.Preview();
        Loadout.shields = true;
        Best = best;
    }

    public Tuning Loadout { get; }
    public string Gun => Loadout.RotateWeapons ? "ROTATION" : Loadout.Gun switch
    {
        Weapon.Revolver => "LONGSPUR",
        Weapon.Shotgun => "RATTLER",
        _ => "SIDEWINDER"
    };
    public bool QuickHands => Loadout.QuickHands;
    public RunPage Page { get; private set; }
    public int Stage { get; private set; } = 1;
    public static string Target(int index) => Contracts[index].Name;
    public string Rival => Target(Stage - 1);
    public string Station => Contracts[Stage - 1].Station;
    public int LastReward { get; private set; }
    public int Credits { get; private set; }
    public int Earned { get; private set; }
    public int Best { get; private set; }
    public int Wins { get; private set; }
    public int Losses { get; private set; }
    public int MatchWins { get; private set; }
    public int MatchLosses { get; private set; }
    public int Shots { get; private set; }
    public int Hits { get; private set; }
    public int Headshots { get; private set; }
    public int Rounds { get; private set; }
    public float Seconds { get; private set; }
    public bool Cleared { get; private set; }
    public bool HighRisk { get; private set; }
    public Equipment Kit { get; private set; }

    public bool Owned(int i) => (Kit & Shop[i].Item) != 0;
    public static int Price(int i) => Shop[i].Price;
    public static string Gear(int i) => Shop[i].Name;
    public static string Benefit(int i) => Shop[i].Effect;
    public int Reward(bool high) => Contracts[Stage - 1].Pay * (high ? 2 : 1);
    public int Payout => HighRisk && MatchLosses > 0 ? Reward(false) / 2 : Reward(HighRisk);

    public void SetDifficulty(bool easy, int best)
    {
        if (Stage != 1 || Page != RunPage.Board) return;
        Loadout.Easy = easy;
        Best = best;
    }

    public void Buy(int i)
    {
        if (Page != RunPage.Board || (uint)i >= Shop.Length || Owned(i) || Credits < Price(i)) return;
        Credits -= Price(i);
        Kit |= Shop[i].Item;
    }

    public void Accept(bool high)
    {
        if (Page != RunPage.Board) return;
        HighRisk = high;
        MatchWins = MatchLosses = 0;
        Page = RunPage.Ride;
    }

    public void Arrive()
    {
        if (Page == RunPage.Ride) Page = RunPage.Fight;
        else if (Page == RunPage.Victory) Page = RunPage.Result;
    }

    // Consume the settled round before the duel clears its history on advance.
    public void Record(DuelRules rules)
    {
        if (Page != RunPage.Fight || !rules.Finished) return;
        Seconds += rules.RoundTime + Loadout.countdown;
        Rounds++;
        foreach (var e in rules.History)
        {
            if (!e.Local || e.Hit == null) continue;
            Shots++;
            if (e.HpChange < 0) Hits++;
            if (e.Hit == Part.Head) Headshots++;
        }
        if (!rules.MatchFinished) return;
        if (rules.PlayerWins > rules.BotWins)
        {
            Wins++;
            MatchWins++;
        }
        else
        {
            Losses++;
            MatchLosses++;
        }
        if (MatchLosses == 2) Page = RunPage.Result;
        if (MatchWins < 2) return;

        LastReward = Payout;
        Credits += LastReward;
        Earned += LastReward;
        if (Stage < Contracts.Length)
        {
            Stage++;
            Page = RunPage.Board;
        }
        else
        {
            Cleared = true;
            Best = Math.Max(Best, Credits);
            Page = RunPage.Victory;
        }
    }
}
