// Run in a fresh muted SampleScene loadout. Checks both styles against an idle player.
using Halfstep;
using System.Linq;
using UnityEngine;

if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Enter muted Play mode.");
var session = new DuelSession();
var duel = session.Duel;
var select = DuelSession.Method<System.Action<bool>>(duel, "SelectRival");
var t = duel.tuning;
var saved = (duel.Sable, t.Gun, t.RotateWeapons);
try
{
    if (t.footwork != Footwork.Strafe) throw new System.Exception("Use free movement.");
    t.RotateWeapons = false;
    var jack = duel.Bot;
    foreach (bool sable in new[] { false, true, false })
    {
        select(sable);
        if (duel.Sable != sable || duel.Bot.GetComponentsInChildren<HitZone>().Length != 14 ||
            Object.FindObjectsByType<DuelFighter>().Length != 2)
            throw new System.Exception("Expected one rival with 13 body zones and a shield.");
        var coat = duel.Bot.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r => r.name == "Coat");
        var bones = sable ? new[] { "Jacket shell", "Hips shell", "Scarf" } : new[] { "Jacket shell", "Hips shell", "Scarf", "Hem" };
        if (coat.sharedMesh.bindposeCount != bones.Length || !coat.bones.Select(b => b.name).SequenceEqual(bones))
            throw new System.Exception("Unexpected coat binding.");
        var rig = duel.Bot.GetComponentsInChildren<Transform>().Where(t => t == duel.Bot.Eye ||
            t.name is "Pistol" or "Muzzle" || t.GetComponent<Collider>()).ToArray();
        var rest = rig.Select(t => t.localToWorldMatrix).ToArray();
        var shift = DuelSession.Method<System.Action<float, float, float, float, float, float, float>>(duel.Bot, "ShiftWeight");
        shift(0, 0, 0, 0, .8f, 1, 0);
        float launch = coat.bones[2].localPosition.z;
        shift(0, 0, 0, 0, 0, .6f, 0);
        if (coat.bones[2].localPosition.z <= launch + .01f || !rest.SequenceEqual(rig.Select(b => b.localToWorldMatrix)))
            throw new System.Exception("Expected scarf follow-through without moving the combat rig.");
        if (!sable && !saved.Sable && duel.Bot != jack) throw new System.Exception("Jack was replaced.");
        duel.Bot.Pose(0, 0, 0, 0, duel.leanDistance, duel.duckDistance);
        var boots = duel.Bot.GetComponentsInChildren<Renderer>().Where(r => r.name == "Boot shell")
            .OrderBy(r => r.transform.parent.localPosition.x).ToArray();
        if (boots.Length != 2) throw new System.Exception("Expected two boots.");
        var root = duel.Bot.transform;
        var restFeet = boots.Select(r => r.transform.parent.localPosition.x).ToArray();
        var hem = sable ? null : coat.bones[3];
        for (int step = 0; step <= 32; step++)
        {
            float travel = step / 32f;
            duel.Bot.Pose(0, 0, 0, 0, duel.leanDistance, duel.duckDistance, FootPose.At(travel, 1));
            if (Mathf.Abs(boots.Min(r => r.bounds.min.y) - root.position.y) > .001f)
                throw new System.Exception($"Expected a planted boot at stride sample {step}.");
            int planted = travel < .5f ? 0 : 1;
            float x = root.InverseTransformPoint(boots[planted].transform.position).x;
            if (Mathf.Abs(x - restFeet[planted] + (travel - planted) * duel.leanDistance) > .001f)
                throw new System.Exception($"Support boot slid at stride sample {step}.");
            if (hem && step == 16 && hem.localPosition.y < .01f)
                throw new System.Exception("Jack's hem did not lift over the belt.");
        }
        foreach (var gun in System.Enum.GetValues<Weapon>())
        {
            t.Gun = gun;
            for (int seed = 1701; seed <= 1750; seed++)
            {
                Random.InitState(seed);
                session.StartRound();
                var b = duel.Rules.Bot;
                float locked = 0;
                for (int i = 0; i < 120 && !b.Fired; i++)
                {
                    session.Step(default);
                    if (b.Entered(Phase.Commit)) locked = b.Step;
                }
                if (!b.Fired || b.Hit == Part.Miss || locked != b.Step || sable != (locked != 0))
                    throw new System.Exception($"Unexpected opening. Sable={sable}, {gun}, seed {seed}, {locked} to {b.Step}, {b.Hit}.");
            }
        }
    }
}
finally
{
    select(saved.Sable);
    t.Gun = saved.Gun;
    t.RotateWeapons = saved.RotateWeapons;
    session.Dispose();
}
return "PASS";
