// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-guard.cs.
// P21: trace both ways through the actual fighters. Guard covers the lower torso but leaves head and legs open.
using Halfstep;
using System.Linq;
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
    var wrist = duel.Player.Eye.GetComponentInChildren<Camera>().transform.Find("Left wrist");
    var arm = wrist.Find("Left glove").GetComponent<SkinnedMeshRenderer>();
    var botHand = duel.Bot.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r => r.name == "Vambrace shell");
    foreach (var hand in new[] { arm, botHand })
        if (hand == null || hand.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly ||
            hand.sharedMesh.GetBlendShapeIndex("Relaxed") != 0 || hand.sharedMesh.GetBlendShapeIndex("HalfCurl") != 1)
            throw new System.Exception("Missing shield hand or grip shapes.");
    float distance = duel.Bot.Eye.position.z - duel.Player.Eye.position.z;
    var hold = new Command { Guard = true };
    foreach (float amount in new[] { 0f, .5f, 1f, .5f, 0f })
    {
        bool guarding = amount == 1;
        var command = amount > duel.Rules.Player.Guard ? hold : default;
        duel.Rules.Tick(duel.tuning.guardTime * .5f, command, command, null);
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
            var fighter = local ? duel.Bot : duel.Player;
            var plate = fighter.GetComponentsInChildren<SkinnedMeshRenderer>().SingleOrDefault(r => r.name == "Guard");
            if (plate == null || plate.sharedMesh.blendShapeCount != 2)
                throw new System.Exception("Missing forearm panels.");
            var hand = local ? botHand : arm;
            float relaxed = hand.GetBlendShapeWeight(0), curl = hand.GetBlendShapeWeight(1);
            if ((amount == 0 && (relaxed != 100 || curl != 0)) ||
                (amount == .5f && (curl <= 0 || relaxed + curl > 100)) ||
                (guarding && (relaxed != 0 || curl != 0)))
                throw new System.Exception($"{hand.name} at guard {amount} has weights {relaxed}, {curl}.");
            if (fighter == duel.Player)
            {
                if (plate.transform.parent != wrist || !arm.gameObject.activeInHierarchy)
                    throw new System.Exception("Shield is detached from the wrist.");
                if (amount == 0 && plate.transform.localScale.x > .3f)
                    throw new System.Exception("Folded shield is too large for the wrist.");
                if (guarding && plate.transform.localScale != Vector3.one)
                    throw new System.Exception("Raised shield did not reach full size.");
            }
            for (int i = 0; i < 2; i++)
            {
                float folded = plate.GetBlendShapeWeight(i);
                if ((folded == 100) != (amount == 0) || (folded == 0) != guarding)
                    throw new System.Exception($"Panel {i} at guard {amount} has folded weight {folded}.");
            }
        }
    }
    duel.Bot.Guard(1);
    foreach (var fighter in new[] { duel.Bot, duel.Player })
    {
        fighter.Guard(0, false);
        if (fighter.GetComponentsInChildren<SkinnedMeshRenderer>().Any(r => r.name == "Guard"))
            throw new System.Exception("Disabled shield remains visible.");
    }
    if (!botHand.gameObject.activeInHierarchy || botHand.GetBlendShapeWeight(0) != 100 || botHand.GetBlendShapeWeight(1) != 0)
        throw new System.Exception("Bot hand should stay visible and relaxed with shields disabled.");
    if (arm.gameObject.activeInHierarchy)
        throw new System.Exception("Shield arm remains visible with shields disabled.");
}
finally
{
    duel.Restart();
    audio.Stop();
    audio.mute = wasMuted;
    UnityEngine.Random.state = saved;
}
return "PASS";
