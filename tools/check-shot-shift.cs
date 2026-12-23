// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-shot-shift.cs.
// P11: turning should leave the two marks together. Strafing should separate them until the shot fires.
using UnityEngine;
using Halfstep;

var session = new DuelSession();
var duel = session.Duel;
var hud = duel.GetComponent<DuelHud>();
var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
var draw = DuelSession.Method<System.Action>(hud, "LateUpdate");
var view = duel.Player.Eye.GetComponentInChildren<Camera>();
RectTransform Mark(string name) => (RectTransform)typeof(DuelHud).GetField(name, flags).GetValue(hud);
var cross = Mark("marker");
var diamond = Mark("lockPoint");
try
{
    if (duel.tuning.footwork != Footwork.Strafe) throw new System.InvalidOperationException("Switch to free movement first.");
    session.StartRound();
    session.Step(new Command { Aim = System.Numerics.Vector3.UnitZ, Fire = true });
    for (int i = 0; i < 59 && duel.Rules.Player.Phase != Phase.Commit; i++) session.Tick();
    view.transform.rotation = Quaternion.Euler(0, 6, 0);
    draw();
    if (!cross.gameObject.activeSelf || diamond.gameObject.activeSelf)
        throw new System.Exception("Looking around should show only the locked cross.");
    var target = duel.Player.Eye.position;
    target.z = duel.Bot.transform.position.z;
    for (int i = 0; i < 10; i++) session.Step(new Command { Move = 1 });
    draw();
    if (!diamond.gameObject.activeSelf || !Mark("shiftLine").gameObject.activeSelf ||
        Vector2.Distance(diamond.anchorMin, view.WorldToViewportPoint(target)) > .001f ||
        Vector2.Distance(diamond.anchorMin, cross.anchorMin) < .01f)
        throw new System.Exception("Strafing should leave the diamond on the original target.");
    for (int i = 0; i < 60 && !duel.Rules.Player.Fired; i++) session.Tick();
    var end = ((Vector3[])DuelSession.Field("shotEnd").GetValue(duel))[0];
    if (!duel.Rules.Player.Fired || Vector2.Distance(cross.anchorMin, view.WorldToViewportPoint(end)) > .001f)
        throw new System.Exception("Shot missed the amber cross.");
    draw();
    if (diamond.gameObject.activeSelf || cross.gameObject.activeSelf || Mark("shiftLine").gameObject.activeSelf)
        throw new System.Exception("Markers stayed visible after firing.");
}
finally
{
    session.Dispose();
}
return "PASS";
