using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Halfstep;

internal sealed class BountyLift : MonoBehaviour
{
    const float Mine = -26;
    [SerializeField] Mesh mineworks, foundry, lantern;
    [SerializeField] Material oxide, brass;
    [SerializeField] Shader smelting;
    [SerializeField] AudioClip wind, smelter, drum, brake;
    AudioSource master, air, mill, hoist;
    Light pour;
    readonly Light[] shaftLights = new Light[4];
    static readonly Color LampColor = new(1, .41f, .12f);
    static readonly Color GlowColor = new(1.65f, .79f, .32f);
    readonly List<Mesh> batches = new();
    // Only the scenery beyond the rear rail moves. The fighters, deck and aiming camera never ride a transform.
    Transform scenery, cage, skyline, cliffs, rims;
    MeshRenderer horizon;
    Material day, sky, amber, furnace;
    Vector3 skyHome, cliffHome;
    Color ambient, horizonLight, ground;
    Lamp sun, key, rim, bounce, hands;
    Duel duel;
    RedrockStation station;
    ParticleSystem embers, steam, smoke;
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
        amber = new Material(day) { mainTexture = null, color = GlowColor };
        furnace = new Material(smelting);
        ambient = RenderSettings.ambientSkyColor;
        horizonLight = RenderSettings.ambientEquatorColor;
        ground = RenderSettings.ambientGroundColor;
        static Lamp Capture(Light light) => new(light, light.color, light.intensity);
        sun = Capture(RenderSettings.sun);
        key = Capture(GameObject.Find("Warm key").GetComponent<Light>());
        rim = Capture(GameObject.Find("Cool rim").GetComponent<Light>());
        bounce = Capture(GameObject.Find("Deck bounce").GetComponent<Light>());
        hands = Capture(GameObject.Find("Pistol fill").GetComponent<Light>());
        scenery = new GameObject("Bounty route").transform;
        scenery.SetParent(canyon, false);
        cage = new GameObject("Shaft").transform;
        cage.SetParent(scenery, false);
        skyline = new GameObject("Districts").transform;
        skyline.SetParent(scenery, false);
        Build(lift);
        master = GetComponent<AudioSource>();
        air = Track(wind);
        mill = Track(smelter);
        hoist = Track(drum);
        hoist.loop = false;
        station = FindAnyObjectByType<RedrockStation>();
        rims = station.transform.Find("Rims");
        var haze = station.transform.Find("Canyon dust/Mesa haze");
        embers = Instantiate(haze.GetComponent<ParticleSystem>(), skyline);
        embers.name = "Furnace updraft";
        embers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        embers.transform.localPosition = new(-2.63f, -52.31f, 18.1f);
        embers.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        embers.randomSeed = 671;
        var shape = embers.shape;
        shape.scale = new(.52f, .47f, .2f);
        var main = embers.main;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.prewarm = true;
        main.maxParticles = 180;
        main.startSize3D = false;
        main.startSize = new ParticleSystem.MinMaxCurve(.012f, .046f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.84f, 1.95f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(.42f, 1.85f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1, .19f, .05f), new Color(1, .72f, .15f));
        var emission = embers.emission;
        emission.rateOverTime = 31;

