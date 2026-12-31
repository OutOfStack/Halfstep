// Start on the muted loadout. Both peers use the game's default relay.
using Halfstep;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel.Choosing)
    throw new System.InvalidOperationException("Open a fresh muted loadout.");
var random = Random.state;
var timing = Time.captureDeltaTime;
var tuning = duel.tuning;
var input = DuelSession.Field("input");
var link = DuelSession.Field("link");
var savedInput = input.GetValue(duel);
HighNoonLink peer = null;
HighNoonLink Local() => (HighNoonLink)link.GetValue(duel);
void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();
bool Message(string text, string other = null)
{
    var labels = Object.FindObjectsByType<TextMeshProUGUI>();
    return labels.Any(label => label.text.Contains(text)) && (other == null || labels.Any(label => label.text.Contains(other)));
}

async Task Until(System.Func<bool> done, string operation)
{
    double deadline = Time.realtimeSinceStartupAsDouble + 10;
    while (!done())
    {
        if (Time.realtimeSinceStartupAsDouble > deadline)
            throw new System.Exception($"Timed out at {operation}. {Local()?.Error} {peer?.Error}");
        await Awaitable.NextFrameAsync();
    }
}

async Task<byte[]> Read(byte type)
{
    byte[] packet = null;
    await Until(() => peer.TryReceive(out packet), "packet " + type);
    if (packet[0] != type) throw new System.Exception($"Expected {type}, got {packet[0]}.");
    return packet;
}

try
{
    Click("noon");
    await Until(() => GameObject.Find("invite") != null, "room setup");
    var invite = GameObject.Find("invite").GetComponent<TMP_InputField>();
    var join = GameObject.Find("join").GetComponent<Button>();
    invite.text = "ABC01I";
    if (GameObject.Find("relay") || join.interactable || !Message("never contain"))
        throw new System.Exception("Expected a code-only lobby with invalid codes blocked.");
    peer = new HighNoonLink(true, "");
    await Until(() => peer.Listening, "open peer room");
    invite.text = peer.Code.ToLowerInvariant();
    if (!join.interactable) throw new System.Exception("Valid room code rejected.");
    Click("join");
    peer.Send(await Read(3));
    peer.Send(new byte[] { 4, 0, 0, 0, 0 });
    await Until(() => Message("SET BY HOST", "OFF FOR BOTH"), "guest rules");
    foreach (var key in new[] { "weapon", "skill", "shield" })
        if (GameObject.Find(key).GetComponent<Button>().interactable)
            throw new System.Exception($"Guest can edit {key}.");
    Click("ready");
    await Read(5);
    peer.Send(new byte[] { 4, 1, 0, 0, 1 });
    await Until(() => Message("ON FOR BOTH", "ready up again"), "updated rules");
    // The host committed to Begin before seeing the guest cancel their ready signal.
    Click("ready");
    await Read(5);
    Click("ready");
    if ((await Read(5))[2] != 0) throw new System.Exception("Expected a cancellation.");
    peer.Send(new byte[] { 5, 1, 1 });
    peer.Send(new byte[] { 6, 1 });
    await Until(() => Local() == null || peer.TryReceive(out _), "start after crossing cancellation");
    if (Local() == null) throw new System.Exception("Late cancellation closed the room.");
    peer.Dispose();
    await Until(() => Local() == null && GameObject.Find("create") != null, "leave guest room");
    invite.text = "";
    foreach (var mismatch in new[] { "protocol", "rules", "none" })
    {
        Click("create");
        await Until(() => Local()?.Listening == true && Message("YOU SET THE RULES"), "host invitation");
        peer = new HighNoonLink(false, Local().Code);
        var hello = await Read(3);
        if (mismatch == "protocol") hello[1] ^= 1;
        if (mismatch == "rules") hello[^1] ^= 1;
        peer.Send(hello);
        if (mismatch == "none") break;
        await Until(() => Local() == null && Message("same build"), "reject " + mismatch);
        peer.Dispose();
    }

    var gear = await Read(4);
    await Until(() => GameObject.Find("ready")?.GetComponent<Button>().IsInteractable() == true, "ready button");
    peer.Send(new byte[] { 5, gear[1], 1 });
    Click("ready");
    var ready = await Read(5);
    var begin = await Read(6);
    if (ready[1] != gear[1] || ready[2] != 1 || begin[1] != gear[1])
        throw new System.Exception("Ready and begin disagree with the offered rules.");

    Time.captureDeltaTime = Time.fixedDeltaTime;
    var pose = DuelSession.Field("currentLocal");
    var kick = pose.FieldType.GetProperty("Kick");
    var delayed = new Queue<byte[]>();
    bool tapped = false, impact = false;
    float lastKick = 0;
    int shots = 0;
    await Until(() =>
    {
        while (peer.TryReceive(out var packet))
        {
            if (packet[0] == HighNoonRound.Impact) { impact = true; continue; }
            if (packet[0] != HighNoonRound.Input) throw new System.Exception("Unexpected game packet.");
            System.Array.Clear(packet, 17, 9); // Keep the round and aim, clear movement and actions.
            delayed.Enqueue(packet);
            if (delayed.Count > 6) peer.Send(delayed.Dequeue());
        }
        if (!tapped && duel.RoundTime > .1f)
        {
            input.SetValue(duel, new Command { Fire = true, Aim = System.Numerics.Vector3.UnitZ });
            tapped = true;
        }
        float current = (float)kick.GetValue(pose.GetValue(duel));
        if (current > lastKick && (++shots != 1 || duel.Rules.History.Count != 0))
            throw new System.Exception("Recoil was late or repeated on confirmation.");
        lastKick = current;
        return impact && current == 0;
    }, "predicted shot and confirmed impact");
    if (shots != 1 || duel.Rules.History.Count != 1 || !duel.Rules.History[0].Local)
        throw new System.Exception("Expected one predicted shot and one local result.");

    peer.Dispose();
    await Until(() => Local() == null && Message("rival left"), "clean leave");
    Click("back");
    await Until(() => duel.Choosing, "return to loadout");
    if (duel.tuning != tuning) throw new System.Exception("Room gear leaked into offline play.");
    return "PASS — online join and host, shared rules and ready reset, incompatible builds rejected, predicted recoil, one impact and clean leave";
}
finally
{
    peer?.Dispose();
    if (Local() != null) DuelSession.Method<System.Action<string>>(duel, "CloseRoom")(null);
    if (!duel.Choosing) DuelSession.Field("noonAction").SetValue(duel, "back");
    input.SetValue(duel, savedInput);
    Time.captureDeltaTime = timing;
    Random.state = random;
}
