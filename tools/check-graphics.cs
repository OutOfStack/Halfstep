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
try
{
    for (int i = 0; i < count; i++)
    {
        button.onClick.Invoke();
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
return $"PASS — {count} graphics presets";
