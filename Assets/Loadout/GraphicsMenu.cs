using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Halfstep;

internal sealed class GraphicsMenu : MenuDisplay
{
    const string Preference = "Halfstep.Graphics";
    const string Width = "Halfstep.Width", Height = "Halfstep.Height", Fullscreen = "Halfstep.Fullscreen";
    const float ConfirmTime = 12;
    enum Preset { Performance, Balanced, High, RayGI }
    RenderPipelineAsset original;
    UniversalRenderPipelineAsset pipeline;
    ScriptableRendererFeature indirect;
    bool wasActive;

    CanvasGroup armory, options;
    Button entry, apply;
    TextMeshProUGUI modeLabel, sizeLabel, qualityLabel, hint, applyLabel, backLabel;
    Vector2Int[] sizes;
    Vector2Int desktop, previous;
    FullScreenMode previousMode;
    bool fullscreen;
    int size, quality, count;
    float deadline;
    System.Action<int> setQuality;

    internal void Init(Camera view, RedrockStation station)
    {
        RestoreDisplay();
        // Keep the project assets unchanged when testing presets in the Editor.
        original = QualitySettings.renderPipeline;
        pipeline = Instantiate(UniversalRenderPipeline.asset);
        // The feature is shared with the original asset and may be absent on other platforms.
        if (pipeline.rendererDataList.Length > 1)
            indirect = pipeline.rendererDataList[1].rendererFeatures.Find(f => f && f.name == "Surface Cache Global Illumination");
        wasActive = indirect && indirect.isActive;
        QualitySettings.renderPipeline = pipeline;
        count = SystemInfo.supportsInlineRayTracing ? 4 : 3;
        var panel = transform.Find("Armory");
        armory = panel.gameObject.AddComponent<CanvasGroup>();
        UseFonts(panel);
        var header = panel.Find("Header");
        var section = header.Find("Section").GetComponent<TextMeshProUGUI>();
        entry = Key(header, "graphics", 260, 1, 250, 52, Slate, Open);
        section.rectTransform.SetParent(entry.transform, false);
        section.rectTransform.sizeDelta = new(214, 52);
        section.rectTransform.anchoredPosition = new(116, -26);
        section.fontSize = 18;
        section.color = Ivory;
        section.raycastTarget = false;
        Arrow(entry.transform, 222, 26, Amber);

        setQuality = index =>
        {
            var (label, scale, resolution) = Settings(index);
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
        };
        setQuality(SavedQuality());
        BuildPanel();
    }

    static void RestoreDisplay()
    {
        if (Application.isEditor || !PlayerPrefs.HasKey(Width)) return;
        // A recovery shortcut must still work if the saved mode is unusable.
        if (System.Environment.GetCommandLineArgs().Any(arg => arg is "-screen-width" or "-screen-height"
            or "-screen-fullscreen" or "-window-mode")) return;
        int width = PlayerPrefs.GetInt(Width), height = PlayerPrefs.GetInt(Height);
        var display = Screen.mainWindowDisplayInfo;
        if (width < 640 || height < 480 || width > display.width || height > display.height) return;
        bool full = PlayerPrefs.GetInt(Fullscreen) == 1;
        if (Screen.width != width || Screen.height != height || Screen.fullScreen != full)
            Screen.SetResolution(width, height, full);
    }

    int SavedQuality()
    {
        int value = PlayerPrefs.GetInt(Preference, (int)Preset.Balanced);
        return value >= 0 && value < count ? value : (int)Preset.Balanced;
    }

    static (string label, float scale, int shadows) Settings(int index) => (Preset)index switch
    {
        Preset.Performance => ("FAST", .8f, 1024),
        Preset.High => ("HIGH", 1.25f, 4096),
        Preset.RayGI => ("RAY GI", 1.25f, 4096),
        _ => ("BALANCED", 1f, 2048)
    };

