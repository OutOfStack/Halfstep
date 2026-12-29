// Run from the default, muted loadout. Simulates complete matches against the live bots.
using Halfstep;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel || !duel.Choosing)
    throw new System.InvalidOperationException("Start a fresh muted SampleScene.");
var original = duel.tuning;
var saved = Random.state;
var sound = duel.GetComponent<AudioSource>();
bool muted = sound.mute;
string key = original.Easy ? "Halfstep.Bounty.Best.Easy" : "Halfstep.Bounty.Best";
int best = PlayerPrefs.GetInt(key, -1);
var tick = DuelSession.Method<System.Action>(duel, "FixedUpdate");
var update = DuelSession.Method<System.Func<bool>>(duel, "UpdateBounties");
var next = DuelSession.Method<System.Action>(duel, "AdvanceBounty");
var exit = DuelSession.Method<System.Action>(duel, "ExitRun");
var input = DuelSession.Field("input");

void Click(string name)
{
    var button = Object.FindObjectsByType<Button>().Single(b => b.name == name);
    if (!button.interactable) throw new System.Exception(name + " is disabled.");
    button.onClick.Invoke();
    update();
}

void SkipRide()
{
    var progress = DuelSession.Field("travel");
    var travel = DuelSession.Method<System.Action>(duel, "Travel");
    var drum = GameObject.Find("Port drum").transform;
    progress.SetValue(duel, .25f);
    travel();
    if (Quaternion.Angle(drum.localRotation, Quaternion.identity) < 10)
        throw new System.Exception("The hoist failed to turn during travel.");
    progress.SetValue(duel, .5f);
    travel();
    float shaftLight = RenderSettings.sun.intensity;
    var route = GameObject.Find("Bounty route");
    var tracks = route.GetComponents<AudioSource>();
    if (tracks.Length != 3 || tracks.Any(t => !t.clip || t.isPlaying))
        throw new System.Exception("The muted harness must load the lift sounds without queuing voices.");
    foreach (var name in new[] { "Mineworks", "Foundry", "Rail lantern" })
    {
        var prop = route.GetComponentsInChildren<MeshFilter>().First(m => m.name == name);
        var materials = prop.GetComponent<MeshRenderer>().sharedMaterials;
        if (materials.Length != prop.sharedMesh.subMeshCount || materials.Any(m => !m || !m.shader.isSupported))
            throw new System.Exception("Invalid scenery materials on " + name);
    }
    progress.SetValue(duel, 1f);
    update();
    if (Quaternion.Angle(drum.localRotation, Quaternion.identity) > .1f)
        throw new System.Exception("The cable drum failed to settle on arrival.");
    if (RenderSettings.sun.intensity <= shaftLight || GameObject.Find("Shaft lamp"))
        throw new System.Exception("Shaft lighting persisted after skipping the ride.");
}

void PlayRound(bool idle)
{
    var rules = duel.Rules;
    var p = rules.Player;
    var b = rules.Bot;
    int step = 0, lastDuck = -1;
    for (int i = 0; i < 1600 && !rules.Finished; i++)
    {
        if (rules.Countdown > 0 || idle)
        {
            tick();
            continue;
        }
        // Reproduce the low shotgun aim and mix in a duck on every third response.
        var aim = (duel.Bot.Eye.position - Vector3.up * .69f - duel.Player.Eye.position).normalized;
        if (b.Phase != Phase.Commit) step = 0;
        else if (b.CommitProgress(duel.tuning) > .48f && step == 0) step = p.Step > 0 ? -1 : 1;
        int duck = 0;
        if (step != 0 && b.ShotsFired % 3 == 1)
        {
            if (lastDuck != b.ShotsFired) duck = 2;
            lastDuck = b.ShotsFired;
            step = 0;
        }
        bool fake = duel.Run.Stage == 3 && !p.FeintUsed && b.CanGuard && p.Phase == Phase.Ready;
        input.SetValue(duel, new Command
        {
            Aim = new(aim.x, aim.y, aim.z),
            Fire = p.Phase == Phase.Ready && !fake,
            Feint = fake,
            Move = step,
            Dodge = duck,
            UseSkill = duel.ShouldUseSkill(p, b)
        });
        tick();
    }
    if (!rules.Finished || !duel.Paused) throw new System.Exception("Round did not end.");
    next();
}

