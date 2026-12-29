// Run in a fresh muted SampleScene loadout. Cycle through all supported presets and restore the saved choice.
using Halfstep;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel.Choosing)
    throw new System.InvalidOperationException("Needs a fresh muted loadout.");
var button = GameObject.Find("graphics").GetComponent<Button>();
var label = button.GetComponentInChildren<TMPro.TMP_Text>();
var station = Object.FindAnyObjectByType<RedrockStation>();
var main = duel.Player.Eye.GetComponentInChildren<Camera>().GetUniversalAdditionalCameraData();
var portrait = station.GetComponentInChildren<Camera>(true).GetUniversalAdditionalCameraData();
var dust = station.transform.Find("Sunlit dust").GetComponent<Renderer>();
var weather = new MaterialPropertyBlock();
const string key = "Halfstep.Graphics";
int original = PlayerPrefs.GetInt(key, -1);
int count = SystemInfo.supportsInlineRayTracing ? 4 : 3;
var seen = new bool[count];
void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
try
{
    button.onClick.Invoke();
    Canvas.ForceUpdateCanvases();
    var labels = GameObject.Find("Options").GetComponentsInChildren<TMPro.TMP_Text>();
    var size = labels.Single(t => t.text.StartsWith($"{Screen.width} x {Screen.height}"));
    var mode = labels.Single(t => t.text is "WINDOWED" or "FULLSCREEN");
    string first = size.text, display = mode.text;
    if (GameObject.Find("Start duel").GetComponent<Button>().IsInteractable() ||
        Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Length != 1)
        throw new System.Exception("Graphics dialog does not own input.");
    Click("modeNext");
    if (mode.text == display) throw new System.Exception("Display mode did not change.");
    Click("sizePrev");
    Click("sizeNext");
    if (size.text != first) throw new System.Exception("Previous and next resolutions do not agree.");
    var choices = new System.Collections.Generic.HashSet<string>();
    do
    {
        if (!choices.Add(size.text) || size.preferredWidth > size.rectTransform.rect.width + 1)
            throw new System.Exception("Duplicate or clipped resolution.");
        Click("sizeNext");
    } while (size.text != first);
    if (!choices.Any(s => s.Contains("NATIVE"))) throw new System.Exception("No desktop resolution.");
    Click("qualityNext");
    Click("graphicsBack");
    if (PlayerPrefs.GetInt(key, -1) != original || !button.IsInteractable())
        throw new System.Exception("Back changed the preset or left the loadout blocked.");
    for (int i = 0; i < count; i++)
    {
        button.onClick.Invoke();
        Click("qualityNext");
        Click("applyGraphics");
        await Task.Delay(150);
        var index = PlayerPrefs.GetInt(key);
        var pipeline = UniversalRenderPipeline.asset;
        if (seen[index] || !duel.Choosing || label.preferredWidth > label.rectTransform.rect.width)
            throw new System.Exception("Preset skipped or label clipped.");
        seen[index] = true;
        var renderer = pipeline.GetRenderer(index == 3 ? 1 : 0);
        if (count == 4 && pipeline.rendererDataList[1].rendererFeatures
            .Single(f => f.name == "Surface Cache Global Illumination").isActive != (index == 3))
            throw new System.Exception("Surface Cache must only track changes on Ray GI.");
        dust.GetPropertyBlock(weather);
        var air = weather.GetVector("_Weather");
        if (!dust.enabled || !dust.sharedMaterial.GetTexture("_Turbulence") ||
            air.y != 1 || air.z != (index >= 2 ? 1 : 0))
            throw new System.Exception($"Inconsistent Redrock dust on preset {index}.");
        if (main.scriptableRenderer != renderer || portrait.scriptableRenderer != renderer ||
            pipeline.renderScale != new[] { .8f, 1, 1.25f, 1.25f }[index] ||
            pipeline.mainLightShadowmapResolution != new[] { 1024, 2048, 4096, 4096 }[index])
            throw new System.Exception($"Inconsistent graphics preset {index}.");
        if (index == 3 && renderer == pipeline.GetRenderer(0))
            throw new System.Exception("Ray GI fell back to the default renderer.");
    }
    if (!station.GetComponentInChildren<ReflectionProbe>().texture)
        throw new System.Exception("The deck probe never rendered.");
}
finally
{
    if (original == -1) PlayerPrefs.DeleteKey(key);
    else PlayerPrefs.SetInt(key, original);
    PlayerPrefs.Save();
}
return $"PASS — display mode, resolution list, cancel and {count} graphics presets";
