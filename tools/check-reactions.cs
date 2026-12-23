// Run in a muted SampleScene Play session with unity command script eval --file tools/check-reactions.cs.
using Halfstep;
using System.Linq;
using System.Reflection;
using UnityEngine;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || duel == null || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Enter muted Play mode in SampleScene.");
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var react = typeof(DuelFighter).GetMethod("React", flags).CreateDelegate<System.Action<DuelFighter, Part, Vector3, bool>>();
var advance = typeof(DuelFighter).GetMethod("AdvanceReaction", flags).CreateDelegate<System.Func<DuelFighter, float, bool>>();
var saved = Random.state;
try
{
    duel.Restart();
    foreach (var fighter in new[] { duel.Player, duel.Bot })
    {
        var rig = fighter.GetComponentsInChildren<Transform>(true).Where(t =>
            t == fighter.Eye || t.name is "Muzzle" or "Pistol" || t.GetComponent<Collider>() || t.GetComponent<Camera>()).ToArray();
        var visuals = fighter.GetComponentsInChildren<Renderer>(true).Where(r =>
            r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly).ToArray();
        foreach (var part in System.Enum.GetValues<Part>())
        {
            void Pose()
            {
                fighter.Pose(.2f, .4f, 1, 0, duel.leanDistance, duel.duckDistance);
                fighter.Guard(part == Part.Shield ? 1 : 0);
                fighter.Inject(0);
            }
            Pose();
            var before = rig.Select(t => t.localToWorldMatrix).ToArray();
            var rest = visuals.Select(r => r.transform.localToWorldMatrix).ToArray();
            react(fighter, part, fighter.Eye.position, false);
            advance(fighter, .05f);
            Pose();
            if (!before.SequenceEqual(rig.Select(t => t.localToWorldMatrix)))
                throw new System.Exception($"{fighter.name} {part} moved a hit zone, camera or weapon anchor.");
            // Matrix equality tolerates rounding when Unity normalizes the shield rotation.
            bool AtRest() => visuals.Select((r, i) => r.transform.localToWorldMatrix == rest[i]).All(equal => equal);
            bool moved = !AtRest();
            if (moved != (part != Part.Miss))
                throw new System.Exception($"Unexpected visual response to {part}.");
            advance(fighter, 1);
            Pose();
            if (!AtRest())
                throw new System.Exception($"{part} did not settle.");
        }
        react(fighter, Part.Torso, fighter.Eye.position, true);
        advance(fighter, 1);
        fighter.Pose(0, 0, 0, 0, duel.leanDistance, duel.duckDistance);
        if (fighter == duel.Bot ? fighter.Eye.position.y - fighter.transform.position.y > 1 :
            fighter.Eye.GetComponentInChildren<Camera>().transform.Find("Pistol/First person").localPosition.y > -.3f)
            throw new System.Exception("Fatal reaction did not finish.");
    }
    duel.Restart();
    if (duel.Bot.Eye.localPosition.y < .5f || duel.Bot.Eye.position.y - duel.Bot.transform.position.y < 1.5f ||
        duel.Player.Eye.GetComponentInChildren<Camera>().transform.Find("Pistol/First person").localPosition != Vector3.zero)
        throw new System.Exception("Fatal reaction persisted into a new match.");
}
finally
{
    duel.Restart();
    Random.state = saved;
}
return "PASS";
