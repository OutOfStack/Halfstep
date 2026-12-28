using NUnit.Framework;

namespace Halfstep;

public class BountyChecks
{
    [Test]
    public void DifficultyAndRecordLockAtFirstContractIndependentlyOfStakes()
    {
        var choice = new Tuning { hp = 40, countdown = 0, roundsToWin = 1, shields = false };
        var run = new BountyRun(choice, 500);
        run.SetDifficulty(true, 100);
        Assert.That(choice.Easy, Is.False);
        Assert.That(run.Loadout.shields, Is.True);
        run.Accept(true);
        run.SetDifficulty(false, 500);
        Assert.That((run.Loadout.Easy, run.HighRisk, run.Best), Is.EqualTo((true, true, 100)));
        run.Arrive();
        Match(run, true);
        Match(run, true);
        run.SetDifficulty(false, 500);
        Assert.That((run.Stage, run.Loadout.Easy, run.Best), Is.EqualTo((2, true, 100)));
        var replay = new BountyRun(run.Loadout, run.Best);
        Assert.That(replay.Loadout.Easy, Is.True);
        replay.SetDifficulty(false, 500);
        Assert.That((replay.Loadout.Easy, replay.Best), Is.EqualTo((false, 500)));
    }

    static BountyRun Start(bool high = true)
    {
        var run = new BountyRun(new Tuning { hp = 40, countdown = 0, roundsToWin = 1 }, 75);
        run.Accept(high);
        run.Arrive();
        return run;
    }

    static void Match(BountyRun run, bool win, bool draw = false)
    {
        var rules = new DuelRules(run.Loadout);
        var fire = new Command { Fire = true };
        for (int i = 0; i < 10 && !rules.Finished; i++)
            rules.Tick(.2f, win || draw ? fire : default, !win || draw ? fire : default, (_, _) => Part.Head);
        Assert.That(rules.Finished, Is.True);
        run.Record(rules);
    }

    [TestCase(true, false, 200)]
    [TestCase(true, true, 50)]
    [TestCase(false, false, 100)]
    [TestCase(false, true, 100)]
    public void ContractPayDependsOnRiskAndMatchLosses(bool high, bool dropMatch, int payout)
    {
        var run = Start(high);
        Match(run, true, draw: true);
        Assert.That((run.Rounds, run.Wins, run.Losses), Is.EqualTo((1, 0, 0)));
        Match(run, true);
        if (dropMatch) Match(run, false);
        Assert.That((run.Page, run.Credits), Is.EqualTo((RunPage.Fight, 0)));
        Match(run, true);
        Assert.That((run.Page, run.Stage, run.LastReward, run.Credits), Is.EqualTo((RunPage.Board, 2, payout, payout)));
        Assert.That((run.Shots, run.Hits, run.Headshots), Is.EqualTo((3, 3, 3)));
    }

    [Test]
    public void GearSpendsBankOnceAndSurvivesOnlyTheRun()
    {
        var run = Start();
        Match(run, true);
        Match(run, true);
        run.Buy(0);
        run.Buy(0);
        run.Buy(2);
        Assert.That((run.Kit, run.Credits), Is.EqualTo((Equipment.FlashCoil, 100)));
        run.Accept(false);
        run.Buy(1);
        Assert.That(run.Credits, Is.EqualTo(100));
        run.Arrive();
        Match(run, true);
        Match(run, true);
        run.Buy(2);
        Assert.That(run.Kit, Is.EqualTo(Equipment.FlashCoil | Equipment.ReserveCell));
        run.Accept(true);
        run.Arrive();
        Match(run, true);
        Match(run, true);
        Assert.That(run.Page, Is.EqualTo(RunPage.Victory));
        run.Arrive();
        Assert.That((run.Cleared, run.Best, run.Earned, run.Credits), Is.EqualTo((true, 550, 850, 550)));
        var replay = new BountyRun(run.Loadout, run.Best);
        Assert.That((replay.Stage, replay.Kit, replay.Credits, replay.Best), Is.EqualTo((1, Equipment.None, 0, 550)));
    }

    [Test]
    public void DefeatKeepsThePreviousBestAndCannotPayAgain()
    {
        var run = Start();
        Match(run, true);
        Match(run, true);
        run.Accept(true);
        run.Arrive();
        Match(run, false);
        Match(run, false);
        run.Accept(false);
        Match(run, true);
        Assert.That((run.Page, run.Cleared, run.Best, run.Wins, run.Credits), Is.EqualTo((RunPage.Result, false, 75, 2, 200)));
    }

    [Test]
    public void OnlyTheEquippedFighterGetsShorterShieldRecoveryAndTwoFeints()
    {
        var rules = new DuelRules(new Tuning { countdown = 0, guardCooldown = 2 });
        rules.Player.Kit = Equipment.FlashCoil | Equipment.DoubleBluff;
        rules.Reset();
        var guard = new Command { Guard = true };
        rules.Tick(.2f, guard, guard, null);
        rules.Tick(.2f, default, default, null);
        Assert.That((rules.Player.GuardCooldown, rules.Bot.GuardCooldown), Is.EqualTo((1f, 2f)));
        var fake = new Command { Feint = true };
        for (int i = 1; i <= 2; i++)
        {
            rules.Tick(.1f, fake, fake, null);
            rules.Tick(.2f, default, default, null);
            Assert.That((rules.Player.FeintsLeft, rules.Bot.FeintsLeft), Is.EqualTo((2 - i, 0)));
            rules.Tick(.5f, default, default, null);
        }
    }

    [Test]
    public void ReserveCellRestoresTheSkillBetweenRounds()
    {
        var rules = new DuelRules(new Tuning { countdown = 0, QuickHands = true });
        rules.Player.Kit = Equipment.ReserveCell;
        var fire = new Command { Fire = true };
        for (int i = 0; i < 3; i++) rules.Tick(.3f, fire, fire, (_, _) => Part.Miss);
        var skill = new Command { UseSkill = true };
        rules.Tick(.02f, skill, skill, null);
        Assert.That(rules.Player.SkillUsed && rules.Bot.SkillUsed, Is.True);
        for (int i = 0; i < 40 && !rules.Finished; i++) rules.Tick(.3f, fire, default, (_, _) => Part.Head);
        Assert.That(rules.NextRound(), Is.True);
        Assert.That((rules.Player.SkillUsed, rules.Bot.SkillUsed), Is.EqualTo((false, true)));
    }
}
