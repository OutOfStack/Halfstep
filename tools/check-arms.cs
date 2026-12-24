// Run in a muted SampleScene Play session with unity command script eval --file tools/check-arms.cs.
using Halfstep;
using System.Linq;
using UnityEngine;

if (!UnityEditor.EditorUtility.audioMasterMute) throw new System.InvalidOperationException("Mute the Game view first.");
var session = new DuelSession();
var duel = session.Duel;
var tuning = duel.tuning;
var saved = (tuning.Gun, tuning.RotateWeapons);
try
{
    var player = duel.Player;
    var view = player.Eye.GetComponentInChildren<Camera>().transform;
    var wrist = view.Find("Left wrist");
    var anchors = new[] { view, player.Eye, duel.Bot.Eye }.Concat(new[] { player, duel.Bot }
        .SelectMany(f => f.GetComponentsInChildren<HitZone>()).Select(h => h.transform)).ToArray();
    foreach (var gun in System.Enum.GetValues<Weapon>().Append(Weapon.Pistol))
    {
        (tuning.Gun, tuning.RotateWeapons) = (gun, false);
        session.StartRound();
        var glove = view.GetComponentsInChildren<MeshFilter>().Single(m => m.name is "Right glove" or "Gauntlet");
        if (!glove.sharedMesh.name.StartsWith("RightGlove") || glove.GetComponent<Renderer>().sharedMaterials.Any(m => !m))
            throw new System.Exception($"Missing gun glove or material on {gun}.");
        void Pose(float time, float raise)
        {
            foreach (var f in new[] { player, duel.Bot })
            {
                f.Pose(0, 0, raise, 0, duel.leanDistance, duel.duckDistance, default, time);
                f.Guard(raise);
                f.Inject(0);
            }
        }
        foreach (float raise in new[] { 0f, 1f })
        {
            Pose(0, raise);
            var before = anchors.Select(t => t.localToWorldMatrix).ToArray();
            var right = glove.transform.localToWorldMatrix;
            var left = wrist.localToWorldMatrix;
            Pose(.9f, raise);
            if (anchors.Where((t, i) => t.localToWorldMatrix != before[i]).Any())
                throw new System.Exception($"Idle shifted the camera or hit zones on {gun}.");
            bool braced = raise == 1;
            if ((right == glove.transform.localToWorldMatrix) != braced || (left == wrist.localToWorldMatrix) != braced)
                throw new System.Exception($"Unexpected wrist motion on {gun} at raise {raise}.");
        }
    }
}
finally
{
    (tuning.Gun, tuning.RotateWeapons) = saved;
    session.Dispose();
}
return "PASS";
