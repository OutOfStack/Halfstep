using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Halfstep;

internal sealed class BountyLift : MonoBehaviour
{
    // Only the scenery beyond the rear rail moves. The fighters, deck and aiming camera never ride a transform.
    Transform scenery, cage, skyline, cliffs;
    MeshRenderer horizon;
    Material day, sky, amber, furnace;
    Vector3 skyHome, cliffHome;
    Color ambient, horizonLight, ground;
    Lamp sun, key, rim, bounce;
    Duel duel;
    ParticleSystem embers, steam;
    float heat, clock;

    readonly record struct Lamp(Light Source, Color Tint, float Power)
    {
        public void Set(float t, Color color, float power)
        {
            if (!Source) return;
            Source.color = Color.Lerp(Tint, color, t);
            Source.intensity = Mathf.Lerp(Power, power, t);
        }
    }

    void Prepare()
    {
        duel = GetComponent<Duel>();
        var lift = GameObject.Find("Freight lift").transform;
        var canyon = lift.Find("Canyon");
        horizon = canyon.Find("Horizon").GetComponent<MeshRenderer>();
        cliffs = canyon.Find("Badlands");
        skyHome = horizon.transform.localPosition;
        cliffHome = cliffs.localPosition;
        day = horizon.sharedMaterial;
        sky = new Material(day);
        amber = new Material(day) { mainTexture = null, color = new Color(3.1f, 1.38f, .43f) };
        furnace = new Material(day) { mainTexture = null, color = new Color(3.64f, 1.08f, .22f) };
        ambient = RenderSettings.ambientSkyColor;
        horizonLight = RenderSettings.ambientEquatorColor;
        ground = RenderSettings.ambientGroundColor;
        static Lamp Capture(Light light) => new(light, light.color, light.intensity);
        sun = Capture(RenderSettings.sun);
        key = Capture(GameObject.Find("Warm key").GetComponent<Light>());
        rim = Capture(GameObject.Find("Cool rim").GetComponent<Light>());
        bounce = Capture(GameObject.Find("Deck bounce").GetComponent<Light>());
        scenery = new GameObject("Bounty route").transform;
        scenery.SetParent(canyon, false);
        cage = new GameObject("Shaft").transform;
        cage.SetParent(scenery, false);
        skyline = new GameObject("Districts").transform;
        skyline.SetParent(scenery, false);
        Build(lift);
        var haze = FindAnyObjectByType<RedrockStation>().transform.Find("Canyon dust/Mesa haze");
        embers = Instantiate(haze.GetComponent<ParticleSystem>(), scenery);
        embers.name = "Furnace updraft";
        embers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        embers.transform.SetPositionAndRotation(new(0, -2, 12), Quaternion.Euler(-90, 0, 0));
        embers.randomSeed = 671;
        var shape = embers.shape;
        shape.scale = new(13, 3, 1);
        var main = embers.main;
        main.prewarm = true;
        main.maxParticles = 180;
        main.startSize3D = false;
        main.startSize = new ParticleSystem.MinMaxCurve(.014f, .073f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.84f, 1.95f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 5.2f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1, .19f, .05f), new Color(1, .72f, .15f));
        var emission = embers.emission;
        emission.rateOverTime = 31;

