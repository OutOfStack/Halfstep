// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-bot-aim.cs.
// Uses default free movement. Checks render timing, follow-up aim, early ducks and feints.
using UnityEngine;
using Halfstep;
using System.Collections.Generic;

var session = new DuelSession();
var duel = session.Duel;
var blend = DuelSession.Method<System.Action>(duel, "PoseBetweenTicks");
var stamp = DuelSession.Field("snapTime");
var botShoot = DuelSession.Field("botShoot");
var botHeight = DuelSession.Field("botHeight");
var rows = new List<string>();
var bot = duel.Rules.Bot;
var audio = duel.GetComponent<AudioSource>();
var reference = default(System.Numerics.Vector3);
var hit = Part.Miss;
bool same = true;
try
{
    foreach (float phase in new[] { -1f, .05f, .50f, .95f })
    {
        UnityEngine.Random.InitState(1702);
        session.StartRound(); // Each render timing must face the same bot, before it learns the duck.
        botShoot.SetValue(duel, 0f);
        botHeight.SetValue(duel, 0f);
        for (int tick = 0; tick < 40; tick++)
        {
            session.Step(new Command { Aim = System.Numerics.Vector3.UnitZ, Dodge = tick == 10 ? 2 : 0 });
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
    var moves = (MoveRead)DuelSession.Field("moves").GetValue(duel);
    int lockTick = 0, fireTick = 0;
    foreach (var (scenario, lead, drop) in new[] {
        ("standing", 0f, 0f), ("early", 0f, duel.lowAimDrop), ("lead", .3f, duel.lowAimDrop),
        ("learned duck", 0f, duel.duckDistance), ("late", 0f, 0f)
    })
    {
        session.StartRound();
        botShoot.SetValue(duel, 0f);
        botHeight.SetValue(duel, 0f);
        for (int i = 0; i <= duel.moveReadAfter; i++)
        {
            if (scenario == "lead") moves.Record(0, lead, false);
            if (scenario == "learned duck") moves.Record(0, 0, true);
        }
        int duckTick = scenario switch { "standing" => -1, "late" => lockTick + 1, _ => lockTick / 2 };
        int tick = 0;
        while (bot.Phase != Phase.Commit && tick < 30)
        {
            session.Step(new Command { Dodge = ++tick == duckTick ? 2 : 0 });
        }
        if (scenario == "standing") lockTick = tick;
        if (bot.Phase != Phase.Commit || tick != lockTick || Vector2.Distance(duel.RivalAim, new Vector2(lead, drop)) > .001f)
            throw new System.Exception($"Unexpected {scenario} lock at tick {tick}: {duel.RivalAim}");
        var locked = bot.Direction;
        while (!bot.Fired && tick < 60)
        {
            session.Step(new Command { Dodge = ++tick == duckTick ? 2 : 0 });
        }
        if (scenario == "standing") fireTick = tick;
        if (!bot.Fired || tick != fireTick || bot.Direction != locked)
            throw new System.Exception($"Timing or aim changed after {scenario} lock.");
        rows.Add($"{scenario} | lead {lead} | drop {drop} | lock/fire ticks {lockTick}/{fireTick}");
    }

    // P25: two early strafes should draw a bluff, then a real third shot.
    session.StartRound();
    int shots = 0, bluffs = 0, locks = 0;
    for (int tick = 0; tick < 500 && shots < 3; tick++)
    {
        var prior = bot.Phase;
        session.Step(new Command { Move = prior == Phase.Raise && shots < 2 ? (shots == 0 ? 1 : -1) : 0 });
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

    // A fake only spends the guard plan if the bot actually lifts its shield.
    var guardNext = DuelSession.Field("guardNext");
    foreach (var (busy, cancel) in new[] { (false, false), (false, true), (true, false) })
    {
        session.StartRound();
        botShoot.SetValue(duel, busy ? 0f : float.PositiveInfinity);
        guardNext.SetValue(duel, true);
        var player = duel.Rules.Player;
        for (int tick = 0; tick < 30 && player.Phase != Phase.Feint; tick++)
        {
            session.Step(new Command { Fire = cancel && tick == 0, Feint = tick == (cancel ? 1 : 0) });
        }
        if (player.Phase != Phase.Feint || (bot.Guard > 0) == busy || (bool)guardNext.GetValue(duel) != busy)
            throw new System.Exception($"Wrong guard plan after fake. Busy={busy}, cancel={cancel}");
        for (int tick = 0; tick < 30 && player.Phase == Phase.Feint; tick++) session.Tick();
        if (player.Phase != Phase.Ready || !bot.CanGuard || bot.Guard != 0)
            throw new System.Exception("Fake changed shield availability.");
        session.Step(new Command { Fire = true });
        session.Tick();
        if (player.Phase != Phase.Raise || (bot.Guard > 0) != busy)
            throw new System.Exception($"Wrong follow-up guard. Busy={busy}, cancel={cancel}");
        rows.Add($"Fake (cancel={cancel}) | busy={busy} | follow-up guard={bot.Guard > 0}");
    }

    // A lean held since before the raise isn't a defense. Releasing it during the raise is.
    foreach (bool release in new[] { false, true })
    {
        session.StartRound();
        int fired = 0;
        for (int tick = 0; tick < 500 && fired < 3 && !bot.FeintUsed; tick++)
        {
            session.Step(new Command { Lean = release && bot.Phase == Phase.Raise ? 0 : 1 });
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
            session.StartRound();
            botShoot.SetValue(duel, 0f);
            for (int i = 0; i < 30 && bot.Phase != Phase.Commit; i++) session.Step(default);
            if (bot.Phase != Phase.Commit) throw new System.Exception("Bot did not lock.");
            var locked = bot.Direction;
            for (int i = 0; i < 30 && !bot.Fired; i++)
            {
                session.Step(new Command
                {
                    Move = i < System.Math.Abs(ticks) ? System.Math.Sign(ticks) : 0,
                    Dodge = duck && i == 0 ? 2 : 0
                });
            }
            if (!bot.Fired || bot.Direction != locked) throw new System.Exception("Committed aim changed.");
            if ((float)botHeight.GetValue(duel) == duel.lowAimDrop) low++;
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
    session.Dispose();
}
if (!same) throw new System.Exception("Bot aim changed with render timing.\n" + string.Join("\n", rows));
return "PASS\n" + string.Join("\n", rows);
