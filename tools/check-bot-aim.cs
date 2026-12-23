// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-bot-aim.cs.
// Uses default free movement. Checks render timing, follow-up aim, early ducks and feints.
using UnityEngine;
using Halfstep;
using System.Reflection;
using System.Collections.Generic;

if (!Application.isPlaying) throw new System.InvalidOperationException("Enter Play mode first.");
var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
if (duel == null || duel.Rules == null) throw new System.InvalidOperationException("Open SampleScene and wait for the duel.");
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var step = typeof(Duel).GetMethod("FixedUpdate", flags).CreateDelegate<System.Action>(duel);
var blend = typeof(Duel).GetMethod("PoseBetweenTicks", flags).CreateDelegate<System.Action>(duel);
var stamp = typeof(Duel).GetField("snapTime", flags);
var input = typeof(Duel).GetField("input", flags);
var botShoot = typeof(Duel).GetField("botShoot", flags);
var botHeight = typeof(Duel).GetField("botHeight", flags);
var saved = UnityEngine.Random.state;
var rows = new List<string>();
var bot = duel.Rules.Bot;
var audio = duel.GetComponent<AudioSource>();
var wasMuted = audio.mute;
var reference = default(System.Numerics.Vector3);
var hit = Part.Miss;
bool same = true;
try
{
    audio.mute = true;
    audio.Stop();
    foreach (float phase in new[] { -1f, .05f, .50f, .95f })
    {
        UnityEngine.Random.InitState(1702);
        duel.ForgetPlayer(); // Each render timing must face the same bot, before it learns the duck.
        duel.Restart();
        duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
        botShoot.SetValue(duel, 0f);
        botHeight.SetValue(duel, 0f);
        for (int tick = 0; tick < 40; tick++)
        {
            input.SetValue(duel, new Command { Aim = System.Numerics.Vector3.UnitZ, Dodge = tick == 10 ? 2 : 0 });
            step();
            if (bot.Fired) break;
            if (phase < 0) continue;
            stamp.SetValue(duel, Time.time - Time.fixedDeltaTime * phase);
            blend();
        }
        if (!bot.Fired) throw new System.Exception("Invalid test. Bot did not fire.");
        if (audio.isPlaying) throw new System.Exception("Muted duel queued audio.");
        if (phase < 0) { reference = bot.Direction; hit = bot.Hit; }
        same &= reference == bot.Direction && hit == bot.Hit;
        string label = phase < 0 ? "ticks only" : phase.ToString("P0");
        rows.Add($"{label} | {bot.Direction} | {bot.Hit}");
    }

    // P23 changes only height before lock. P20 can still lead a step or predict a duck.
    var moves = (MoveRead)typeof(Duel).GetField("moves", flags).GetValue(duel);
    int lockTick = 0, fireTick = 0;
    foreach (var (scenario, lead, drop) in new[] {
        ("standing", 0f, 0f), ("early", 0f, .55f), ("lead", .3f, .55f),
        ("learned duck", 0f, .52f), ("late", 0f, 0f)
    })
    {
        duel.ForgetPlayer();
        duel.Restart();
        duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
        botShoot.SetValue(duel, 0f);
        botHeight.SetValue(duel, 0f);
        for (int i = 0; i <= duel.moveReadAfter; i++)
        {
            if (scenario == "lead") moves.Record(0, lead, false);
            if (scenario == "learned duck") moves.Record(0, 0, true);
        }
        int duckTick = scenario switch { "standing" => -1, "late" => lockTick + 1, _ => 6 };
        int tick = 0;
        while (bot.Phase != Phase.Commit && tick < 30)
        {
            input.SetValue(duel, new Command { Dodge = ++tick == duckTick ? 2 : 0 });
            step();
        }
        if (scenario == "standing") lockTick = tick;
        if (bot.Phase != Phase.Commit || tick != lockTick || Vector2.Distance(duel.RivalAim, new Vector2(lead, drop)) > .001f)
            throw new System.Exception($"Unexpected {scenario} lock at tick {tick}: {duel.RivalAim}");
        var locked = bot.Direction;
        while (!bot.Fired && tick < 60)
        {
            input.SetValue(duel, new Command { Dodge = ++tick == duckTick ? 2 : 0 });
            step();
        }
        if (scenario == "standing") fireTick = tick;
        if (!bot.Fired || tick != fireTick || bot.Direction != locked)
            throw new System.Exception($"Timing or aim changed after {scenario} lock.");
        rows.Add($"{scenario} | lead {lead} | drop {drop} | lock/fire ticks {lockTick}/{fireTick}");
    }

    // P25: two early strafes should draw a bluff, then a real third shot.
    duel.ForgetPlayer();
    duel.Restart();
    duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
    int shots = 0, bluffs = 0, locks = 0;
    for (int tick = 0; tick < 500 && shots < 3; tick++)
    {
        var prior = bot.Phase;
        input.SetValue(duel, new Command { Move = prior == Phase.Raise && shots < 2 ? (shots == 0 ? 1 : -1) : 0 });
        step();
        if (prior == Phase.Raise && bot.Phase == Phase.Commit) locks++;
        if (prior == Phase.Raise && bot.Phase == Phase.Feint)
        {
            if (shots != 2 || locks != 2 || bot.Fired) throw new System.Exception("Unexpected feint timing.");
            bluffs++;
        }
        if (bot.Fired) shots++;
    }
    if (shots != 3 || locks != 3 || bluffs != 1 || !bot.FeintUsed)
        throw new System.Exception($"Expected one bluff between shots two and three. Got {shots} shots, {locks} locks, {bluffs} bluffs.");
    rows.Add("Two early strafes | one feint | three real locks and shots");

    // A lean held since before the raise isn't a defense. Releasing it during the raise is.
    foreach (bool release in new[] { false, true })
    {
        duel.ForgetPlayer();
        duel.Restart();
        duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
        int fired = 0;
        for (int tick = 0; tick < 500 && fired < 3 && !bot.FeintUsed; tick++)
        {
            input.SetValue(duel, new Command { Lean = release && bot.Phase == Phase.Raise ? 0 : 1 });
            step();
            if (bot.Fired) fired++;
        }
        if (bot.FeintUsed != release || fired != (release ? 2 : 3))
            throw new System.Exception($"Lean released={release}: feint {bot.FeintUsed} after {fired} shots.");
        rows.Add($"Lean {(release ? "released during the raise | feint after two shots" : "held | three shots, no feint")}");
    }

    // At 260 ms per step, one tick moves 7.7% and two move 15.4%. Only the latter clears 9%.
    foreach (var (ticks, duck) in new[] { (0, false), (1, false), (2, false), (-2, false), (0, true) })
    {
        int low = 0;
        for (int seed = 1701; seed <= 1764; seed++)
        {
            UnityEngine.Random.InitState(seed);
            duel.ForgetPlayer();
            duel.Restart();
            duel.Rules.Tick(duel.tuning.countdown + 1, default, default, null);
            botShoot.SetValue(duel, 0f);
            input.SetValue(duel, default(Command));
            for (int i = 0; i < 30 && bot.Phase != Phase.Commit; i++) step();
            if (bot.Phase != Phase.Commit) throw new System.Exception("Bot did not lock.");
            var locked = bot.Direction;
            for (int i = 0; i < 30 && !bot.Fired; i++)
            {
                input.SetValue(duel, new Command
                {
                    Move = i < System.Math.Abs(ticks) ? System.Math.Sign(ticks) : 0,
                    Dodge = duck && i == 0 ? 2 : 0
                });
                step();
            }
            if (!bot.Fired || bot.Direction != locked) throw new System.Exception("Committed aim changed.");
            if ((float)botHeight.GetValue(duel) == .55f) low++;
        }
        bool eligible = duck || System.Math.Abs(ticks) >= 2;
        string action = duck ? "Duck" : $"Strafe ticks {ticks}";
        if (eligible ? low is < 16 or > 48 : low != 0)
            throw new System.Exception($"Unexpected low aim count for {action}: {low}/64");
        rows.Add($"{action} | low follow-ups {low}/64");
    }
}
finally
{
    duel.ForgetPlayer();
    duel.Restart();
    audio.Stop();
    audio.mute = wasMuted;
    UnityEngine.Random.state = saved;
}
if (!same) throw new System.Exception("Bot aim changed with render timing.\n" + string.Join("\n", rows));
return "PASS\n" + string.Join("\n", rows);
