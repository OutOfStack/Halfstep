using UnityEngine;

namespace Halfstep;

public sealed partial class Duel
{
    static string BestBank(bool easy) => easy ? "Halfstep.Bounty.Best.Easy" : "Halfstep.Bounty.Best";
    [Header("Bounty Run")]
    [SerializeField] DuelFighter wardenPrefab;
    [SerializeField] Texture2D[] posters;
    [SerializeField, Min(.1f)] float rideTime = 4, escapeTime = 6;
    DuelFighter warden;
    BountyBoard board;
    [SerializeField] BountyLift lift;
    Tuning standalone;
    bool previousSable, confirming;
    string boardAction;
    float travel;

    public BountyRun Run { get; private set; }
    internal bool InTransit => Run?.Page is RunPage.Ride or RunPage.Victory;
    internal string RivalName => Online ? opponent : bot.Warden ? "THE WARDEN" : Sable ? "SABLE" : "RUST JACK";

    void InitBounties()
    {
        board = gameObject.AddComponent<BountyBoard>();
        board.Init(loadout, posters);
        board.Choose = action => boardAction = action;
    }

    bool UpdateBounties()
    {
        var action = boardAction;
        boardAction = null;
        if (Run == null)
        {
            if (action != "board" || !Choosing) return false;
            loadout.gameObject.SetActive(false);
            Run = new BountyRun(loadout.Choice, PlayerPrefs.GetInt(BestBank(loadout.Choice.Easy)));
            board.Show(Run);
            return true;
        }

        bool back = cancel.WasPressedThisFrame() || action == "back";
        if (confirming)
        {
            if (action == "leave") ExitRun();
            else if (action == "cancel" || back)
            {
                confirming = false;
                if (Run.Page == RunPage.Board) board.Show(Run);
                else
                {
                    board.Hide();
                    hud.SetVisible(true);
                }
            }
            return true;
        }
        if (InTransit)
        {
            bool skip = attack.WasPressedThisFrame() || back;
            travel = skip ? 1 : Mathf.Clamp01(travel + Time.deltaTime / (Run.Cleared ? escapeTime : rideTime));
            Travel();
            return true;
        }
        if (Run.Page == RunPage.Fight)
        {
            if (!choose.WasPressedThisFrame()) return false;
            ConfirmExitRun();
            return true;
        }
        if (back)
        {
            if (Run.Page == RunPage.Result || Run.Stage == 1) ExitRun();
            else
            {
                confirming = true;
                board.ConfirmExit();
            }
            return true;
        }
        if (Run.Page == RunPage.Result)
        {
            if (action == "replay")
            {
                Run = new BountyRun(Run.Loadout, Run.Best);
                board.Show(Run);
            }
            return true;
        }
        if (action is "Easy" or "Standard")
        {
            bool easy = action == "Easy";
            if (easy == Run.Loadout.Easy) return true;
            Run.SetDifficulty(easy, PlayerPrefs.GetInt(BestBank(easy)));
            board.Show(Run);
        }
        else if (action is "fixedPay" or "high")
        {
            if (standalone == null)
            {
                standalone = tuning;
                previousSable = Sable;
            }
            tuning = Run.Loadout;
            if (Run.Stage == 1) RememberDifficulty(tuning.Easy);
            Rules = new DuelRules(tuning);
            Rules.Player.Kit = Run.Kit;
            SelectOpponent(Run.Stage);
            ForgetPlayer();
            Run.Accept(action == "high");
            BeginTrip();
        }
        else if (action != null || toggleWeapon.WasPressedThisFrame() || toggleSkill.WasPressedThisFrame())
        {
            if (action == "weapon" || toggleWeapon.WasPressedThisFrame()) Run.Loadout.CycleWeapon();
            if (action == "skill" || toggleSkill.WasPressedThisFrame()) Run.Loadout.QuickHands = !Run.QuickHands;
            if (action is "buy0" or "buy1" or "buy2") Run.Buy(action[3] - '0');
            board.Show(Run);
        }
        return true;
    }

    void BeginTrip()
    {
        Restart();
        Focus(false);
        hud.SetVisible(false);
        player.ShowHands(false);
        bot.gameObject.SetActive(false);
        travel = 0;
        Travel();
    }

    void Travel()
    {
        int destination = Run.Cleared ? 4 : Run.Stage;
        lift.Ride(destination, travel);
        board.Ride(Run, travel);
        float pan = Mathf.SmoothStep(1, 0, travel);
        view.transform.localRotation = Quaternion.Euler(Run.Cleared ? -8 * (1 - pan) : 8 * pan, -17 * pan, 0);
        if (travel < 1) return;
        Run.Arrive();
        if (Run.Cleared)
        {
            board.Result(Run);
            return;
        }
        board.Hide();
        bot.gameObject.SetActive(true);
        player.ShowHands(true);
        hud.SetVisible(true);
        introduction = true;
        Focus(true);
    }

    void AdvanceBounty()
    {
        Run.Record(Rules);
        if (Run.Page == RunPage.Fight)
        {
            if (Rules.MatchFinished) Restart();
            else NextRound();
            return;
        }
        hud.SetVisible(false);
        if (Run.Cleared)
        {
            PlayerPrefs.SetInt(BestBank(Run.Loadout.Easy), Run.Best);
            PlayerPrefs.Save();
            BeginTrip();
        }
        else if (Run.Page == RunPage.Result) board.Result(Run);
        else board.Show(Run);
    }

    void ConfirmExitRun()
    {
        Focus(false);
        hud.SetVisible(false);
        confirming = true;
        board.ConfirmExit();
    }

    void ExitRun()
    {
        Run = null;
        confirming = false;
        board.Hide();
        if (standalone == null)
        {
            // The first poster is a preview. Returning from it preserves a suspended duel.
            loadout.gameObject.SetActive(true);
            return;
        }
        ReturnFromLift();
    }

    void ReturnFromLift()
    {
        lift.ResetLift();
        player.ShowHands(true);
        bot.gameObject.SetActive(true);
        standalone.Easy = tuning.Easy;
        tuning = standalone;
        standalone = null;
        SelectRival(previousSable);
        ForgetPlayer();
        Rules = new DuelRules(tuning);
        Restart();
        OpenLoadout();
    }
}
