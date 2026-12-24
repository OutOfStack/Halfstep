// Muted first-to-three matches against the moving chest-aim script from P31.
// In SampleScene Play mode, run unity command script eval --file tools/weapon-matches.cs --timeout 300.
// R chooses the weapon or rotation. T chooses the skill. Both fighters get the same kit.
using Halfstep;
using UnityEngine;
using Aim = System.Numerics.Vector3;

const int matches = 200, firstSeed = 2392101;
if (!UnityEditor.EditorUtility.audioMasterMute) return "Mute the Game view before running scripted matches.";
var session = new DuelSession();
try
{
    var duel = session.Duel;
    var t = duel.tuning;
    var rules = duel.Rules;
    var player = rules.Player;
    var bot = rules.Bot;
    var audio = duel.GetComponent<AudioSource>();
    int wins = 0, unfinished = 0, rounds = 0, shots = 0, hits = 0, rivalShots = 0, taken = 0;
    int reloads = 0, rivalReloads = 0, skills = 0, rivalSkills = 0, blasts = 0, blastDamage = 0;
    float seconds = 0;
    for (int match = 0; match < matches; match++)
    {
        if (match % 5 == 0) duel.ForgetPlayer();
        for (int round = 0; round < 9; round++)
        {
            int seed = firstSeed + match * 100 + round;
            UnityEngine.Random.InitState(seed);
            if (round == 0) duel.Restart();
            else duel.NextRound();
            var noise = new System.Random(seed + 852731);
            var walk = new System.Random(seed + 137);
            int now = -1, turn = 0, side = 1, duck = walk.Next(25, 85);
            float x = 0, y = 0;
            for (int i = 0; i < 3200 && !rules.Finished; i++)
            {
                if (rules.Countdown > 0)
                {
                    session.Step(default);
                    continue;
                }
                now++;
                bool skill = duel.ShouldUseSkill(player, bot);
                bool fire = !skill && now % 10 == 0;
                if (fire && (player.Phase == Phase.Ready || player.CanQueueFire(t)))
                {
                    x = (float)(2 * noise.NextDouble() - 1) * .12f;
                    y = (float)(2 * noise.NextDouble() - 1) * .12f;
                }
                if (now >= turn)
                {
                    side = -side;
                    turn = now + walk.Next(14, 41);
                }
                bool dodging = now == duck;
                if (dodging) duck = now + walk.Next(50, 111);
                var delta = duel.Bot.transform.position - duel.Player.transform.position;
                session.Step(new Command
                {
                    Aim = Aim.Normalize(new Aim(delta.x + x, -.55f + y, delta.z)),
                    Fire = fire,
                    UseSkill = skill,
                    Dodge = dodging ? 2 : 0,
                    Move = side
                });
                if (player.Activated || player.Entered(Phase.Inject)) skills++;
                if (bot.Activated || bot.Entered(Phase.Inject)) rivalSkills++;
                if (player.Fired)
                {
                    shots++;
                    if (player.Phase == Phase.Reload) reloads++;
                    if (player.Hit is not (Part.Miss or Part.Shield)) hits++;
                    if (t.Gun == Weapon.Shotgun)
                    {
                        blastDamage += player.ShotDamage;
                        blasts++;
                    }
                }
                if (bot.Fired)
                {
                    rivalShots++;
                    if (bot.Phase == Phase.Reload) rivalReloads++;
                    if (bot.Hit is not (Part.Miss or Part.Shield)) taken++;
                }
            }
            if (audio.isPlaying) throw new System.Exception("Muted duel queued audio.");
            rounds++;
            seconds += rules.RoundTime;
            if (!rules.Finished || rules.MatchFinished) break;
        }
        if (!rules.MatchFinished) unfinished++;
        else if (rules.PlayerWins > rules.BotWins) wins++;
    }
    string gun = t.RotateWeapons ? "Rotation" : t.Gun.ToString();
    string scatter = blasts > 0 ? $", {blastDamage / (float)blasts:F2} damage per blast before HP cap" : "";
    return $"{gun}, {(t.QuickHands ? "Quick Hands" : "stim")}, {wins}/{matches} wins, {unfinished} unfinished, " +
        $"{rounds} rounds averaging {seconds / rounds:F2} s, hits {hits}/{shots} vs {taken}/{rivalShots}, " +
        $"reloads {reloads} vs {rivalReloads}, skills {skills} vs {rivalSkills}{scatter}";
}
finally
{
    session.Dispose();
}