        steam = Instantiate(haze.GetComponent<ParticleSystem>(), skyline);
        steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        steam.name = "Slag smoke";
        steam.randomSeed = 881;
        steam.transform.localPosition = new(-2.85f, -52.4f, 18.4f);
        steam.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var vent = steam.shape;
        vent.scale = new(.68f, .65f, .18f);
        var plume = steam.main;
        plume.simulationSpace = ParticleSystemSimulationSpace.Local;
        plume.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 3.2f);
        plume.startSpeed = new ParticleSystem.MinMaxCurve(.43f, .89f);
        plume.startSize3D = false;
        plume.startSize = new ParticleSystem.MinMaxCurve(.6f, 1.45f);
        plume.startColor = new Color(1, .34f, .1f, .18f);
        plume.maxParticles = 18;
        smoke = Instantiate(steam, skyline);
        smoke.name = "Winding house exhaust";
        smoke.transform.localPosition = new(4.28f, Mine + 5.73f, 22.54f);
        smoke.transform.localRotation = Quaternion.LookRotation(new(-.52f, 1, 0));
        smoke.randomSeed = 126;
        var exhaust = smoke.main;
        exhaust.startColor = new Color(.26f, .22f, .29f, .3f);
        exhaust.startSize = new ParticleSystem.MinMaxCurve(1.34f, 2.8f);
        exhaust.startLifetime = new ParticleSystem.MinMaxCurve(3, 5);
        exhaust.startSpeed = new ParticleSystem.MinMaxCurve(.67f, 1.12f);
        exhaust.maxParticles = 36;
        var rate = smoke.emission;
        rate.rateOverTime = 7;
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
        float shaftY = (escape ? .5f - t : t - .5f) * 46;
        cage.localPosition = Vector3.up * shaftY;
        skyline.localPosition = Vector3.up * (depth * 26);
        // Keep the ledges attached to the cliffs. Change districts behind the closed shaft.
        rims.gameObject.SetActive(depth < .5f);
        rims.localPosition = Vector3.up * (depth * 1.42f);
        cliffs.localPosition = cliffHome + rims.localPosition;
        horizon.transform.localPosition = skyHome + Vector3.up * (depth * 3.8f);
        // The shaft passes the camera in both directions. Skipping the ride must restore full light.
        float shade = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(15, 6, Mathf.Abs(shaftY - 1.65f)));
        Grade(depth, shade);
        station.Wind(depth);
        if (progress >= 1) station.CaptureDeck(destination);
        Mix(progress, depth, shade);
        bool nearMine = depth is > .55f and < 1.45f;
        if (nearMine && smoke.isStopped) smoke.Play();
        if (!nearMine && !smoke.isStopped)
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (heat > .2f && embers.isStopped)
        {
            embers.Play();
            steam.Play();
        }
        if (heat <= .2f && !embers.isStopped) Quench();
    }

    internal Material Iron => oxide;

    internal void DimShaft(float amount)
    {
        amber.color = GlowColor * (1 - .965f * amount);
        foreach (var light in shaftLights)
            light.color = Color.Lerp(LampColor, new(.09f, .26f, .38f), amount);
    }

    internal void Stall()
    {
        air.Stop();
        mill.Stop();
        hoist.Stop();
        hoist.clip = brake;
        hoist.volume = .48f;
        if (!master.mute) hoist.Play();
    }

    internal void Release()
    {
        if (master.mute) return;
        air.Play();
        mill.Play();
        hoist.clip = drum;
        hoist.Play();
    }

    AudioSource Track(AudioClip clip)
    {
        var track = scenery.gameObject.AddComponent<AudioSource>();
        track.playOnAwake = false;
        track.clip = clip;
        track.loop = true;
        return track;
    }

    void Mix(float progress, float depth, float shade)
    {
        if (master.mute) return;
        float below = Mathf.SmoothStep(0, 1, depth * .5f);
        air.volume = (.13f - .11f * below) * (1 - .95f * shade);
        mill.volume = .13f * below + .12f * shade;
        if (progress == 0)
        {
            if (!air.isPlaying) air.Play();
            if (!mill.isPlaying) mill.Play();
            hoist.clip = drum;
            hoist.Play();
        }
        // A skip also lands here. Cut the cable immediately and seat the brake once.
        if (progress >= 1 && hoist.clip == drum)
        {
            hoist.Stop();
            hoist.clip = brake;
            hoist.volume = .35f;
            hoist.Play();
        }
        else if (progress < 1)
            hoist.volume = (.38f + .23f * shade) * Mathf.SmoothStep(0, 1, (1 - progress) * 9);
    }

    void Grade(float depth, float shade = 0)
    {
        float dusk = Mathf.SmoothStep(0, 1, depth);
        heat = Mathf.SmoothStep(0, 1, depth - 1);
        float summit = Mathf.SmoothStep(0, 1, -depth);
        Color Blend(Color noon, Color duskColor, Color night) => Color.Lerp(Color.Lerp(noon, duskColor, dusk), night, heat);
        sky.color = Blend(Color.Lerp(day.color, new Color(1.7f, 1.35f, 1.14f), summit), new(.58f, .48f, .76f), new(.2f, .32f, .46f));
        RenderSettings.ambientSkyColor = Blend(ambient, new(.44f, .5f, .81f), new(.28f, .39f, .62f));
        RenderSettings.ambientEquatorColor = Blend(horizonLight, new(.55f, .31f, .46f), new(.41f, .27f, .27f));
        RenderSettings.ambientGroundColor = Blend(ground, new(.49f, .27f, .22f), new(.66f, .26f, .12f));
        if (summit > 0) sun.Set(summit, new Color(1, .77f, .44f), 5.7f);
        else sun.Set(dusk, Color.Lerp(new(1, .53f, .39f), new(.46f, .64f, 1), heat), Mathf.Lerp(2.9f, 1.72f, heat));
        key.Set(dusk, Color.Lerp(new(1, .79f, .63f), new(.78f, .86f, 1), heat), 4.7f);
        rim.Set(dusk, Color.Lerp(new(.46f, .79f, 1), new(1, .37f, .13f), heat), 3.75f);
        bounce.Set(dusk, new(1, .36f, .08f), Mathf.Lerp(1.5f, 4.5f, heat));
        hands.Set(dusk, Color.Lerp(new(1, .84f, .69f), new(.68f, .81f, 1), heat), 3.2f);
        if (shade <= 0) return;
        float fill = 1 - .8f * shade;
        if (sun.Source) sun.Source.intensity *= 1 - .96f * shade;
        key.Source.intensity *= fill;
        rim.Source.intensity *= fill;
        bounce.Source.intensity *= fill;
        RenderSettings.ambientSkyColor *= fill;
        RenderSettings.ambientEquatorColor *= fill;
        RenderSettings.ambientGroundColor *= fill;
    }

    void LateUpdate()
    {
        if (!scenery || !scenery.gameObject.activeSelf) return;
        bool paused = duel.SceneryPaused;
        bool mute = master.mute || paused;
        if (air.mute != mute) air.mute = mill.mute = hoist.mute = mute;
        if (paused && smoke.isPlaying) smoke.Pause();
        if (!paused && smoke.isPaused) smoke.Play();
        if (heat <= .2f) return;
        if (paused)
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
        furnace.SetFloat("_Flow", clock);
        pour.intensity = 52 * flare;
    }

    internal void ResetLift()
    {
        if (!scenery || !scenery.gameObject.activeSelf) return;
        Grade(0);
        DimShaft(0);
        horizon.sharedMaterial = day;
        horizon.transform.localPosition = skyHome;
        cliffs.localPosition = cliffHome;
        if (rims)
        {
            rims.localPosition = Vector3.zero;
            rims.gameObject.SetActive(true);
        }
        Quench();
        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        scenery.gameObject.SetActive(false);
        if (station)
        {
            station.Wind(0);
            station.CaptureDeck(1);
        }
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
            Destroy(scenery.gameObject);
        }
        foreach (var mesh in batches) Destroy(mesh);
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
        var cylinder = System.Array.Find(meshes, m => m.name == "Signal").sharedMesh;
        var steel = System.Array.Find(lift.Find("Canyon/Headframe").GetComponent<Renderer>().sharedMaterials, m => m.name == "Channel");
        var beams = new List<CombineInstance>();
        var windows = new List<CombineInstance>();
        void Add(float x, float y, float z, float w, float h, float d, float roll = 0, bool glow = false, bool round = false)
        {
            var batch = glow ? windows : beams;
            batch.Add(new()
            {
                mesh = round ? cylinder : box,
                transform = Matrix4x4.TRS(new(x, y, z), Quaternion.Euler(0, 0, roll), new(w, round ? h * .5f : h, d))
            });
        }
        void Batch(Transform pivot, string label)
        {
            void Bake(List<CombineInstance> parts, Material surface)
            {
                var mesh = new Mesh { name = label };
                batches.Add(mesh);
                mesh.CombineMeshes(parts.ToArray());
                mesh.UploadMeshData(true);
                Mount(pivot, mesh, Vector3.zero, surface);
                parts.Clear();
            }
            Bake(beams, steel);
            if (windows.Count > 0) Bake(windows, amber);
        }

        // The middle floors enclose the lift. Lights ride with the grilles, outside the combat area.
        Add(0, 0, 13.1f, 27, 20.8f, .5f);
        for (int i = -2; i < 2; i++)
        {
            float y = (i + .5f) * 5.2f;
            int litSide = i % 2 == 0 ? -1 : 1;
            Add(0, y, 12.35f, .24f, 5.2f, .42f);
            Add(0, y, 12.09f, 1.03f, 1.03f, .23f, 45);
            Add(0, y, 11.95f, .88f, .88f, .09f, 45);
            for (int j = 0; j < 4; j++)
            {
                float a = (j + .5f) * Mathf.PI * .5f;
                Add(.41f * Mathf.Cos(a), y + .41f * Mathf.Sin(a), 11.89f, .82f, .022f, .04f, -45 + 90 * j);
            }
            if (i == 0)
            {
                for (int j = -1; j <= 1; j++)
                    Add(j * .17f, y + j * .045f, 11.89f, .1f, .33f + j * .09f, .05f, -21, glow: true);
            }
            foreach (int side in new[] { -1, 1 })
            {
                Add(side * 1.64f, y, 12.7f, 3.14f, 4.93f, .2f);
                Add(side * 1.64f, y, 12.46f, .2f, 5.7f, .24f, side * 33);
                Add(side * 2.95f, y, 12.13f, .27f, 5.2f, .27f, round: true);
                Add(side * 3.72f, y, 12.08f, .58f, 5.2f, .58f, round: true);
                Add(side * 3.72f, y, 12.08f, .68f, .14f, .68f, round: true);
                Add(side * 5.53f, y, 12.42f, .48f, 5.2f, .58f);
                Add(side * 6.6f, y, 12.44f, .16f, 5.56f, .26f, side * -22);
                Add(side * 1.56f, y, 12.28f, 2.94f, .16f, .27f);
                // Recessed service panels and pipe collars catch the passing light.
                Add(side * 1.69f, y - 1.05f, 12.1f, 1.58f, 1.29f, .32f);
                Add(side * 1.69f, y - 1.05f, 11.91f, 1.42f, 1.12f, .12f);
                for (int j = -2; j <= 2; j++)
                {
                    Add(side * 1.69f, y - .96f + j * .127f, 11.8f, 1.14f, .056f, .19f);
                    Add(side * 2.95f, y + j * 1.04f, 12.13f, .41f, .13f, .41f, round: true);
                }
                for (int j = 0; j < 3; j++)
                    Add(side * (1.22f + .46f * j), y - 2.12f, 12.08f, .102f, 1, .14f);
                Add(side * 1.56f, y + 1.51f, 12.16f, 2.47f, .74f, .37f);
                Add(side * 1.56f, y + 1.8f, 11.87f, 2.56f, .09f, .36f);
                if (side == litSide)
                    Add(side * 1.56f, y + 1.51f, 11.96f, 2.19f, .36f, .06f, glow: true);
                for (int j = -1; j <= 1; j++)
                    Add(side * 1.56f, y + 1.51f + j * .12f, 11.88f, 2.26f, .045f, .11f);
                for (int j = -2; j <= 2; j++)
                    Add(side * 1.56f + j * .51f, y + 1.51f, 11.82f, .045f, .47f, .08f);
            }
            shaftLights[i + 2] = Glow(cage, "Shaft lamp", new(litSide * 1.56f, y + 1.51f, 10.6f), 8, 48);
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
        Batch(cage, "Passing trusses");

        // A suspension line between the mine's two watchtowers.
        for (int i = -12; i <= 12; i++)
        {
            float y = Mine + 3.58f + .012f * i * i;
            Add(i * .6f, y, 24, .69f, .034f, .044f, i * 2.29f);
            if (i % 3 == 0)
            {
                Add(i * .6f, y - .12f, 24, .027f, .24f, .027f);
                Add(i * .6f, y - .24f, 24, .12f, .13f, .12f, glow: true);
            }
        }
        Batch(skyline, "Catenary");
        Mount(skyline, mineworks, new(0, Mine, 0), steel, oxide, brass, amber);
        Mount(skyline, foundry, new(0, -52, 0), steel, oxide, brass, furnace);
        Glow(skyline, "Winding house", new(-3.7f, Mine + 1.65f, 16.4f), 5, 23);
        Glow(skyline, "Shift house", new(3.85f, Mine + 2.85f, 17.45f), 5, 18);
        Glow(skyline, "Boiler", new(4.12f, -50.3f, 17.1f), 5, 35);
        pour = Glow(skyline, "Molten copper", new(-3.35f, -50.78f, 16.75f), 5, 52);
        foreach (int side in new[] { -1, 1 })
        {
            var foot = new Vector3(side * 2.11f, .86f, 6.56f);
            Add(foot.x, .4f, foot.z, .14f, .8f, .14f);
            Add(foot.x, .79f, foot.z, .31f, .08f, .35f);
            Add(foot.x, .12f, foot.z, .24f, .24f, .24f);
            var lamp = Mount(scenery, lantern, foot, steel, amber);
            lamp.localScale = Vector3.one * 1.24f;
            lamp.localRotation = Quaternion.Euler(0, -72 * side, 0);
            Glow(scenery, "Rail light", foot + new Vector3(-side * .26f, .42f, -.19f), 3.65f, 3.7f);
        }
        Batch(scenery, "Lamp stands");
    }

    static Transform Mount(Transform parent, Mesh mesh, Vector3 position, params Material[] surfaces)
    {
        var prop = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
        prop.transform.SetParent(parent, false);
        prop.transform.localPosition = position;
        prop.GetComponent<MeshFilter>().sharedMesh = mesh;
        var render = prop.GetComponent<MeshRenderer>();
        render.sharedMaterials = surfaces;
        render.shadowCastingMode = ShadowCastingMode.Off;
        return prop.transform;
    }

    static Light Glow(Transform parent, string label, Vector3 position, float range, float intensity)
    {
        var light = new GameObject(label, typeof(Light)).GetComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.range = range;
        light.color = LampColor;
        light.intensity = intensity;
        return light;
    }
}
