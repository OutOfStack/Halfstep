// Scripted duel harness: plays seeded rounds against the bot and prints one line per strategy.
// Run it in Play mode against the open SampleScene (the scene's own settings are used):
//   unity command editor.playmode start --wait
//   unity command script eval --file tools/duel-harness.cs --timeout 300
//   unity command editor.playmode stop --wait
// Seeds 1701–1750 reproduce the numbers in docs/proposals.md. Each round stops at 20 s after the countdown.
// To test a setting without saving it, fill in an override below; the scene's value is restored afterwards.
// P13: set firstTo to 2 or 3 for 50 matches per strategy. Set matchesPerSession to 1 to reset learning each match.
// P16: set stimHealth to 0 to reproduce the pre-injector baseline for both fighters.
// P30: set rapidFire to false to turn off the bot's response to rapid fire.
// R cycles pistol, revolver, shotgun and rotation. T switches between stim and Quick Hands.
using Halfstep;

float? commitTime = null, dodgeTime = null, leanTime = null, leanDistance = null, duckChance = null, guessChance = null;
Vector2? reaction = null;
int? readAfter = null;
int? firstTo = null;
int? stimHealth = null;
int matchesPerSession = 50;
bool rapidFire = true;
bool easy = false;

if (!Application.isPlaying) return "Enter Play mode first.";
var session = new DuelSession(easy);
var duel = session.Duel;
var t = duel.tuning;
var audio = duel.GetComponent<AudioSource>();
float savedShotgun = t.shotgunCommitTime;
var saved = (t.commitTime, t.revolverCommitTime, t.dodgeTime, t.leanTime, duel.leanDistance, duel.duckChance, duel.guessChance, duel.reaction, duel.readAfter, duel.rapidFireIntervals, t.roundsToWin, t.stimHealth);
try
{
    t.stimHealth = stimHealth ?? t.stimHealth;
    t.roundsToWin = firstTo ?? t.roundsToWin;
    if (t.Gun == Weapon.Shotgun) t.shotgunCommitTime = commitTime ?? t.shotgunCommitTime;
    else if (t.Gun == Weapon.Revolver) t.revolverCommitTime = commitTime ?? t.revolverCommitTime;
    else t.commitTime = commitTime ?? t.commitTime;
    t.dodgeTime = dodgeTime ?? t.dodgeTime;
    t.leanTime = leanTime ?? t.leanTime;
    duel.leanDistance = leanDistance ?? duel.leanDistance;
    duel.duckChance = duckChance ?? duel.duckChance;
    duel.guessChance = guessChance ?? duel.guessChance;
    duel.reaction = reaction ?? duel.reaction;
    duel.readAfter = readAfter ?? duel.readAfter;
    if (!rapidFire) duel.rapidFireIntervals = Vector2.zero;

    float dt = Time.fixedDeltaTime;
    int ticks = Mathf.RoundToInt((t.countdown + 20) / dt);

    // The Editor compiles the strategy table in Assets/Editor/DuelStrategies.cs.
    var report = new System.Text.StringBuilder();
    if (easy) report.AppendLine("Easy bots (guess percentage below is the base chance before difficulty scaling)");
    string skill = t.QuickHands ? $"Quick Hands {t.quickHandsTime * 1000:0} ms" : $"stim {t.stimHealth} HP";
    report.AppendLine($"{t.footwork}, shields {t.shields}, center to edge {t.strafeTime * 1000:0} ms, {skill}");
    string load = t.Capacity > 0 ? $", {t.Capacity} rounds, reload {t.ReloadTime * 1000:0} ms" : "";
    report.AppendLine(t.RotateWeapons ? "Rotation (starts with pistol)" :
        $"{t.Gun}, recovery {t.ActiveRecoveryTime * 1000:0} ms{load}");
    report.AppendLine($"commit {t.ActiveCommitTime * 1000:0} ms, duck/step {t.dodgeTime * 1000:0} ms, lean {t.leanTime * 1000:0} ms, " +
        $"distance {duel.leanDistance} m, " +
        $"bot reaction {duel.reaction.x * 1000:0}-{duel.reaction.y * 1000:0} ms, guess {duel.guessChance:P0}, duck {t.BotDuckChance(duel.duckChance):P0}, " +
        $"readAfter {duel.readAfter}, rapid-fire response {(duel.rapidFireIntervals == Vector2.zero ? "off" : "on")}");
    if (firstTo.HasValue)
    {
        report.AppendLine($"First to {t.roundsToWin}, matches per session: {matchesPerSession}");
        report.AppendLine("strategy | match wins/50 | unfinished | deciders | round wins/played | mean completed match incl. countdowns");
    }
    else report.AppendLine("strategy | wins/50 | unfinished | player hits/shots | hits taken/rival shots | mean round");
    var strategies = DuelStrategies.All.ToList();
    if (firstTo.HasValue) strategies.Add(("chest, varied + re-aim", "vary", new[] { -1, 1, 2 }, 0, .55f));
    foreach (var s in strategies)
    {
        int wins = 0, open = 0, shots = 0, hits = 0, taken = 0, rivalShots = 0;
        int deciders = 0, roundWins = 0, rounds = 0;
        float time = 0;
        var rules = duel.Rules;
        for (int sample = 0; sample < 50; sample++)
        {
            if (sample % Math.Max(1, matchesPerSession) == 0) duel.ForgetPlayer();
            // Reserve a seed range per match so both match lengths start with the same rounds.
            int seed = 1701 + (firstTo.HasValue ? 100 * sample : sample);
            int round = 0;
            do
            {
                UnityEngine.Random.InitState(seed + round);
                if (round == 0) duel.Restart();
                else duel.NextRound();
                PlayRound(seed + round);
                if (audio.isPlaying) throw new System.Exception("Muted duel queued audio.");
                if (!rules.Finished) break;
                rounds++;
                if (rules.Player.HP > rules.Bot.HP) roundWins++;
                round++;
            } while (firstTo.HasValue && !rules.MatchFinished && round < 2 * rules.WinsRequired + 3); // Allow four drawn rounds.

            if (!rules.Finished || (firstTo.HasValue && !rules.MatchFinished))
            {
                open++;
                if (firstTo.HasValue) continue;
            }
            else if (rules.Player.HP > rules.Bot.HP) wins++;
            if (Math.Min(rules.PlayerWins, rules.BotWins) == rules.WinsRequired - 1) deciders++;
            time += firstTo.HasValue ? duel.MatchTime : duel.RoundTime;
        }
        if (firstTo.HasValue)
            report.AppendLine($"{s.name} | {wins} | {open} | {deciders} | {roundWins}/{rounds} | {(open == 50 ? "n/a" : $"{time / (50 - open):0.00} s")}");
        else
            report.AppendLine($"{s.name} | {wins} | {open} | {hits}/{shots} | {taken}/{rivalShots} | {time / 50:0.00} s");

        void PlayRound(int seed)
        {
            var choices = new System.Random(seed);
            var eye = duel.Player.Eye.position;
            var aim = (new Vector3(eye.x + s.x, eye.y - s.drop, duel.Bot.transform.position.z) - eye).normalized;
            float now = 0, fireAt = float.PositiveInfinity, dodgeAt = float.PositiveInfinity;
            int next = 0, move = 0, moveTicks = 0;
            for (int i = 0; i < ticks && !rules.Finished; i++, now += dt)
            {
                bool useSkill = duel.ShouldUseSkill(rules.Player, rules.Bot);
                bool fire = !useSkill && rules.Countdown <= 0 && rules.Player.Phase == Phase.Ready && (s.plan == "fire" || now >= fireAt);
                if (fire) fireAt = float.PositiveInfinity;
                int dodge = 0;
                if (now >= dodgeAt)
                {
                    dodge = s.dodges[s.plan == "vary" ? choices.Next(s.dodges.Length) : next++ % s.dodges.Length];
                    if (t.footwork == Footwork.Strafe && dodge != 2)
                    {
                        move = dodge;
                        moveTicks = Mathf.RoundToInt(t.strafeTime / dt);
                        dodge = 0;
                    }
                    dodgeAt = float.PositiveInfinity;
                }
                var rivalPhase = rules.Bot.Phase;
                if (s.plan is "track" or "vary")
                    aim = new Vector3(duel.Bot.transform.position.x - duel.Player.transform.position.x,
                        -s.drop, duel.Bot.transform.position.z - eye.z).normalized;
                session.Step(new Command
                {
                    Aim = new System.Numerics.Vector3(aim.x, aim.y, aim.z),
                    Fire = fire,
                    UseSkill = useSkill,
                    Dodge = dodge,
                    Move = moveTicks > 0 ? move : 0
                });
                if (moveTicks > 0) moveTicks--;
                if (rules.Player.Fired) { shots++; if (rules.Player.Hit is not (Part.Miss or Part.Shield)) hits++; }
                if (rules.Bot.Fired) { rivalShots++; fireAt = now + .48f; if (rules.Bot.Hit is not (Part.Miss or Part.Shield)) taken++; }
                if (s.dodges != null && rules.Bot.Phase == Phase.Commit && rivalPhase != Phase.Commit) dodgeAt = now + .2f;
            }
        }
    }

    return report.ToString();
}
finally
{
    t.shotgunCommitTime = savedShotgun;
    (t.commitTime, t.revolverCommitTime, t.dodgeTime, t.leanTime, duel.leanDistance, duel.duckChance, duel.guessChance, duel.reaction, duel.readAfter, duel.rapidFireIntervals, t.roundsToWin, t.stimHealth) = saved;
    session.Dispose();
}
