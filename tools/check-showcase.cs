// Run in a freshly opened, muted SampleScene loadout. Checks the opening and defeat cameras.
using System;
using System.Linq;
using System.Threading.Tasks;
using Halfstep;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel.Choosing)
    throw new InvalidOperationException("Open the muted loadout in Play mode.");

var camera = duel.Player.Eye.GetComponentInChildren<Camera>();
var portrait = UnityEngine.Object.FindAnyObjectByType<RedrockStation>().GetComponentInChildren<Camera>(true);
var button = UnityEngine.Object.FindObjectsByType<Button>().Single(b => b.name == "Start duel");
var initialScale = Time.timeScale;
var mouse = InputSystem.AddDevice<Mouse>();
try
{
    Time.timeScale = 0;
    button.onClick.Invoke();
    await Task.Delay(180);
    if (duel.Choosing || camera.enabled || !portrait.isActiveAndEnabled || duel.Rules.Countdown != duel.tuning.countdown)
        throw new Exception("Expected just the portrait camera at the start of the countdown.");

    var mask = duel.Bot.Eye.Find("Optics shell");
    var shell = mask.GetComponent<Renderer>();
    var mesh = mask.GetComponent<MeshFilter>().sharedMesh;
    if (mesh.name == "Deadeye")
    {
        int lens = Array.FindIndex(shell.sharedMaterials, m => m.HasProperty("_Aperture"));
        if (lens < 0 || mesh.GetSubMesh(lens).bounds.size.x < .03f)
            throw new Exception("The iris material must cover the glass, not a highlight.");
        var face = DuelSession.Method<Action<float, bool>>(duel.Bot, "FaceOff");
        var block = new MaterialPropertyBlock();
        float Aperture(float secondsLeft)
        {
            face(secondsLeft, true);
            shell.GetPropertyBlock(block);
            return block.GetFloat("_Aperture");
        }
        float closed = Aperture(3), open = Aperture(2.1f), focused = Aperture(1.5f);
        if (!(closed < focused && focused < open)) throw new Exception("Expected the iris to open and refocus.");
        face(duel.Rules.Countdown, true);
    }

    var aim = camera.transform.localRotation;
    InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
    await Task.Delay(150);
    InputSystem.QueueStateEvent(mouse, new MouseState());
    await Task.Delay(150);
    if (!camera.enabled || portrait.isActiveAndEnabled || camera.transform.localRotation != aim ||
        duel.Rules.Countdown != duel.tuning.countdown || duel.Rules.Player.ShotsFired != 0)
        throw new Exception("Skipping the portrait changed aim, clock or shots.");
    if (mesh.name == "Deadeye" && shell.HasPropertyBlock())
        throw new Exception("The portrait aperture survived the skip.");

    duel.Restart();
    await Task.Delay(120);
    if (portrait.isActiveAndEnabled || !camera.enabled || duel.Rules.Player.FireQueued)
        throw new Exception("Rematch should start in first person with an empty trigger queue.");

    // Ducking can move both mounting points offscreen while the cloth remains visible.
    var flags = UnityEngine.Object.FindAnyObjectByType<RedrockStation>().GetComponentsInChildren<MeshFilter>()
        .Select(f => f.sharedMesh).Where(m => m && m.name == "Station pennant").ToArray();
    if (flags.Length != 2 || flags.Any(m => m.vertices.Any(v => m.bounds.SqrDistance(v) > 1e-10f)))
        throw new Exception("Pennant bounds must cover the waving cloth.");

    using var session = new DuelSession();
    UnityEngine.Random.InitState(1719);
    session.StartRound();
    for (int i = 0; i < 2000 && !duel.Rules.Finished; i++) session.Step(default);
    if (!duel.Rules.Finished || duel.Rules.Bot.HP <= 0)
        throw new Exception("Expected the rival to win against an idle player.");
    Time.timeScale = 1;
    for (int i = 0; i < 40 && !portrait.isActiveAndEnabled; i++) await Task.Delay(50);
    if (camera.enabled || !portrait.isActiveAndEnabled)
        throw new Exception("Missing rival victory close-up.");
    duel.NextRound();
    await Task.Delay(150);
    if (!camera.enabled || portrait.isActiveAndEnabled || duel.Rules.Finished)
        throw new Exception("Victory close-up carried into the next round.");
    return "PASS";
}
finally
{
    InputSystem.RemoveDevice(mouse);
    Time.timeScale = initialScale;
    if (!duel.Choosing) duel.OpenLoadout();
}
