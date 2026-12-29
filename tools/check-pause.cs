// Start on the muted loadout. Route pointer clicks through the Input System, including press and release.
using Halfstep;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel.Choosing)
    throw new System.InvalidOperationException("Open a fresh muted loadout.");
var mouse = InputSystem.AddDevice<Mouse>();
var keys = InputSystem.AddDevice<Keyboard>();
var speed = Time.timeScale;
var random = Random.state;

async Task Escape()
{
    InputSystem.QueueStateEvent(keys, new KeyboardState(Key.Escape));
    await Task.Delay(100);
    InputSystem.QueueStateEvent(keys, new KeyboardState());
    await Task.Delay(100);
}

async Task Click(string name)
{
    Canvas.ForceUpdateCanvases();
    var events = Object.FindObjectsByType<EventSystem>().Single();
    var button = GameObject.Find(name)?.GetComponent<Button>();
    if (!button || !button.IsInteractable() || !(events.currentInputModule is UnityEngine.InputSystem.UI.InputSystemUIInputModule))
        throw new System.Exception("Missing control or input module for " + name);
    var rect = (RectTransform)button.transform;
    var point = RectTransformUtility.WorldToScreenPoint(null, rect.TransformPoint(rect.rect.center));
    var state = new MouseState { position = point };
    InputSystem.QueueStateEvent(mouse, state);
    await Task.Delay(80);
    InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left));
    await Task.Delay(100);
    if (name == "mainMenu" && !duel.Paused) throw new System.Exception("Menu press resumed the duel.");
    InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left, false));
    await Task.Delay(140);
}

try
{
    Time.timeScale = 0;
    duel.Restart();
    await Escape();
    if (!duel.Paused || !GameObject.Find("exitGame")) throw new System.Exception("Missing pause actions.");
    await Click("resume");
    if (duel.Paused || duel.Rules.Player.Fired) throw new System.Exception("Resume failed or fired.");
    await Escape();
    await Click("mainMenu");
    if (!duel.Choosing) throw new System.Exception("Missing loadout.");
    await Click("board");
    await Click("fixedPay");
    await Escape(); // Skip the ride.
    await Escape();
    await Click("mainMenu");
    await Click("cancel");
    if (!duel.Paused || duel.Run == null) throw new System.Exception("Lost the suspended run.");
    await Click("mainMenu");
    await Click("leave");
    if (!duel.Choosing || duel.Run != null) throw new System.Exception("Failed to leave run.");
    return "PASS — pause, resume, menu, keep and abandon run";
}
finally
{
    Time.timeScale = speed;
    Random.state = random;
    InputSystem.RemoveDevice(mouse);
    InputSystem.RemoveDevice(keys);
}
