// Start on the muted SampleScene loadout. Control the clock, but use real actions to enter, shoot, retry and leave.
using Halfstep;
using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel.Choosing)
    throw new InvalidOperationException("Open a fresh muted loadout.");
var camera = duel.Player.Eye.GetComponentInChildren<Camera>();
var fov = camera.fieldOfView;
var tick = DuelSession.Method<Action>(duel, "FixedUpdate");
var advance = DuelSession.Method<Action<float, bool>>(duel, "AdvanceShift");
LastShift Story() => (LastShift)DuelSession.Field("shift").GetValue(duel);
var lamps = (Renderer[])DuelSession.Field("lamps").GetValue(duel);
var lit = (Material)DuelSession.Field("lit").GetValue(duel);
int Lights() => lamps.Count(l => l.sharedMaterial == lit);
var mouse = InputSystem.AddDevice<Mouse>();
var keyboard = InputSystem.AddDevice<Keyboard>();
var speed = Time.timeScale;
var random = UnityEngine.Random.state;
async Task Press(Key key = Key.None)
{
    if (key == Key.None) InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
    else InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
    await Task.Delay(130);
    InputSystem.QueueStateEvent(mouse, new MouseState());
    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
    await Task.Delay(130);
}
try
{
    Time.timeScale = 0;
    UnityEngine.Random.InitState(1719);
    GameObject.Find("lastShift").GetComponent<Button>().onClick.Invoke();
    await Task.Delay(160);
    if (duel.Choosing || duel.Sable || Lights() != 3 || duel.Rules.WinsRequired != 1)
        throw new Exception("Missing ordinary draw against Jack.");
    for (int i = 0; i < 2500 && !duel.Rules.Finished; i++) tick();
    if (!duel.Rules.Finished || Lights() != 0) throw new Exception("Opening round stalled.");
    await Press();
    if (Story() == null || Lights() != 3 || duel.Paused) throw new Exception("Missing descent.");
    advance(LastShift.Brake + 1.1f, false);
    if (Lights() != 2) throw new Exception("First lamp.");
    await Press();
    if (!GameObject.Find("Canyon dust").GetComponent<ParticleSystem>().isPaused)
        throw new Exception("Dust still moving after the brake.");
    advance(2.6f, false);
    tick();
    if (Lights() != 1 || Story().Resolved || duel.Rules.Countdown != duel.tuning.countdown)
        throw new Exception("Combat advanced or an early click fired.");
    await Press(Key.Escape);
    if (!duel.Paused) throw new Exception("Could not pause.");
    var stopped = camera.transform.rotation;
    await Press();
    if (duel.Paused || Story().Fired || camera.transform.rotation != stopped)
        throw new Exception("Resume changed the camera or fired a shot.");
    await Press();
    advance(2, false);
    if (!Story().Fired || !Story().Finished || !duel.Paused) throw new Exception("Shot ending.");
    await Press();
    if (!Story().Finished) throw new Exception("Clicking outside the choices restarted the descent.");
    GameObject.Find("retryDescent").GetComponent<Button>().onClick.Invoke();
    await Task.Delay(160);
    if (Story().Resolved || Lights() != 3) throw new Exception("Retry retained the last choice.");
    for (int i = 0; i < 160 && !Story().Finished; i++) advance(.1f, false);
    if (!Story().Finished || Story().Fired || Lights() != 0) throw new Exception("Silent ending.");
    GameObject.Find("mainMenu").GetComponent<Button>().onClick.Invoke();
    await Task.Delay(160);
    if (!duel.Choosing || Story() != null || GameObject.Find("The pit hand") || GameObject.Find("Bounty route") ||
        camera.fieldOfView != fov || duel.Rules.WinsRequired != 3)
        throw new Exception("Story state leaked into the loadout.");
    return "PASS — ordinary draw, stall, pause, gunshot, retry, silence and exit";
}
finally
{
    Time.timeScale = speed;
    UnityEngine.Random.state = random;
    InputSystem.RemoveDevice(mouse);
    InputSystem.RemoveDevice(keyboard);
}