        steam = Instantiate(haze.GetComponent<ParticleSystem>(), scenery);
        steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        steam.name = "Slag smoke";
        steam.randomSeed = 881;
        steam.transform.SetPositionAndRotation(new(-8, -.4f, 15), Quaternion.Euler(0, 90, 0));
        var plume = steam.main;
        plume.startColor = new Color(1, .34f, .1f, .18f);
        plume.maxParticles = 18;
    }

    internal void Ride(int destination, float progress)
    {
        if (!scenery) Prepare();
        scenery.gameObject.SetActive(true);
        horizon.sharedMaterial = sky;
        bool escape = destination == 4;
        float t = Mathf.SmoothStep(0, 1, progress);
        float depth = escape ? Mathf.Lerp(2, -1, t) : destination - 2 + t;
        // The last ride climbs through the same districts in reverse and breaks free above the mesa.
        cage.gameObject.SetActive(progress < 1);
        cage.localPosition = Vector3.up * ((escape ? .5f - t : t - .5f) * 46);
        skyline.localPosition = Vector3.up * (depth * 26);
        cliffs.localPosition = cliffHome + Vector3.up * (depth * 1.42f);
        horizon.transform.localPosition = skyHome + Vector3.up * (depth * 3.8f);
        Grade(depth);
        if (heat > .2f && embers.isStopped)
        {
            embers.Play();
            steam.Play();
        }
        if (heat <= .2f && !embers.isStopped) Quench();
    }

    void Grade(float depth)
    {
        float dusk = Mathf.SmoothStep(0, 1, depth);
        heat = Mathf.SmoothStep(0, 1, depth - 1);
        float summit = Mathf.SmoothStep(0, 1, -depth);
        Color Blend(Color noon, Color duskColor, Color night) => Color.Lerp(Color.Lerp(noon, duskColor, dusk), night, heat);
        sky.color = Blend(Color.Lerp(day.color, new Color(1.7f, 1.35f, 1.14f), summit), new(.63f, .43f, .71f), new(.18f, .23f, .38f));
        RenderSettings.ambientSkyColor = Blend(ambient, new(.44f, .5f, .81f), new(.28f, .39f, .62f));
        RenderSettings.ambientEquatorColor = Blend(horizonLight, new(.55f, .31f, .46f), new(.41f, .27f, .27f));
        RenderSettings.ambientGroundColor = Blend(ground, new(.49f, .27f, .22f), new(.66f, .26f, .12f));
        if (summit > 0) sun.Set(summit, new Color(1, .77f, .44f), 5.7f);
        else sun.Set(dusk, Color.Lerp(new(1, .53f, .39f), new(.46f, .64f, 1), heat), Mathf.Lerp(2.9f, 1.72f, heat));
        key.Set(dusk, Color.Lerp(new(1, .74f, .59f), new(.78f, .86f, 1), heat), 3.5f);
        rim.Set(dusk, Color.Lerp(new(.46f, .79f, 1), new(1, .37f, .13f), heat), 3.75f);
        bounce.Set(dusk, new(1, .36f, .08f), Mathf.Lerp(1.5f, 4.5f, heat));
    }

    void LateUpdate()
    {
        if (heat <= .2f) return;
        if (duel.Paused && !duel.Rules.Finished && !duel.InTransit)
        {
            if (embers.isPlaying)
            {
                embers.Pause();
                steam.Pause();
            }
            return;
        }
        if (embers.isPaused)
        {
            embers.Play();
            steam.Play();
        }
        clock += Time.deltaTime;
        float flare = .96f + .07f * Mathf.Sin(clock * 8) + .05f * Mathf.Sin(clock * 16.7f);
        furnace.color = new(3.64f * flare, 1.08f * flare, .22f);
    }

    internal void ResetLift()
    {
        if (!scenery || !scenery.gameObject.activeSelf) return;
        Grade(0);
        horizon.sharedMaterial = day;
        horizon.transform.localPosition = skyHome;
        cliffs.localPosition = cliffHome;
        Quench();
        scenery.gameObject.SetActive(false);
    }

    void Quench()
    {
        embers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void OnDestroy()
    {
        if (scenery)
        {
            if (horizon && cliffs) ResetLift();
            foreach (var filter in scenery.GetComponentsInChildren<MeshFilter>(true)) Destroy(filter.sharedMesh);
            Destroy(scenery.gameObject);
        }
        Destroy(sky);
        Destroy(amber);
        Destroy(furnace);
    }

    void Build(Transform lift)
    {
        // Batch non-interactive scenery once. The existing deck and lamp supply the cube and cylinder meshes.
        // Search the lift only. The bounty board's UI panels are also named Plate.
        var meshes = lift.GetComponentsInChildren<MeshFilter>();
        var box = System.Array.Find(meshes, m => m.name == "Plate").sharedMesh;
        var drum = System.Array.Find(meshes, m => m.name == "Signal").sharedMesh;
        var steel = System.Array.Find(lift.Find("Canyon/Headframe").GetComponent<Renderer>().sharedMaterials, m => m.name == "Channel");
        var beams = new List<CombineInstance>();
        var windows = new List<CombineInstance>();
        void Add(float x, float y, float z, float w, float h, float d, float roll = 0, bool glow = false, bool round = false)
        {
            var batch = glow ? windows : beams;
            batch.Add(new()
            {
                mesh = round ? drum : box,
                transform = Matrix4x4.TRS(new(x, y, z), Quaternion.Euler(0, 0, roll), new(w, round ? h * .5f : h, d))
            });
        }
        void Batch(Transform pivot, string label, Material bulbs)
        {
            void Bake(List<CombineInstance> parts, Material surface)
            {
                var obj = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
                obj.transform.SetParent(pivot, false);
                var mesh = new Mesh { name = label };
                mesh.CombineMeshes(parts.ToArray());
                mesh.UploadMeshData(true);
                obj.GetComponent<MeshFilter>().sharedMesh = mesh;
                var render = obj.GetComponent<MeshRenderer>();
                render.sharedMaterial = surface;
                render.shadowCastingMode = ShadowCastingMode.Off;
                parts.Clear();
            }
            Bake(beams, steel);
            Bake(windows, bulbs);
        }

        for (int i = -2; i <= 2; i++)
        {
            float y = i * 5.2f;
            Add(0, y, 11.6f, 18, .24f, .52f);
            Add(0, y + .43f, 11.6f, 18, .08f, .14f);
            for (int j = -5; j <= 5; j++)
            {
                Add(j * 1.53f, y + .21f, 11.54f, 1.61f, .065f, .16f, (j & 1) == 0 ? 15 : -15);
                Add(j * 1.53f, y, 11.32f, .34f, .044f, .06f, glow: true);
            }
            foreach (int side in new[] { -1, 1 })
            {
                Add(side * 4.9f, y, 11.46f, .33f, 5.2f, .55f);
                Add(side * 4.08f, y + 2.6f, 11.37f, .14f, 5.46f, .27f, side * 18);
                Add(side * 3.28f, y, 11.42f, .19f, 5.2f, .32f);
                Add(side * 3.28f, y, 11.24f, .09f, 1.42f, .07f, glow: true);
            }
        }
        Batch(cage, "Passing trusses", amber);

        // A suspension line between the mine's two watchtowers.
        const float mine = -26;
        for (int i = -12; i <= 12; i++)
        {
            float y = mine + 3.58f + .012f * i * i;
            Add(i * .6f, y, 24, .69f, .034f, .044f, i * 2.29f);
            if (i % 3 == 0)
            {
                Add(i * .6f, y - .12f, 24, .027f, .24f, .027f);
                Add(i * .6f, y - .24f, 24, .12f, .13f, .12f, glow: true);
            }
        }
        foreach (int s in new[] { -1, 1 })
        {
            float x = 7.13f * s;
            for (int j = -2; j <= 2; j++)
            {
                Add(x - .89f, mine + j * 2, 24, .123f, 2, .15f);
                Add(x + .89f, mine + j * 2, 24, .123f, 2, .15f);
                Add(x, mine + j * 2, 24, 2.7f, .097f, .15f, (j & 1) == 0 ? 48 : -48);
            }
            Add(x, mine + 4.96f, 24, 2.7f, .23f, 2.3f);
            Add(x, mine + 5.6f, 24, 1.92f, 1.25f, 1.58f);
            Add(x, mine + 6.26f, 24, 2.3f, .16f, 2);
            Add(x + s * .72f, mine + 7, 24, .07f, 1.64f, .073f);
            for (int i = -2; i <= 2; i++) Add(x + i * .35f, mine + 5.67f, 23.2f, .28f, .47f, .06f, glow: true);
            for (int j = 0; j < 5; j++)
            {
                float west = s * (4.02f + j * .84f);
                float y = mine + ((j * 3 + s + 3) % 5) * .47f - 1.62f;
                Add(west, y - 3, 21, .83f, 6, 1.2f);
                Add(west, y, 21, .98f, .112f, 1.4f);
                for (int k = 0; k < 3; k++) Add(west, y - .42f - k * .65f, 20.385f, .42f, .19f, .044f, glow: true);
            }
        }
        Batch(skyline, "Mine lights", amber);

        const float pit = -52;
        Add(0, pit - 2.01f, 20, 32, .62f, 2.7f);
        Add(0, pit - 1.78f, 18.6f, 32, .12f, .2f, glow: true);
        for (int i = -24; i <= 24; i++) Add(i * .5f, pit - 1.83f, 18.46f, .12f, .48f, .18f);
        foreach (int s in new[] { -1, 1 })
        {
            for (int j = 0; j < 3; j++)
            {
                float x = s * (4.18f + 2.21f * j);
                float z = 18.6f + j * 2.7f;
                float y = pit + 3.02f + (j == 1 ? 3.04f : 0) + s * .49f;
                float d = j == 1 ? 2.2f : 1.42f;
                Add(x, y - 6, z, d, 12, d, round: true);
                Add(x, y + 1.43f, z, d * .48f, 3.68f, d * .48f, round: true);
                for (int i = 0; i < 4; i++)
                {
                    float ring = y - i * 1.52f;
                    Add(x, ring, z, d * 1.14f, .28f, d * 1.14f, round: true);
                    Add(x, ring - .27f, z, d * 1.015f, .18f, d * 1.015f, glow: true, round: true);
                }
                for (int k = -2; k <= 2; k++) Add(x + k * d * .17f, y - 1.77f, z - d * .51f, .076f, 4.05f, .16f);
                Add(x, y + 2.88f, z, d * .59f, .34f, d * .59f, glow: true, round: true);
                Add(x, y + 3.21f, z, d * .64f, .31f, d * .64f, round: true);
            }
            Add(s * 5.87f, pit + 7.65f, 17.4f, .41f, 24.9f, .47f);
            Add(s * 3.96f, pit + 5.93f, 17.4f, .27f, 5.16f, .47f, -s * 47);
        }
        Add(0, pit + 7.62f, 17.4f, 15, .55f, .91f);
        Add(0, pit + 7.31f, 17.4f, 11.64f, .089f, .72f, glow: true);
        Batch(skyline, "Furnace bank", furnace);
    }
}
