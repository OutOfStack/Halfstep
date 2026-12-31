using UnityEngine;
using UnityEngine.Rendering;

namespace Halfstep;

public sealed class DuelEffects : MonoBehaviour
{
    // Effects must never advance the bot's seeded Unity random sequence.
    readonly System.Random random = new(743);
    readonly Light[] flashes = new Light[3];
    ParticleSystem vapor, sparks, ripples, chips;
    Material material, hot, arc;
    Texture2D falloff, ring;
    float remaining;

    void Awake()
    {
        const int size = 64;
        falloff = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
        ring = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2(x + .5f, y + .5f) * (2f / size) - Vector2.one;
                float a = Mathf.Clamp01(1 - p.sqrMagnitude);
                float edge = Mathf.Clamp01(1 - 8 * Mathf.Abs(p.sqrMagnitude - .69f));
                ring.SetPixel(x, y, new Color(1, 1, 1, edge * edge));
                falloff.SetPixel(x, y, new Color(1, 1, 1, a * a * a));
            }
        }
        ring.Apply(true, true);
        falloff.Apply(true, true);
        var shader = Shader.Find("Sprites/Default");
        Debug.Assert(shader && shader.isSupported, "The duel needs the built-in sprite shader.");
        material = new Material(shader) { mainTexture = falloff };
        hot = new Material(material) { color = new Color(5, 4, 3, 1) };
        arc = new Material(material) { mainTexture = ring, color = new Color(.3f, 1.48f, 3.8f, 1) };
        vapor = Pool("Powder smoke", false);
        sparks = Pool("Metal sparks", true);
        ripples = Pool("Shield ripple", false);
        ripples.GetComponent<ParticleSystemRenderer>().sharedMaterial = arc;
        for (int i = 0; i < flashes.Length; i++)
        {
            var flash = new GameObject(i switch { 0 => "Player muzzle light", 1 => "Rival muzzle light", _ => "Impact light" }).AddComponent<Light>();
            flash.transform.SetParent(transform, false);
            flash.type = LightType.Point;
            flash.shadows = LightShadows.None;
            flash.range = i == 0 ? .85f : 1.55f;
            flash.color = new(1, .56f, .22f);
            flash.enabled = false;
            flashes[i] = flash;
        }
    }

    ParticleSystem Pool(string label, bool streaks)
    {
        var pool = new GameObject(label).AddComponent<ParticleSystem>();
        pool.transform.SetParent(transform, false);
        pool.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        pool.randomSeed = 715;
        var main = pool.main;
        main.playOnAwake = false;
        main.maxParticles = 64;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = streaks ? .62f : 0;
        var emission = pool.emission;
        emission.enabled = false;
        var shape = pool.shape;
        shape.enabled = false;
        var fade = pool.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys([new(Color.white, 0), new(Color.white, 1)], [new(1, 0), new(.82f, .22f), new(0, 1)]);
        fade.color = gradient;
        var draw = pool.GetComponent<ParticleSystemRenderer>();
        draw.sharedMaterial = streaks ? hot : material;
        draw.shadowCastingMode = ShadowCastingMode.Off;
        draw.receiveShadows = false;
        if (streaks)
        {
            draw.renderMode = ParticleSystemRenderMode.Stretch;
            draw.lengthScale = 2.1f;
            draw.velocityScale = .025f;
        }
        else
        {
            var expand = pool.sizeOverLifetime;
            expand.enabled = true;
            expand.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .66f, 1, 1.75f));
        }
        return pool;
    }

    static float Power(Weapon gun) => gun switch { Weapon.Shotgun => 1.5f, Weapon.Revolver => 1.24f, _ => 1 };

    internal void Fire(bool local, Weapon gun, Vector3 muzzle, Vector3 forward)
    {
        float power = Power(gun);
        float size = (local ? .086f : .31f) * power;
        var origin = muzzle + forward * .025f;
        var side = Vector3.Cross(Vector3.up, forward).normalized;
        var flash = flashes[local ? 0 : 1];
        flash.transform.position = origin + Vector3.up * .055f;
        flash.intensity = (local ? .44f : 1.85f) * power;
        flash.enabled = true;
        bool scatter = gun == Weapon.Shotgun;
        for (int i = 0; i < (scatter ? 11 : 6); i++)
        {
            var drift = forward * Range(.14f, .55f) * power + Vector3.up * Range(.18f, .42f);
            drift += side * Range(-.18f, .18f) * (scatter ? 2.3f : 1);
            Emit(vapor, origin, drift, size * Range(.55f, 1.2f), Range(.22f, .46f), new(198, 186, 168, 50));
        }
        if (gun == Weapon.Revolver)
        {
            // Escaping gas vents sideways through the gap ahead of the cylinder.
            var gap = muzzle - forward * (local ? .12f : .17f);
            for (int i = -1; i <= 1; i += 2)
            {
                var outflow = side * i;
                Emit(sparks, gap + outflow * .022f, outflow * 1.25f, .024f, .057f, new(255, 137, 32, 235));
                Emit(vapor, gap, outflow * .41f + Vector3.up * .19f, size * .72f, .38f, new(206, 192, 169, 84));
            }
        }
        Emit(vapor, origin, forward, size * 2, .084f, new(255, 104, 15, 187));
        Emit(vapor, origin, forward, size, .064f, new(255, 227, 144, 255));
        Emit(vapor, origin, forward, size * .63f, .05f, new(255, 255, 231, 255));
        for (int i = 0; i < (scatter ? 11 : 7); i++)
        {
            float angle = i * 2.4f;
            var radial = side * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
            var jet = forward * .95f + radial * Range(.28f, scatter ? 1.35f : .75f);
            Emit(sparks, origin, jet * (size * 13), size * .16f, .062f, new(255, 125, 22, 222));
        }
    }

    internal void Impact(Camera view, bool local, Weapon gun, Vector3 forward, Vector3 end, Part hit)
    {
        if (hit == Part.Miss) return;
        bool shield = hit == Part.Shield;
        float scale = local ? 1 : .095f;
        if (!local)
        {
            // Incoming hits land behind the near plane. Keep their fragments near the screen edge.
            float x = view.transform.InverseTransformPoint(end).x;
            float edge = hit switch { Part.GunArm => .94f, Part.GuardArm => .06f, _ => .5f + Mathf.Sign(x) * .29f };
            end = view.ViewportToWorldPoint(shield
                ? new(Mathf.Clamp(.36f + x, .1f, .64f), .18f, .37f)
                : new(edge, hit == Part.Head ? .98f : .025f, .36f));
        }

        var point = end - view.transform.forward * (.045f * scale);
        var tint = shield ? new Color32(32, 180, 255, 255) : new Color32(255, 137, 33, 255);
        if (local)
        {
            // Catch the reflected flash on the rival's visor and sleeve, clear of the hit surface.
            var bounce = flashes[2];
            bounce.transform.position = point - view.transform.forward * .18f;
            bounce.range = shield ? .95f : .57f;
            bounce.color = tint;
            bounce.intensity = (shield ? 1.65f : .93f) * Power(gun);
            bounce.enabled = true;
        }
        Emit(vapor, point, Vector3.zero, .23f * scale, .105f, tint);
        if (shield)
        {
            Emit(ripples, point, Vector3.zero, .4f * scale, .21f, new(124, 224, 255, 255));
            Emit(ripples, point, Vector3.zero, .24f * scale, .17f, new(180, 244, 255, 205));
        }
        else
        {
            Emit(vapor, point, Vector3.up * (.35f * scale), .18f * scale, .31f, new(151, 129, 111, 95));
        }

        int count = shield ? 19 : hit == Part.Head ? 15 : 10;
        // The shield returns a shallow fan across its face. Metal kicks fragments back toward the shooter.
        var normal = local ? Vector3.back : Vector3.forward;
        var ricochet = Vector3.Reflect(forward, normal);
        float lateral = hit switch { Part.GunArm => -1, Part.GuardArm => 1, _ => Mathf.Sign(forward.x) };
        var bias = Vector3.right * lateral + Vector3.up * (hit == Part.Leg ? -.36f : .52f);
        for (int i = 0; i < count; i++)
        {
            float angle = Range(0, 2 * Mathf.PI);
            var radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
            var ray = radial + bias * (i % 3 == 0 ? .85f : .25f) + ricochet * (shield ? .13f : Range(.23f, .86f));
            var velocity = ray * (scale * Range(1.1f, 3.8f));
            Emit(sparks, point, velocity, scale * Range(.025f, .049f), Range(.08f, .24f) * (local ? 1 : .6f),
                i % 3 == 0 ? new Color32(255, 247, 215, 255) : tint);
        }
    }

    internal void Shatter(Vector3 point, Mesh chip, Material enamel)
    {
        if (!chips)
        {
            chips = Pool("Enamel shards", false);
            var main = chips.main;
            main.gravityModifier = 1;
            main.startRotation3D = true;
            main.startRotationY = new ParticleSystem.MinMaxCurve(-1f, 1f);
            main.startRotationZ = new ParticleSystem.MinMaxCurve(-Mathf.PI, Mathf.PI);
            var expand = chips.sizeOverLifetime;
            expand.enabled = false;
            var spin = chips.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = new ParticleSystem.MinMaxCurve(-14, 14);
            spin.y = new ParticleSystem.MinMaxCurve(-9, 9);
            spin.z = new ParticleSystem.MinMaxCurve(-8, 8);
            var draw = chips.GetComponent<ParticleSystemRenderer>();
            draw.renderMode = ParticleSystemRenderMode.Mesh;
            draw.mesh = chip;
            draw.sharedMaterial = enamel;
        }
        for (int i = 0; i < 21; i++)
        {
            var ray = new Vector3(Mathf.Cos(i * 2.4f), Mathf.Sin(i * 2.4f), -.57f);
            Emit(chips, point, ray * Range(.42f, 1.65f), Range(.022f, .103f), Range(.33f, .62f), Color.white);
            Emit(sparks, point, ray * Range(1, 3), .034f, .19f, new(255, 164, 54, 255));
            if (i < 6) Emit(vapor, point, ray * .45f, .36f, .55f, new(212, 177, 127, 125));
        }
    }

    float Range(float min, float max) => Mathf.Lerp(min, max, random.NextSingle());

    void Emit(ParticleSystem pool, Vector3 point, Vector3 velocity, float size, float life, Color32 tint)
    {
        remaining = Mathf.Max(remaining, life);
        pool.Emit(new ParticleSystem.EmitParams
        {
            position = point,
            velocity = velocity,
            startSize = size,
            startLifetime = life,
            startColor = tint
        }, 1);
    }

    // Use the duel clock so opening the menu also freezes the smoke.
    internal void Advance(float dt)
    {
        if (remaining <= 0 || dt <= 0) return;
        vapor.Simulate(dt, false, false, false);
        sparks.Simulate(dt, false, false, false);
        ripples.Simulate(dt, false, false, false);
        if (chips) chips.Simulate(dt, false, false, false);
        for (int i = 0; i < flashes.Length; i++)
        {
            var light = flashes[i];
            if (!light.enabled) continue;
            light.intensity = Mathf.Max(0, light.intensity - (i == 0 ? 8 : 34) * dt);
            light.enabled = light.intensity > 0;
        }
        remaining -= dt;
    }

    internal void Clear()
    {
        remaining = 0;
        vapor.Clear();
        sparks.Clear();
        ripples.Clear();
        if (chips) chips.Clear();
        foreach (var flash in flashes) flash.enabled = false;
    }

    void OnDestroy()
    {
        Destroy(material);
        Destroy(hot);
        Destroy(arc);
        Destroy(ring);
        Destroy(falloff);
    }
}
