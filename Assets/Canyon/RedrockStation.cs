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

    // One cloth strip per hoist, with its top edge fixed to the cleats.
    const int Rows = 24;
    readonly Vector3[] cloth = new Vector3[(Rows + 1) * 2];
    static readonly int Weather = Shader.PropertyToID("_Weather");
    MaterialPropertyBlock air;
    bool shaftsEnabled;
    float clock, windSpeed, gustSpacing, front, daylight = 1;

    void Start() => CaptureDeck(1);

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
            float y = -1.26f * t + t * t * (.08f + .048f * Mathf.Cos(a) + .1f * gust);
            cloth[i * 2] = new(x - .36f, y, z);
            cloth[i * 2 + 1] = new(x + .36f, y - .035f * t, z + .08f * t * Mathf.Cos(a));
        }
        flag.sharedMesh.vertices = cloth;
        flag.sharedMesh.RecalculateBounds();
        flag.sharedMesh.RecalculateNormals();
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
        float t = defeated ? Mathf.SmoothStep(0, 1, (duel.ResultAge - .48f) / 1.65f)
            : Mathf.SmoothStep(0, 1, elapsed / (duel.tuning.countdown - Reveal));
        var target = duel.Bot.Eye.position + new Vector3(0, defeated ? -.19f : duel.Sable ? -.012f : -.076f, -.06f);
        float side = duel.Sable ? -1 : 1;
        var offset = defeated
            ? new Vector3(side * (.38f - .31f * t), -.38f + .14f * t, -2.05f + .45f * t)
            : new Vector3(side * (.37f - .35f * t), -.21f + .2f * t, -1.66f + .62f * t - (duel.Sable ? .24f : 0));
        if (!defeated && duel.Bot.IsJack)
        {
            // Follow Jack's draw hand up to the opening iris.
            target.y -= .38f * (1 - t);
            offset.z -= 1.06f * (1 - t);
        }
        float pan = Mathf.Atan(.28f * portrait.aspect * Mathf.Tan(portrait.fieldOfView * Mathf.Deg2Rad * .5f));
        portrait.transform.SetPositionAndRotation(target + offset,
            Quaternion.LookRotation(-offset) * Quaternion.Euler(0, -pan * Mathf.Rad2Deg, 0));
        title.alpha = Mathf.Min(Mathf.Clamp01(elapsed * 6), Mathf.Clamp01((duel.Rules.Countdown - Reveal) * 6));
    }
}
