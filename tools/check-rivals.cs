// Run in a fresh muted SampleScene loadout. Checks both styles against an idle player.
using Halfstep;
using System.Linq;
using UnityEngine;

if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute)
    throw new System.InvalidOperationException("Enter muted Play mode.");
var session = new DuelSession();
var duel = session.Duel;
var select = DuelSession.Method<System.Action<bool>>(duel, "SelectRival");
var t = duel.tuning;
var saved = (duel.Sable, t.Gun, t.RotateWeapons);
try
{
    if (t.footwork != Footwork.Strafe) throw new System.Exception("Use free movement.");
    t.RotateWeapons = false;
    var jack = duel.Bot;
    foreach (bool sable in new[] { false, true, false })
    {
        select(sable);
        if (duel.Sable != sable || duel.Bot.GetComponentsInChildren<HitZone>().Length != 14 ||
            Object.FindObjectsByType<DuelFighter>().Length != 2)
            throw new System.Exception("Expected one rival with 13 body zones and a shield.");
        if (!sable && !saved.Sable && duel.Bot != jack) throw new System.Exception("Jack was replaced.");
        foreach (var gun in System.Enum.GetValues<Weapon>())
        {
            t.Gun = gun;
            for (int seed = 1701; seed <= 1750; seed++)
            {
                Random.InitState(seed);
                session.StartRound();
                var b = duel.Rules.Bot;
                float locked = 0;
                for (int i = 0; i < 120 && !b.Fired; i++)
                {
                    session.Step(default);
                    if (b.Entered(Phase.Commit)) locked = b.Step;
                }
                if (!b.Fired || b.Hit == Part.Miss || locked != b.Step || sable != (locked != 0))
                    throw new System.Exception($"Unexpected opening. Sable={sable}, {gun}, seed {seed}, {locked} to {b.Step}, {b.Hit}.");
            }
        }
    }
}
finally
{
    select(saved.Sable);
    t.Gun = saved.Gun;
    t.RotateWeapons = saved.RotateWeapons;
    session.Dispose();
}
return "PASS";
