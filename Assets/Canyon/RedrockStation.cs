using UnityEngine;

namespace Halfstep;

public sealed class RedrockStation : MonoBehaviour
{
    internal const float Reveal = 1.15f;
    [SerializeField] Camera portrait;
    [SerializeField] CanvasGroup title;
    [SerializeField] TMPro.TMP_Text rivalName, location;
    [SerializeField] Transform[] rotors;
    [SerializeField] Transform[] drums;
    [SerializeField] ReflectionProbe deck;
    [SerializeField] Renderer volume;
    [SerializeField] MeshFilter[] pennants;
    [SerializeField] ParticleSystem dust;
    [SerializeField] MeshRenderer dial;
    [SerializeField] Mesh chip;

    // One cloth strip per hoist, with its top edge fixed to the cleats.
    const int Rows = 24;
    readonly Vector3[] cloth = new Vector3[(Rows + 1) * 2];
    static readonly int Weather = Shader.PropertyToID("_Weather");
    MaterialPropertyBlock air;
    bool shaftsEnabled;
    float clock, windSpeed, gustSpacing, front, daylight = 1;

    void Start() => CaptureDeck(1);

    internal void RepairDial() => dial.enabled = true;

    // The local lift instrument is behind the fighter. Only missed rays can reach it.
    internal void StrikeDial(Ray ray, DuelEffects effects, ref Vector3 end)
    {
        if (!dial.enabled) return;
        var face = dial.transform;
        if (!new Plane(face.forward, face.position).Raycast(ray, out float distance)) return;
        var point = ray.GetPoint(distance);
        if ((point - face.position).sqrMagnitude > .193f * .193f) return;
        end = point;
        dial.enabled = false;
        effects.Shatter(point, chip, dial.sharedMaterials[1]);
    }

    internal void SetShafts(bool visible)
    {
        shaftsEnabled = visible;
        UpdateWeather();
    }

    void UpdateWeather()
    {
        // Anchor the front to the lift clock so pausing or stalling the hoist stops the wind.
        float drift = clock * windSpeed;
        front = drift - 9.9f;
        air.SetVector(Weather, new(drift, daylight, shaftsEnabled ? 1 : 0, front));
        volume.SetPropertyBlock(air);
        volume.enabled = shaftsEnabled || daylight > 0;
    }

