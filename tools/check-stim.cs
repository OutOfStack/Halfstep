// Run in SampleScene Play mode with unity command script eval --file tools/check-stim.cs.
using Halfstep;
using System.Linq;
using UnityEngine;

var session = new DuelSession();
var duel = session.Duel;
var pose = DuelSession.Method<System.Action>(duel, "Pose");
var tuning = duel.tuning;
var originalShields = tuning.shields;
try
{
    var rules = duel.Rules;
    var fire = new Command { Fire = true };
    var stim = new Command { UseSkill = true };
    foreach (bool shields in new[] { true, false })
    {
        tuning.shields = shields;
        duel.Restart();
        rules.Tick(tuning.countdown + 1, default, default, null);
        rules.Tick(.02f, fire, fire, null);
        rules.Tick(tuning.raiseTime, default, default, null);
        rules.Tick(tuning.ActiveCommitTime, default, default, (_, _) => Part.Torso);
        rules.Tick(tuning.ActiveRecoveryTime, default, default, null);
        for (int step = 1; step <= 8; step++)
        {
            rules.Tick(tuning.stimTime / 8, stim, stim, null);
            pose();
            foreach (var fighter in new[] { duel.Player, duel.Bot })
            {
                bool local = fighter == duel.Player;
                var injector = fighter.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Injector");
                if (step == 8)
                {
                    if (local ? injector.gameObject.activeInHierarchy : injector.parent.name != "Hips shell")
                        throw new System.Exception("Spent injector was not stowed.");
                    continue;
                }
                if (!injector.gameObject.activeInHierarchy || injector.parent.name != (local ? "Left glove" : "Vambrace shell"))
                    throw new System.Exception("Injector left the hand during use.");
                if (step != 4) continue;
                var tip = injector.TransformPoint(Vector3.down * .143f);
                var target = local
                    ? fighter.Eye.GetComponentInChildren<Camera>().transform.Find("Pistol/First person").TransformPoint(new(-.004f, -.016f, -.11f))
                    : fighter.transform.Find("Hips/Jacket/Jacket shell").TransformPoint(new(.025f, .505f, .15f));
                if (Vector3.Distance(tip, target) > (local ? .002f : .03f) ||
                    !Mathf.Approximately(injector.Find("Dose").localScale.y, .5f))
                    throw new System.Exception("Expected half a dose at the injection site.");
            }
        }
    }
}
finally
{
    tuning.shields = originalShields;
    session.Dispose();
}
return "PASS";
