// P32. Run from the fresh, muted SampleScene loadout in Play mode.
// unity command script eval --file tools/shotgun-aim.cs --timeout 300
using Halfstep;
using UnityEngine;

var duel = Object.FindAnyObjectByType<Duel>();
if (!Application.isPlaying || !UnityEditor.EditorUtility.audioMasterMute || !duel || !duel.Choosing)
    throw new System.InvalidOperationException("Start a fresh muted SampleScene.");

var select = DuelSession.Method<System.Action<int>>(duel, "SelectOpponent");
var t = duel.tuning;
var saved = (duel.Sable, t.Gun, t.RotateWeapons, t.shotgunDuckCap, duel.reaction);
var report = new System.Text.StringBuilder("Rival / duck cap / reaction / aim drop | wins | hits | damage per blast\n");
var session = new DuelSession();

void Compare(int rival, float cap, float drop)
{
    int wins = 0, shots = 0, hits = 0, damage = 0;
    for (int i = 0; i < 100; i++)
    {
        if (i % 50 == 0) duel.ForgetPlayer();
        Random.InitState(4101 + i);
        duel.Restart();
        var rules = duel.Rules;
        var p = rules.Player;
        var b = rules.Bot;
        int step = 0, lastDuck = -1;
        for (int tick = 0; tick < 1151 && !rules.Finished; tick++)
        {
            if (rules.Countdown > 0)
            {
                session.Tick();
                continue;
            }
            // Same glint response as check-bounty, with no paid gear.
            var aim = (duel.Bot.Eye.position - Vector3.up * drop - duel.Player.Eye.position).normalized;
            if (b.Phase != Phase.Commit) step = 0;
            else if (b.CommitProgress(t) > .48f && step == 0) step = p.Step > 0 ? -1 : 1;
            int duck = 0;
            if (step != 0 && b.ShotsFired % 3 == 1)
            {
                if (lastDuck != b.ShotsFired) duck = 2;
                lastDuck = b.ShotsFired;
                step = 0;
            }
            bool fake = rival == 3 && !p.FeintUsed && b.CanGuard && p.Phase == Phase.Ready;
            session.Step(new Command
            {
                Aim = new(aim.x, aim.y, aim.z),
                Fire = p.Phase == Phase.Ready && !fake,
                Feint = fake,
                Move = step,
                Dodge = duck,
                UseSkill = duel.ShouldUseSkill(p, b)
            });
            if (!p.Fired) continue;
            shots++;
            if (p.ShotDamage > 0) hits++;
            damage += p.ShotDamage;
        }
        if (!rules.Finished) throw new System.Exception($"Round timed out on seed {4101 + i}.");
        if (p.HP > b.HP) wins++;
    }
    report.AppendLine($"{rival} / {cap} / {duel.reaction:F2} / {drop:F2} | {wins}/100 | {hits}/{shots} | {damage / (float)shots:F1}");
}

try
{
    if (t.footwork != Footwork.Strafe) throw new System.Exception("Use free movement.");
    t.Gun = Weapon.Shotgun;
    t.RotateWeapons = false;
    foreach (int rival in new[] { 1, 2, 3 })
    {
        select(rival);
        foreach (var (cap, reaction) in new[] { (1f, saved.reaction), (saved.shotgunDuckCap, saved.reaction), (saved.shotgunDuckCap, new Vector2(.16f, .24f)) })
        {
            t.shotgunDuckCap = cap;
            duel.reaction = reaction;
            foreach (float drop in new[] { .42f, .69f, .80f })
                Compare(rival, cap, drop);
        }
    }
    return report.ToString();
}
finally
{
    t.Gun = saved.Gun;
    t.RotateWeapons = saved.RotateWeapons;
    t.shotgunDuckCap = saved.shotgunDuckCap;
    duel.reaction = saved.reaction;
    select(saved.Sable ? 2 : 1);
    session.Dispose();
}
