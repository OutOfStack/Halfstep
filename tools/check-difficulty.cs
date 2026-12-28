// Run in a fresh muted SampleScene. Compare each rival even when a run ends at the first contract.
using Halfstep;
using UnityEngine;

if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Enter muted Play mode.");
var report = new System.Text.StringBuilder();
int[] standard = new int[3];
foreach (bool easy in new[] { false, true })
{
    using var session = new DuelSession(easy);
    var duel = session.Duel;
    var select = DuelSession.Method<System.Action<int>>(duel, "SelectOpponent");
    int original = duel.Sable ? 2 : 1;
    try
    {
        for (int stage = 1; stage <= 3; stage++)
        {
            select(stage);
            int wins = 0;
            for (int seed = 1701; seed <= 1750; seed++)
            {
                Random.InitState(seed);
                duel.ForgetPlayer();
                duel.Restart();
                var p = duel.Rules.Player;
                var b = duel.Rules.Bot;
                int ducked = -1;
                var aim = Vector3.forward;
                for (int i = 0; i < 2000 && !duel.Rules.Finished; i++)
                {
                    if (duel.Rules.Countdown > 0)
                    {
                        session.Step(default);
                        continue;
                    }
                    // Track every 160 ms, try firing every 220 ms and duck on alternate shots.
                    if (i % 8 == 0) aim = (duel.Bot.Eye.position - Vector3.up * .29f - duel.Player.Eye.position).normalized;
                    bool duck = b.Phase == Phase.Commit && b.CommitProgress(duel.tuning) > .67f &&
                        b.ShotsFired % 2 == 0 && ducked != b.ShotsFired;
                    if (duck) ducked = b.ShotsFired;
                    bool fake = stage == 3 && !p.FeintUsed && b.CanGuard && p.Phase == Phase.Ready;
                    session.Step(new Command
                    {
                        Aim = new(aim.x, aim.y, aim.z),
                        Fire = p.Phase == Phase.Ready && !fake && i % 11 == 0,
                        Feint = fake,
                        Dodge = duck ? 2 : 0,
                        UseSkill = duel.ShouldUseSkill(p, b)
                    });
                }
                if (!duel.Rules.Finished) throw new System.Exception($"Unfinished round at stage {stage}, seed {seed}.");
                if (p.HP > b.HP) wins++;
            }
            if (!easy) standard[stage - 1] = wins;
            else if (wins <= standard[stage - 1]) throw new System.Exception($"Easy did not improve wins against {BountyRun.Target(stage - 1)}.");
            report.AppendLine($"{BountyRun.Target(stage - 1)} {(easy ? "Easy" : "Standard")} {wins}/50");
        }
    }
    finally
    {
        select(original);
    }
}
return report.ToString();
