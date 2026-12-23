// Run in SampleScene Play mode with unity command script eval --file tools/check-stim.cs.
using Halfstep;
using System.Linq;
using System.Reflection;
using UnityEngine;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || duel == null)
    throw new System.InvalidOperationException("Enter Play mode in SampleScene.");
var pose = typeof(Duel).GetMethod("Pose", BindingFlags.Instance | BindingFlags.NonPublic).CreateDelegate<System.Action>(duel);
var audio = duel.GetComponent<AudioSource>();
var wasMuted = audio.mute;
var saved = Random.state;
var tuning = duel.tuning;
var originalShields = tuning.shields;
try
{
    audio.mute = true;
    audio.Stop();
    var rules = duel.Rules;
    var fire = new Command { Fire = true };
    var stim = new Command { Stim = true };
    foreach (bool shields in new[] { true, false })
    {
        tuning.shields = shields;
        duel.Restart();
        rules.Tick(tuning.countdown + 1, default, default, null);
        rules.Tick(.02f, fire, fire, null);
        rules.Tick(tuning.raiseTime, default, default, null);
        rules.Tick(tuning.commitTime, default, default, (_, _) => Part.Torso);
        rules.Tick(tuning.recoveryTime, default, default, null);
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
    duel.Restart();
    audio.Stop();
    audio.mute = wasMuted;
    Random.state = saved;
}
return "PASS";
