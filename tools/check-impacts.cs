// Run with unity command script eval --file tools/check-impacts.cs in a muted SampleScene Play session.
using Halfstep;
using System.Linq;
using UnityEngine;

if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Needs muted Play mode.");
var session = new DuelSession();
try
{
    var duel = session.Duel;
    var view = duel.Player.Eye.GetComponentInChildren<Camera>();
    var fx = duel.GetComponent<DuelEffects>();
    var fire = DuelSession.Method<System.Action<Camera, bool, Weapon, Vector3, Vector3, Part>>(fx, "Fire");
    var advance = DuelSession.Method<System.Action<float>>(fx, "Advance");
    var clear = DuelSession.Method<System.Action>(fx, "Clear");
    var rings = fx.transform.Find("Shield ripple").GetComponent<ParticleSystem>();
    var bounce = fx.transform.Find("Impact light").GetComponent<Light>();
    var lights = fx.GetComponentsInChildren<Light>().Where(l => l.name.EndsWith("muzzle light")).ToArray();
    var pools = fx.GetComponentsInChildren<ParticleSystem>().Where(p => p.name is "Shield ripple" or "Metal sparks" or "Powder smoke").ToArray();
    if (lights.Length != 2 || pools.Length != 3) throw new System.Exception("Missing pooled muzzle light or impact effect.");
    var from = view.transform.position + view.transform.forward * .6f;
    var to = duel.Bot.Eye.position;
    foreach (var gun in System.Enum.GetValues<Weapon>())
    {
        clear();
        var before = Random.state;
        fire(view, true, gun, from, to, Part.Torso);
        if (!bounce.enabled || bounce.color.r <= bounce.color.b) throw new System.Exception("Missing armor flash.");
        if (rings.particleCount != 0) throw new System.Exception("Body impacts triggered a shield ripple.");
        fire(view, false, gun, to, from, Part.Shield);
        advance(.02f);
        if (lights.Any(l => !l.enabled || l.intensity <= 0) || rings.particleCount != 2)
            throw new System.Exception($"Overlapping flashes or shield ripple missing on {gun}.");
        var brightness = lights[0].intensity;
        advance(0);
        if (brightness != lights[0].intensity) throw new System.Exception("Paused flash faded.");
        advance(.08f);
        if (lights.Any(l => l.enabled) || bounce.enabled) throw new System.Exception("Flash stayed on too long.");
        advance(.5f);
        if (pools.Any(p => p.particleCount > 0) || !Random.state.Equals(before))
            throw new System.Exception("Particles persisted or affected gameplay randomness.");
        fire(view, true, gun, from, to, Part.Shield);
        if (!bounce.enabled || bounce.color.b <= bounce.color.r) throw new System.Exception("Missing shield flash.");
        clear();
        if (lights.Any(l => l.enabled) || bounce.enabled || pools.Any(p => p.particleCount > 0))
            throw new System.Exception("Reset left visible effects.");
    }
}
finally
{
    session.Dispose();
}
return "PASS";
