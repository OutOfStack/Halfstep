// Run in a muted SampleScene Play session with unity command script eval --file tools/check-reactions.cs.
using Halfstep;
using System.Linq;
using System.Reflection;
using UnityEngine;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || duel == null || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Enter muted Play mode in SampleScene.");
if (duel.Run != null)
    throw new System.InvalidOperationException("Leave Bounty Run before testing reactions. This check restarts matches.");
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var react = typeof(DuelFighter).GetMethod("React", flags).CreateDelegate<System.Action<DuelFighter, Part, Vector3, bool>>();
var advance = typeof(DuelFighter).GetMethod("AdvanceReaction", flags).CreateDelegate<System.Func<DuelFighter, float, bool>>();
var saved = Random.state;
var select = DuelSession.Method<System.Action<int>>(duel, "SelectOpponent");
var original = (duel.Sable, duel.tuning.Gun, duel.tuning.RotateWeapons);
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
    duel.tuning.RotateWeapons = false;
    for (int rival = 1; rival <= 3; rival++)
    {
        select(rival);
        var bot = duel.Bot;
        var face = DuelSession.Method<System.Action<float, bool>>(bot, "FaceOff");
        var muzzle = bot.GetComponentsInChildren<Transform>().Single(t => t.name == "Muzzle");
        var boots = bot.GetComponentsInChildren<Renderer>().Where(r => r.name == "Boot shell").ToArray();
        foreach (var gun in System.Enum.GetValues<Weapon>())
        {
            duel.tuning.Gun = gun;
            duel.Restart();
            if (bot.Eye.localPosition.y < .5f || bot.Eye.position.y - bot.transform.position.y < 1.5f ||
                duel.Player.Eye.GetComponentInChildren<Camera>().transform.Find("Pistol/First person").localPosition != Vector3.zero)
                throw new System.Exception("Fatal reaction persisted into a new match.");
            for (int frame = 36; frame >= 0; frame--)
            {
                face(frame / 30f, false);
                if (Mathf.Abs(boots.Min(boot => boot.bounds.min.y) - bot.transform.position.y) > .001f)
                    throw new System.Exception($"Unplanted countdown step for rival {rival}.");
            }
            if (Quaternion.Angle(bot.Eye.localRotation, Quaternion.identity) > .01f)
                throw new System.Exception("Countdown changed live aim.");
            foreach (int side in new[] { -1, 1 })
            {
                react(bot, Part.Torso, bot.Eye.position + side * bot.transform.right, true);
                for (int frame = 0; frame < 40; frame++)
                {
                    advance(bot, 1f / 60);
                    bot.Pose(0, 0, 0, 0, duel.leanDistance, duel.duckDistance);
                    if (muzzle.position.y < bot.transform.position.y)
                        throw new System.Exception($"Rival {rival} dropped the {gun} through the deck.");
                }
            }
        }
    }
}
finally
{
    select(original.Sable ? 2 : 1);
    duel.tuning.Gun = original.Gun;
    duel.tuning.RotateWeapons = original.RotateWeapons;
    duel.Restart();
    Random.state = saved;
}
return "PASS";
