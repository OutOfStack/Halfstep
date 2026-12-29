using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Halfstep;

internal sealed class GraphicsMenu : MenuDisplay
{
    const string Preference = "Halfstep.Graphics";
    enum Preset { Performance, Balanced, High, RayGI }
    RenderPipelineAsset original;
    UniversalRenderPipelineAsset pipeline;
    ScriptableRendererFeature indirect;
    bool wasActive;

    internal void Init(Camera view, RedrockStation station)
    {
        // Keep the project assets unchanged when testing presets in the Editor.
        original = QualitySettings.renderPipeline;
        pipeline = Instantiate(UniversalRenderPipeline.asset);
        // The feature is shared with the original asset and may be absent on other platforms.
        if (pipeline.rendererDataList.Length > 1)
            indirect = pipeline.rendererDataList[1].rendererFeatures.Find(f => f && f.name == "Surface Cache Global Illumination");
        wasActive = indirect && indirect.isActive;
        QualitySettings.renderPipeline = pipeline;
        int count = SystemInfo.supportsInlineRayTracing ? 4 : 3;
        int index = PlayerPrefs.GetInt(Preference, (int)Preset.Balanced);
        if (index < 0 || index >= count) index = (int)Preset.Balanced;
        var header = transform.Find("Armory/Header");
        var section = header.Find("Section").GetComponent<TextMeshProUGUI>();
        var button = Key(header, "graphics", 260, 1, 250, 52, Slate, Cycle);
        section.rectTransform.SetParent(button.transform, false);
        section.rectTransform.sizeDelta = new(214, 52);
        section.rectTransform.anchoredPosition = new(116, -26);
        section.fontSize = 18;
        section.color = Ivory;
        section.raycastTarget = false;
        Arrow(button.transform, 222, 26, Amber);

        Apply();

        void Cycle()
        {
            index = (index + 1) % count;
            Apply();
            PlayerPrefs.SetInt(Preference, index);
        }

        void Apply()
        {
            var (label, scale, resolution) = (Preset)index switch
            {
                Preset.Performance => ("FAST", .8f, 1024),
                Preset.High => ("HIGH", 1.25f, 4096),
                Preset.RayGI => ("RAY GI", 1.25f, 4096),
                _ => ("BALANCED", 1f, 2048)
            };
            section.text = $"GRAPHICS   <color=#FFB44D>{label}</color>";
            pipeline.renderScale = scale;
            pipeline.mainLightShadowmapResolution = resolution;
            station.SetShafts(index >= (int)Preset.High);
            // Renderer 1 is the opt-in Surface Cache renderer in PC_RPAsset.
            bool rayGI = index == (int)Preset.RayGI;
            int renderer = rayGI ? 1 : -1;
            // An unused surface cache stops tracking scene changes after 64 unrendered frames.
            if (indirect && indirect.isActive != rayGI)
            {
                indirect.SetActive(rayGI);
                if (!indirect.isActive) indirect.Dispose();
            }
            view.GetUniversalAdditionalCameraData().SetRenderer(renderer);
            station.GetComponentInChildren<Camera>(true).GetUniversalAdditionalCameraData().SetRenderer(renderer);
        }
    }

    void OnDestroy()
    {
        if (indirect) indirect.SetActive(wasActive);
        if (pipeline && QualitySettings.renderPipeline == pipeline) QualitySettings.renderPipeline = original;
        Destroy(pipeline);
    }
}
