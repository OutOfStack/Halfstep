// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-guard.cs.
// P21: trace both ways through the actual fighters. Guard covers the lower torso but leaves head and legs open.
using Halfstep;
using System.Reflection;
using Aim = System.Numerics.Vector3;

var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || duel == null || !duel.tuning.shields)
    throw new System.InvalidOperationException("Enter Play mode in SampleScene with shields enabled.");
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var trace = typeof(Duel).GetMethod("Trace", flags).CreateDelegate<System.Func<bool, Aim, Part>>(duel);
var saved = UnityEngine.Random.state;
var audio = duel.GetComponent<AudioSource>();
var wasMuted = audio.mute;
try
{
    audio.mute = true;
    audio.Stop();
    duel.ForgetPlayer();
    duel.Restart();
    duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
    float distance = duel.Bot.Eye.position.z - duel.Player.Eye.position.z;
    foreach (bool guarding in new[] { false, true })
    {
        var command = new Command { Guard = guarding };
        duel.Rules.Tick(duel.tuning.guardTime, command, command, null);
        foreach (bool local in new[] { true, false })
        {
            void Check(float x, float drop, Part expected)
            {
                var actual = trace(local, Aim.Normalize(new Aim(x, -drop, local ? distance : -distance)));
                if (actual != expected)
                    throw new System.Exception($"Local={local}, guard={guarding}, drop={drop}: expected {expected}, got {actual}");
            }
            Check(0, 0, Part.Head);
            Check(0, .55f, guarding ? Part.Shield : Part.Torso);
            for (int cm = 79; cm <= 85; cm++)
                Check(0, cm / 100f, guarding ? Part.Shield : Part.Torso);
            Check(.105f, 1.22f, Part.Leg);
        }
    }
}
finally
{
    duel.Restart();
    audio.Stop();
    audio.mute = wasMuted;
    UnityEngine.Random.state = saved;
}
return "PASS";
