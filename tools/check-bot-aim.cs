// Run in a fresh SampleScene Play session with unity command script eval --file tools/check-bot-aim.cs.
// Uses the current scene settings and resets the match. Checks an early duck during the rival's raise.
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