try
{
    sound.mute = true;
    Random.InitState(1719);
    Click("board");
    // A pending loadout preview can differ from the saved level whose record we restore.
    Click(original.Easy ? "Easy" : "Standard");
    Click("weapon");
    Click("weapon");
    var run = duel.Run;
    var dust = GameObject.Find("Sunlit dust").GetComponent<Renderer>();
    var weather = new MaterialPropertyBlock();
    for (int stage = 1; stage <= 3; stage++)
    {
        if (run.Stage != stage || run.Page != RunPage.Board) throw new System.Exception($"Missing stop {stage}.");
        Canvas.ForceUpdateCanvases();
        for (int i = 0; i < 3; i++)
        {
            var item = GameObject.Find("buy" + i).GetComponent<Button>();
            var labels = item.GetComponentsInChildren<TMPro.TMP_Text>();
            var cost = run.Owned(i) ? "EQUIPPED" : $"{BountyRun.Price(i)} CR";
            if (!labels.Select(t => t.text).SequenceEqual(new[] { BountyRun.Gear(i), BountyRun.Benefit(i), cost }) ||
                labels.Any(t => t.preferredWidth > t.rectTransform.rect.width + 1) ||
                item.IsInteractable() != (!run.Owned(i) && run.Credits >= BountyRun.Price(i)))
                throw new System.Exception($"Incorrect upgrade preview or availability for {BountyRun.Gear(i)} at stop {stage}.");
        }
        if (stage == 2) Click("buy0");
        if (stage == 3) Click("buy1");
        Click("fixedPay");
        SkipRide();
        if ((GameObject.Find("Rims") != null) != (stage == 1))
            throw new System.Exception("Daylight ledges visible at the wrong stop.");
        dust.GetPropertyBlock(weather);
        var air = weather.GetVector("_Weather");
        if (air.y != (stage == 1 ? 1 : 0) || dust.enabled != (stage == 1 || air.z > 0))
            throw new System.Exception("Canyon weather at the wrong stop.");
        if (GameObject.Find("Winding house exhaust").GetComponent<ParticleSystem>().isPlaying != (stage == 2))
            throw new System.Exception("Mine exhaust active at the wrong stop.");
        if (duel.Rules.Player.Kit != run.Kit || duel.Rules.Bot.Kit != Equipment.None || duel.Paused ||
            duel.Bot.GetComponentsInChildren<HitZone>().Length != 14)
            throw new System.Exception("Unexpected equipment, rig or pause at " + run.Rival);
        while (run.Page == RunPage.Fight && run.Rounds < 60) PlayRound(false);
    }
    if (run.Page != RunPage.Victory || run.Credits != 300 || run.Wins != 6 || run.Hits > run.Shots)
        throw new System.Exception("Expected a complete run with two purchases.");
    SkipRide();
    if (PlayerPrefs.GetInt(key) != run.Best) throw new System.Exception("Best score was not saved.");
    Click("replay");
    Click("fixedPay");
    SkipRide();
    while (duel.Run.Page == RunPage.Fight && duel.Run.Rounds < 12) PlayRound(true);
    if (duel.Run.Page != RunPage.Result || duel.Run.Cleared || duel.Run.Credits != 0 || duel.Run.Kit != Equipment.None)
        throw new System.Exception("Idle replay did not end cleanly.");
    Click("back");
    if (duel.Run != null || !duel.Choosing || duel.tuning != original || duel.Rules.Player.Kit != Equipment.None ||
        GameObject.Find("Bounty route") || !GameObject.Find("Rims"))
        throw new System.Exception("Standalone loadout was not restored.");
    return $"PASS: {run.Rounds} rounds, {run.Hits}/{run.Shots} hits, {run.Seconds:0.0} seconds";
}
finally
{
    if (duel.Run != null) exit();
    sound.Stop();
    sound.mute = muted;
    if (best < 0) PlayerPrefs.DeleteKey(key);
    else PlayerPrefs.SetInt(key, best);
    PlayerPrefs.Save();
    Random.state = saved;
}