    internal void Wind(float depth)
    {
        daylight = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.2f, .48f, depth));
        UpdateWeather();
        var spin = Quaternion.Euler(720 * depth, 0, 0);
        foreach (var drum in drums) drum.localRotation = spin;
    }

    internal void CaptureDeck(int stop)
    {
        deck.backgroundColor = stop switch
        {
            2 => new(.24f, .2f, .34f),
            3 => new(.07f, .13f, .24f),
            _ => new(.52f, .58f, .73f)
        };
        deck.RenderProbe();
    }

    void Awake()
    {
        air = new MaterialPropertyBlock();
        windSpeed = volume.sharedMaterial.GetFloat("_Wind");
        gustSpacing = volume.sharedMaterial.GetFloat("_GustSpacing");
        var uv = new Vector2[cloth.Length];
        var triangles = new int[Rows * 6];
        for (int i = 0; i <= Rows; i++)
        {
            int v = 2 * i;
            uv[v] = new(0, 1 - (float)i / Rows);
            uv[v + 1] = new(1, uv[v].y);
            if (i == Rows) break;
            int k = i * 6;
            triangles[k] = v;
            triangles[k + 1] = triangles[k + 3] = v + 1;
            triangles[k + 2] = triangles[k + 5] = v + 2;
            triangles[k + 4] = v + 3;
        }
        foreach (var flag in pennants)
        {
            var mesh = new Mesh { name = "Station pennant", vertices = cloth, uv = uv, triangles = triangles };
            mesh.MarkDynamic();
            flag.sharedMesh = mesh;
        }
    }

    void OnDestroy()
    {
        foreach (var flag in pennants)
            if (flag) Destroy(flag.sharedMesh);
    }

    float Gust(float x)
    {
        float half = gustSpacing * .5f;
        float distance = Mathf.Repeat(front - x + half, gustSpacing) - half;
        return daylight * Mathf.SmoothStep(1, 0, Mathf.Abs(distance) / 5);
    }

    void Wave(MeshFilter flag)
    {
        float mount = flag.transform.position.x;
        float gust = Gust(mount);
        for (int i = 0; i <= Rows; i++)
        {
            float t = (float)i / Rows;
            float a = clock * 3.2f - 8 * t + mount;
            float x = t * t * (.11f + .07f * Mathf.Sin(a * .54f) + .32f * gust);
            float z = t * (.09f * Mathf.Sin(a) - .18f + gust * .065f * Mathf.Sin(2 * a));
            float curl = Mathf.Cos(a);
            float y = -1.26f * t + t * t * (.08f + .048f * curl + .1f * gust);
            cloth[i * 2] = new(x - .36f, y, z);
            cloth[i * 2 + 1] = new(x + .36f, y - .035f * t, z + .08f * t * curl);
        }
        var mesh = flag.sharedMesh;
        mesh.vertices = cloth;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
    }

    internal void Present(Duel duel)
    {
        bool defeated = duel.Rules.Finished && duel.Rules.Bot.HP > 0 && duel.ResultAge >= .48f;
        bool closeup = !duel.Choosing && !duel.InTransit && (defeated || duel.Introducing && !duel.Paused);
        if (portrait.gameObject.activeSelf != closeup)
        {
            if (closeup)
            {
                title.gameObject.SetActive(!defeated);
                rivalName.text = duel.RivalName;
                location.text = duel.Run?.Station ?? "REDROCK STATION";
            }
            portrait.gameObject.SetActive(closeup);
            duel.view.enabled = !closeup;
        }
        if (duel.Choosing || duel.SceneryPaused || duel.StillAir)
        {
            if (dust.isPlaying) dust.Pause();
            return;
        }
        if (!dust.isPlaying) dust.Play();
        clock += Time.deltaTime;
        UpdateWeather();
        foreach (var rotor in rotors)
        {
            float x = rotor.position.x;
            rotor.Rotate(0, 0, Time.deltaTime * (x < 0 ? 22 : 32) * (1 + .5f * Gust(x)));
        }
        foreach (var flag in pennants) Wave(flag);
        if (!closeup) return;

        // A separate lens keeps the gameplay camera, first-person rig and aim untouched.
        float elapsed = duel.tuning.countdown - duel.Rules.Countdown + Time.time - Time.fixedTime;
        float progress = Mathf.Clamp01(elapsed / (duel.tuning.countdown - Reveal));
        const float cut = .31f;
        var target = duel.Bot.Eye.position + Vector3.back * .06f;
        float side = duel.Sable ? -1 : 1;
        Vector3 offset;
        if (defeated)
        {
            // Look up from the deck, following the winner's salute.
            float t = Mathf.SmoothStep(0, 1, (duel.ResultAge - .48f) / 1.32f);
            target.y -= .32f - .19f * t;
            offset = new(side * (.74f - .68f * t), -.88f + .62f * t, -2.32f + .88f * t);
        }
        else if (progress < cut)
        {
            // A short insert on the draw hand, hat brim or foundry badge.
            float t = progress / cut;
            if (duel.Bot.IsJack) target += new Vector3(-.39f, -.85f + .1f * t, -.12f);
            else target.y -= duel.Sable ? .015f : .325f;
            offset = new((duel.Bot.IsJack ? -1 : 1) * (.55f - .23f * t), duel.Sable ? .18f : -.1f,
                duel.Sable ? -.91f : -.84f);
        }
        else
        {
            // Cut wide, then settle on the eyes before the draw lamps take over.
            float t = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(cut, .92f, progress));
            target.y -= (duel.Sable ? .012f : .076f) + .23f * t;
            offset = new(side * (.045f + .53f * t), -.018f - .36f * t,
                (duel.Sable ? -1.24f : -1.02f) - 1.12f * t);
        }
        float pan = Mathf.Atan(.28f * portrait.aspect * Mathf.Tan(portrait.fieldOfView * Mathf.Deg2Rad * .5f));
        portrait.transform.SetPositionAndRotation(target + offset,
            Quaternion.LookRotation(-offset) * Quaternion.Euler(0, -pan * Mathf.Rad2Deg, 0));
        title.alpha = Mathf.Min(Mathf.Clamp01(elapsed * 6), Mathf.Clamp01((duel.Rules.Countdown - Reveal) * 6));
    }
}
