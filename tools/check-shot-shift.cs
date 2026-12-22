// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-shot-shift.cs.
// P11: turning should leave the two marks together. Strafing should separate them until the shot fires.
using UnityEngine;
using Halfstep;
using System.Reflection;

var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || duel == null || duel.tuning.footwork != Footwork.Strafe)
    throw new System.InvalidOperationException("Enter Play mode in SampleScene with free movement.");
var hud = duel.GetComponent<DuelHud>();
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var tick = typeof(Duel).GetMethod("FixedUpdate", flags).CreateDelegate<System.Action>(duel);
var draw = typeof(DuelHud).GetMethod("LateUpdate", flags).CreateDelegate<System.Action>(hud);
var input = typeof(Duel).GetField("input", flags);
var view = duel.Player.Eye.GetComponentInChildren<Camera>();
RectTransform Mark(string name) => (RectTransform)typeof(DuelHud).GetField(name, flags).GetValue(hud);
var cross = Mark("marker");
var diamond = Mark("lockPoint");
var saved = UnityEngine.Random.state;
var audio = duel.GetComponent<AudioSource>();
var wasMuted = audio.mute;
try
{
    audio.mute = true;
    audio.Stop();
    duel.ForgetPlayer();
    duel.Restart();
    duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
    input.SetValue(duel, new Command { Aim = System.Numerics.Vector3.UnitZ, Fire = true });
    for (int i = 0; i < 60 && duel.Rules.Player.Phase != Phase.Commit; i++) tick();
    view.transform.rotation = Quaternion.Euler(0, 6, 0);
    draw();
    if (!cross.gameObject.activeSelf || diamond.gameObject.activeSelf)
        throw new System.Exception("Looking around should show only the locked cross.");
    var target = duel.Player.Eye.position;
    target.z = duel.Bot.transform.position.z;
    input.SetValue(duel, new Command { Move = 1 });
    for (int i = 0; i < 10; i++) tick();
    draw();
    if (!diamond.gameObject.activeSelf || !Mark("shiftLine").gameObject.activeSelf ||
        Vector2.Distance(diamond.anchorMin, view.WorldToViewportPoint(target)) > .001f ||
        Vector2.Distance(diamond.anchorMin, cross.anchorMin) < .01f)
        throw new System.Exception("Strafing should leave the diamond on the original target.");
    for (int i = 0; i < 60 && !duel.Rules.Player.Fired; i++) tick();
    var end = ((Vector3[])typeof(Duel).GetField("shotEnd", flags).GetValue(duel))[0];
    if (!duel.Rules.Player.Fired || Vector2.Distance(cross.anchorMin, view.WorldToViewportPoint(end)) > .001f)
        throw new System.Exception("Shot missed the amber cross.");
    draw();
    if (diamond.gameObject.activeSelf || cross.gameObject.activeSelf || Mark("shiftLine").gameObject.activeSelf)
        throw new System.Exception("Markers stayed visible after firing.");
}
finally
{
    input.SetValue(duel, default(Command));
    duel.ForgetPlayer();
    duel.Restart();
    audio.Stop();
    audio.mute = wasMuted;
    UnityEngine.Random.state = saved;
}
return "PASS";
