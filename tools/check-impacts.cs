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
    var dial = GameObject.Find("Dial").GetComponent<Renderer>();
    var trace = DuelSession.Method<System.Func<bool, System.Numerics.Vector3, Part>>(duel, "Trace");
    var fx = duel.GetComponent<DuelEffects>();
    var fire = DuelSession.Method<System.Action<bool, Weapon, Vector3, Vector3>>(fx, "Fire");
    var impact = DuelSession.Method<System.Action<Camera, bool, Weapon, Vector3, Vector3, Part>>(fx, "Impact");
    var advance = DuelSession.Method<System.Action<float>>(fx, "Advance");
    var clear = DuelSession.Method<System.Action>(fx, "Clear");
    var rings = fx.transform.Find("Shield ripple").GetComponent<ParticleSystem>();
    var bounce = fx.transform.Find("Impact light").GetComponent<Light>();
    var lights = fx.GetComponentsInChildren<Light>().Where(l => l.name.EndsWith("muzzle light")).ToArray();
    var pools = fx.GetComponentsInChildren<ParticleSystem>().Where(p => p.name is "Shield ripple" or "Metal sparks" or "Powder smoke").ToArray();
    if (lights.Length != 2 || pools.Length != 3) throw new System.Exception("Missing pooled muzzle light or impact effect.");
    var from = view.transform.position + view.transform.forward * .6f;
    var to = duel.Bot.Eye.position;
    var forward = (to - from).normalized;
    foreach (var gun in System.Enum.GetValues<Weapon>())
    {
        clear();
        var before = Random.state;
        fire(true, gun, from, forward);
        if (lights.Count(l => l.enabled) != 1 || bounce.enabled || rings.particleCount != 0)
            throw new System.Exception("Predicted fire must flash at the muzzle only.");
        impact(view, true, gun, forward, to, Part.Torso);
        if (!bounce.enabled || bounce.color.r <= bounce.color.b) throw new System.Exception("Missing armor flash.");
        if (rings.particleCount != 0) throw new System.Exception("Body impacts triggered a shield ripple.");
        fire(false, gun, to, -forward);
        impact(view, false, gun, -forward, from, Part.Shield);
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
        impact(view, true, gun, forward, to, Part.Shield);
        if (lights.Any(l => l.enabled)) throw new System.Exception("Confirmation repeated the muzzle flash.");
        if (!bounce.enabled || bounce.color.b <= bounce.color.r) throw new System.Exception("Missing shield flash.");
        clear();
        if (lights.Any(l => l.enabled) || bounce.enabled || pools.Any(p => p.particleCount > 0))
            throw new System.Exception("Reset left visible effects.");
    }
    session.StartRound();
    var aim = (dial.bounds.center - duel.Player.Eye.position).normalized;
    var direction = new System.Numerics.Vector3(aim.x, aim.y, aim.z);
    var state = Random.state;
    if (trace(true, direction) != Part.Miss || dial.enabled || !Random.state.Equals(state))
        throw new System.Exception("Breaking the dial affected the shot or the bot random sequence.");
    var chips = fx.transform.Find("Enamel shards").GetComponent<ParticleSystem>();
    int pieces = chips.particleCount;
    trace(true, direction);
    if (pieces == 0 || chips.particleCount != pieces)
        throw new System.Exception("Expected a single burst of enamel.");
    advance(0);
    if (chips.particleCount != pieces) throw new System.Exception("Paused shards disappeared.");
    advance(1);
    if (dial.enabled || chips.particleCount != 0) throw new System.Exception("Debris or dial lifetime.");
    duel.Restart();
    if (!dial.enabled) throw new System.Exception("Rematch did not repair the gauge.");
}
finally
{
    session.Dispose();
}
return "PASS";
