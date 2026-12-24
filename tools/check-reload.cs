// Both fighters must show the same hit zones while reloading.
// Run in a muted SampleScene Play session with unity command script eval --file tools/check-reload.cs.
using Halfstep;
using System.Linq;
using System.Reflection;
using UnityEngine;

if (!UnityEditor.EditorUtility.audioMasterMute) throw new System.InvalidOperationException("Mute the Game view first.");
var session = new DuelSession();
var duel = session.Duel;
var t = duel.tuning;
var saved = (t.Gun, t.RotateWeapons);
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var cycle = typeof(DuelFighter).GetMethod("CycleWeapon", flags).CreateDelegate<System.Action<DuelFighter, float, float, float, float>>();
var faceOff = typeof(DuelFighter).GetMethod("FaceOff", flags).CreateDelegate<System.Action<DuelFighter, float>>();
try
{
    float worst = 0;
    foreach (var gun in new[] { Weapon.Revolver, Weapon.Shotgun })
    {
        (t.Gun, t.RotateWeapons) = (gun, false);
        session.StartRound();
        faceOff(duel.Bot, 0); // Finish the countdown stance that StartRound skips.
        // Corners of every hit zone, relative to the fighter's feet.
        Vector3[] Zones(DuelFighter fighter, float raise, float kick, float reload)
        {
            fighter.Pose(.2f, .4f, raise, kick, duel.leanDistance, duel.duckDistance);
            fighter.Guard(0, t.shields);
            fighter.Inject(0);
            cycle(fighter, 0, raise, kick, reload);
            return fighter.GetComponentsInChildren<HitZone>().Where(z => z.name != "Shield")
                .SelectMany(z => new[] { Vector3.zero, Vector3.right, Vector3.up, Vector3.forward }
                    .Select(p => fighter.transform.InverseTransformPoint(z.transform.TransformPoint(p)))).ToArray();
        }
        var rest = Zones(duel.Bot, 0, 0, 0);
        if (Zones(duel.Bot, 0, 0, .5f).Zip(rest, Vector3.Distance).Max() < .1f)
            throw new System.Exception($"{gun}: the rival's arms never moved.");
        for (int i = 0; i <= 100; i++)
        {
            float reload = i / 100f;
            float raise = Mathf.Max(0, 1 - 5 * reload);
            var bot = Zones(duel.Bot, raise, raise, reload);
            var player = Zones(duel.Player, raise, raise, reload);
            float gap = bot.Zip(player, Vector3.Distance).Max();
            if (gap > .001f) throw new System.Exception($"{gun} at {reload:P0}: hit zones differ by {gap:F3} m.");
            worst = Mathf.Max(worst, gap);
        }
    }
    return $"PASS, largest gap {worst * 1000:F3} mm";
}
finally
{
    (t.Gun, t.RotateWeapons) = saved;
    session.Dispose();
}