    void BuildPanel()
    {
        // Share the loadout's Canvas and EventSystem. Only the dialog accepts input while open.
        overlay = gameObject;
        var shade = Layer("Display settings", new Color32(5, 10, 16, 215));
        menu = shade.gameObject;
        var card = Box(Center(shade), 350, 145, 740, 520, Ink);
        Box(card, 0, 0, 740, 4, Amber);
        Label(card, "GRAPHICS", 40, 24, 450, 64, 42, Ivory);
        Label(card, "THIS DEVICE", 490, 24, 210, 64, 19, Amber, right: true);
        var rows = Rect(card, "Options", 40, 106, 660, 226);
        options = rows.gameObject.AddComponent<CanvasGroup>();
        modeLabel = Row("DISPLAY MODE", "mode", 0, _ => fullscreen = !fullscreen);
        sizeLabel = Row("RESOLUTION", "size", 80, step => size = (size + step + sizes.Length) % sizes.Length);
        qualityLabel = Row("QUALITY", "quality", 160, step => quality = (quality + step + count) % count);
        hint = Label(card, "", 40, 345, 660, 44, 19, Ash, prose: true);
        Box(card, 40, 400, 660, 2, Slate);
        var back = Key(card, "graphicsBack", 40, 420, 250, 64, Slate, Cancel);
        backLabel = Label(back.transform, "", 20, 0, 212, 64, 23, Ivory);
        apply = Key(card, "applyGraphics", 304, 420, 396, 64, Amber, Apply);
        applyLabel = Label(apply.transform, "", 22, 0, 318, 64, 24, Ink);
        Arrow(apply.transform, 360, 32, Ink);
        menu.SetActive(false);

        TextMeshProUGUI Row(string title, string name, float y, System.Action<int> adjust)
        {
            Label(rows, title, 0, y, 208, 64, 23, Ivory);
            var value = Box(rows, 288, y, 300, 64, Slate);
            var text = Label(value, "", 0, 0, 300, 64, 24, Ivory);
            text.alignment = TextAlignmentOptions.Midline;
            var prev = Key(rows, name + "Prev", 216, y, 64, 64, Slate, () => Change(-1));
            var next = Key(rows, name + "Next", 596, y, 64, 64, Slate, () => Change(1));
            Arrow(prev.transform, 26, 32, Amber, left: true);
            Arrow(next.transform, 26, 32, Amber);

            void Change(int step)
            {
                adjust(step);
                Refresh();
            }
            return text;
        }
    }

    void Open()
    {
        var display = Screen.mainWindowDisplayInfo;
        desktop = new(display.width, display.height);
        previous = new(Screen.width, Screen.height);
        if (desktop.x <= 0 || desktop.y <= 0) desktop = previous;
        previousMode = Screen.fullScreenMode;
        fullscreen = Screen.fullScreen;
        quality = SavedQuality();
        sizes = Screen.resolutions.Select(r => new Vector2Int(r.width, r.height))
            .Where(s => s.x >= 1024 && s.y >= 720 && s.x <= desktop.x && s.y <= desktop.y && s.x >= s.y)
            .Append(desktop).Append(previous).Distinct().OrderBy(s => s.x).ThenBy(s => s.y).ToArray();
        size = System.Array.IndexOf(sizes, previous);
        armory.interactable = false;
        menu.SetActive(true);
        Refresh();
        apply.Select();
    }

    void Refresh()
    {
        modeLabel.text = fullscreen ? "FULLSCREEN" : "WINDOWED";
        var pixels = sizes[size];
        sizeLabel.text = $"{pixels.x} x {pixels.y}" + (pixels == desktop ? "   <color=#FFB44D>NATIVE</color>" : "");
        qualityLabel.text = Settings(quality).label;
        hint.text = Application.isEditor ? "Display changes apply in the desktop player."
            : fullscreen ? "Borderless fullscreen scales the game to fill your display." : "Resolution sets the game window size.";
        applyLabel.text = "APPLY";
        backLabel.text = "BACK";
    }

    void Apply()
    {
        if (deadline == 0 && !Application.isEditor && (previous != sizes[size] || fullscreen != Screen.fullScreen))
        {
            var pixels = sizes[size];
            Screen.SetResolution(pixels.x, pixels.y, fullscreen);
            deadline = Time.realtimeSinceStartup + ConfirmTime;
            options.interactable = false;
            applyLabel.text = "KEEP CHANGES";
            backLabel.text = "REVERT";
            apply.Select();
            return;
        }
        if (deadline > 0)
        {
            // The EventSystem can dispatch Keep Changes before the timeout check in Duel.Update.
            float remaining = deadline - Time.realtimeSinceStartup;
            if (remaining <= 0)
            {
                Cancel();
                return;
            }
            // Unity applies a mode change at frame end. Ignore a double-click on Apply.
            if (remaining > ConfirmTime - .4f) return;
            PlayerPrefs.SetInt(Width, Screen.width);
            PlayerPrefs.SetInt(Height, Screen.height);
            PlayerPrefs.SetInt(Fullscreen, Screen.fullScreen ? 1 : 0);
        }
        setQuality(quality);
        PlayerPrefs.SetInt(Preference, quality);
        PlayerPrefs.Save();
        Close();
    }

    internal bool HandleMenu(bool escape)
    {
        if (!menu.activeSelf) return false;
        if (escape || deadline > 0 && Time.realtimeSinceStartup >= deadline) Cancel();
        else if (deadline > 0)
            hint.text = $"Keep {Screen.width} x {Screen.height}? Reverting in {Mathf.CeilToInt(deadline - Time.realtimeSinceStartup)} seconds.";
        return true;
    }

    void Cancel()
    {
        if (deadline > 0) Screen.SetResolution(previous.x, previous.y, previousMode);
        Close();
    }

    void Close()
    {
        deadline = 0;
        options.interactable = true;
        menu.SetActive(false);
        armory.interactable = true;
        entry.Select();
    }

    void OnDestroy()
    {
        if (indirect) indirect.SetActive(wasActive);
        if (pipeline && QualitySettings.renderPipeline == pipeline) QualitySettings.renderPipeline = original;
        Destroy(pipeline);
    }
}
