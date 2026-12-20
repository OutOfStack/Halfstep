// Scripted duel harness: plays seeded rounds against the bot and prints one line per strategy.
// Run it in Play mode against the open SampleScene (the scene's own settings are used):
//   unity command editor.playmode start --wait
//   unity command script eval --file tools/duel-harness.cs --timeout 300
//   unity command editor.playmode stop --wait
// Seeds 1701–1750 reproduce the numbers in docs/proposals.md. Each round stops at 20 s after the countdown.
// To test a setting without saving it, fill in an override below; the scene's value is restored afterwards.
using System.Reflection;
using Halfstep;

float? commitTime = null, dodgeTime = null, leanDistance = null, duckChance = null, guessChance = null;
Vector2? reaction = null;
int? leanAfterHit = null, readAfter = null;

if (!Application.isPlaying) return "Enter Play mode first.";
var duel = UnityEngine.Object.FindAnyObjectByType<Duel>();
var t = duel.tuning;
var saved = (t.commitTime, t.dodgeTime, duel.leanDistance, duel.duckChance, duel.guessChance, duel.reaction, duel.leanAfterHit, duel.readAfter);
t.commitTime = commitTime ?? t.commitTime;
t.dodgeTime = dodgeTime ?? t.dodgeTime;
duel.leanDistance = leanDistance ?? duel.leanDistance;
duel.duckChance = duckChance ?? duel.duckChance;
duel.guessChance = guessChance ?? duel.guessChance;
duel.reaction = reaction ?? duel.reaction;
duel.leanAfterHit = leanAfterHit ?? duel.leanAfterHit;
duel.readAfter = readAfter ?? duel.readAfter;

var flags = BindingFlags.NonPublic | BindingFlags.Instance;
var input = typeof(Duel).GetField("input", flags);
var tick = typeof(Duel).GetMethod("FixedUpdate", flags).CreateDelegate<System.Action>(duel);
float dt = Time.fixedDeltaTime;
int ticks = Mathf.RoundToInt((t.countdown + 20) / dt);

// The Editor compiles the strategy table in Assets/Editor/DuelStrategies.cs.
var report = new System.Text.StringBuilder();
report.AppendLine($"commit {t.commitTime * 1000:0} ms, dodge {t.dodgeTime * 1000:0} ms, lean {duel.leanDistance} m, " +
    $"bot reaction {duel.reaction.x * 1000:0}-{duel.reaction.y * 1000:0} ms, guess {duel.guessChance:P0}, duck {duel.duckChance:P0}, " +
    $"leanAfterHit {duel.leanAfterHit}, readAfter {duel.readAfter}");
report.AppendLine("strategy | wins/50 | unfinished | player hits/shots | hits taken/rival shots | mean round");
foreach (var s in DuelStrategies.All)
{
    int wins = 0, open = 0, shots = 0, hits = 0, taken = 0, rivalShots = 0;
    float time = 0;
    for (int seed = 1701; seed <= 1750; seed++)
    {
        UnityEngine.Random.InitState(seed);
        duel.Restart();
        var rules = duel.Rules;
        var eye = duel.Player.Eye.position;
        var aim = (new Vector3(eye.x + s.x, eye.y - s.drop, duel.Bot.transform.position.z) - eye).normalized;
        float now = 0, fireAt = float.PositiveInfinity, dodgeAt = float.PositiveInfinity;
        int next = 0;
        for (int i = 0; i < ticks && !rules.Finished; i++, now += dt)
        {
            bool fire = rules.Countdown <= 0 && rules.Player.Phase == Phase.Ready && (s.plan == "fire" || now >= fireAt);
            if (fire) fireAt = float.PositiveInfinity;
            int dodge = 0;
            if (now >= dodgeAt)
            {
                dodge = s.dodges[next++ % s.dodges.Length];
                dodgeAt = float.PositiveInfinity;
            }
            var rivalPhase = rules.Bot.Phase;
            input.SetValue(duel, new Command { Aim = new System.Numerics.Vector3(aim.x, aim.y, aim.z), Fire = fire, Dodge = dodge });
            tick();
            if (rules.Player.Fired) { shots++; if (rules.Player.Hit != Part.Miss) hits++; }
            if (rules.Bot.Fired) { rivalShots++; fireAt = now + .48f; if (rules.Bot.Hit != Part.Miss) taken++; }
            if (s.dodges != null && rules.Bot.Phase == Phase.Commit && rivalPhase != Phase.Commit) dodgeAt = now + .2f;
        }
        if (!rules.Finished) open++;
        else if (rules.Player.HP > rules.Bot.HP) wins++;
        time += duel.RoundTime;
    }
    report.AppendLine($"{s.name} | {wins} | {open} | {hits}/{shots} | {taken}/{rivalShots} | {time / 50:0.00} s");
}

(t.commitTime, t.dodgeTime, duel.leanDistance, duel.duckChance, duel.guessChance, duel.reaction, duel.leanAfterHit, duel.readAfter) = saved;
duel.Restart();
return report.ToString();
