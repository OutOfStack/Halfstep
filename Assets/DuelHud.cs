using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

public sealed class DuelHud : MonoBehaviour
{
    [SerializeField] Text playerStatus, botStatus, notice, prompt, weapon, dealt, taken;
    [SerializeField] RectTransform playerHealth, botHealth;
    [SerializeField] GameObject reticle, shade;
    [Tooltip("P01: show an amber marker where the committed shot will go.")]
    [SerializeField] bool shotMarker = true;
    Duel duel;
    RectTransform marker, lockPoint, shiftLine, track, playerMark, feetMark, aimMark;
    Text position, warning, modes, shield, score, playerStim, botStim, ammo;
    int lastAmmo = -1;
    const int RowsPerPage = 9;
    RectTransform history;
    Text pages, times, actors, actions, changes;
    int page;
    Vector2 noticeHome;
    float dealtUntil, takenUntil, edgeUntil;
    int previousPlayer = -1, previousBot = -1;

    internal void SetVisible(bool visible)
    {
        enabled = visible;
        weapon.transform.parent.gameObject.SetActive(visible);
    }

    void Awake()
    {
        duel = GetComponent<Duel>();
        position = Label("Footwork", new Vector2(.5f, 0), 83);
        track = Bar("Movement range", weapon.transform.parent, 240, 5, new Color(.38f, .47f, .54f));
        track.anchorMin = track.anchorMax = new Vector2(.5f, 0);
        track.anchoredPosition = new Vector2(0, 83);
        Mark(Bar("Left edge", track, 3, 12, playerStatus.color), -1, 0);
        Mark(Bar("Right edge", track, 3, 12, playerStatus.color), 1, 0);
        playerMark = Bar("You", track, 10, 17, playerStatus.color);
        feetMark = Bar("Foot position", track, 16, 4, playerStatus.color);
        aimMark = Bar("Rival target", track, 22, 6, botStatus.color);
        score = Label("Match score", new Vector2(.5f, 1), -40);
        score.supportRichText = true;
        playerStim = StimLabel("Your stim", playerStatus, true);
        botStim = StimLabel("Rival stim", botStatus, false);
        warning = Label("Rival aim", new Vector2(.5f, 1), -82);
        warning.fontSize = 23;
        modes = Label("Playtest modes", new Vector2(.5f, 0), 27);
        shield = Label("Guard state", new Vector2(0, 0), 46);
        shield.rectTransform.sizeDelta = new Vector2(310, 36);
        shield.rectTransform.anchoredPosition = new Vector2(193, 46);
        shield.alignment = TextAnchor.MiddleLeft;
        ammo = Label("Rounds left", Vector2.right, 46);
        ammo.text = "";
        ammo.rectTransform.anchoredPosition = new Vector2(-193, 46);
        ammo.rectTransform.sizeDelta = new Vector2(310, 36);
        ammo.alignment = TextAnchor.MiddleRight;
        marker = (RectTransform)Instantiate(reticle, reticle.transform.parent).transform;
        marker.name = "Shot marker";
        foreach (var mark in marker.GetComponentsInChildren<Graphic>())
            mark.color = new Color(1, .67f, .23f);
        lockPoint = Bar("Aim at lock", marker.parent, 11, 11, new Color(1, .77f, .4f, .85f));
        lockPoint.localRotation = Quaternion.Euler(0, 0, 45);
        Bar("Inset", lockPoint, 6, 6, new Color(.15f, .1f, .05f, .9f));
        shiftLine = Bar("Shot shift", marker.parent, 0, 2, new Color(1, .77f, .4f, .65f));
        noticeHome = notice.rectTransform.anchoredPosition;
        history = Bar("Round history", weapon.transform.parent, 510, 0, new Color(.035f, .055f, .09f, .94f));
        history.pivot = new Vector2(.5f, 1);
        history.anchoredPosition = new Vector2(0, 128);
        HistoryLabel("Title", 24, 12, 210).text = "ROUND LOG";
        pages = HistoryLabel("Pages", 258, 12, 228, TextAnchor.UpperRight);
        pages.color = botStatus.color;
        var line = Bar("Divider", history, 462, 1, new Color(.38f, .47f, .54f));
        line.anchorMin = line.anchorMax = new Vector2(.5f, 1);
        line.anchoredPosition = new Vector2(0, -43);
        times = HistoryLabel("Time", 24, 53, 98);
        times.color = new Color(.7f, .78f, .84f);
        actors = HistoryLabel("Fighter", 114, 53, 80);
        actions = HistoryLabel("Hit or heal", 206, 53, 182);
        changes = HistoryLabel("HP change", 390, 53, 96, TextAnchor.UpperRight);
    }

    Text HistoryLabel(string title, float x, float y, float width, TextAnchor alignment = TextAnchor.UpperLeft)
    {
        var label = Label(title, Vector2.up, 0);
        var rect = label.rectTransform;
        rect.SetParent(history, false);
        rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, RowsPerPage * 30);
        label.alignment = alignment;
        label.fontSize = 20;
        label.lineSpacing = 1.2f;
        return label;
    }

    internal void ChangePage(int delta)
    {
        var events = duel.Rules.History;
        int last = (events.Count - 1) / RowsPerPage;
        page = Mathf.Clamp(page + delta, 0, last);
        pages.text = last == 0 ? "" : $"[A]    {page + 1} / {last + 1}    [D]";
        times.text = actors.text = actions.text = changes.text = "";
        int start = page * RowsPerPage, end = Mathf.Min(start + RowsPerPage, events.Count);
        string amber = ColorUtility.ToHtmlStringRGB(botStatus.color);
        for (int i = start; i < end; i++)
        {
            var e = events[i];
            times.text += $"{e.Time:0.00} s\n";
            actors.text += e.Local ? "YOU\n" : $"<color=#{amber}>RIVAL</color>\n";
            if (e.Feint || e.QuickHands)
            {
                actions.text += e.Feint ? "FEINT\n" : "QUICK HANDS\n";
                changes.text += "-\n";
                continue;
            }
            actions.text += e.Pellets > 0 && e.Hit is Part first ? $"{e.Pellets}/{DuelRules.PelletCount}   {TargetName(first)}\n" : e.Hit switch
            {
                null => "STIM\n",
                Part.Miss => "MISSED\n",
                Part hit => $"HIT {TargetName(hit)}\n"
            };
            changes.text += e.HpChange > 0 ? $"<color=#79E8AF>+{e.HpChange} HP</color>\n" :
                e.HpChange == 0 ? "<color=#ADBBC9>0 DMG</color>\n" : $"{-e.HpChange} DMG\n";
        }
        history.sizeDelta = new Vector2(history.sizeDelta.x, 50 + times.preferredHeight);
    }

    Text StimLabel(string title, Text status, bool local)
    {
        var text = Label(title, new Vector2(local ? 0 : 1, 1), -48);
        text.rectTransform.sizeDelta = new Vector2(158, 36);
        text.rectTransform.anchoredPosition = new Vector2(local ? 219 : -219, -48);
        text.alignment = local ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
        text.color = status.color;
        text.fontSize = 17;
        return text;
    }

    static RectTransform Bar(string title, Transform parent, float width, float height, Color color)
    {
        var image = new GameObject(title, typeof(UnityEngine.UI.Image)).GetComponent<UnityEngine.UI.Image>();
        image.transform.SetParent(parent, false);
        image.raycastTarget = false;
        image.color = color;
        image.rectTransform.sizeDelta = new Vector2(width, height);
        return image.rectTransform;
    }

    void Mark(RectTransform mark, float offset, float y) =>
        mark.anchoredPosition = new Vector2(Mathf.Clamp(offset, -1, 1) * track.rect.width * .5f, y);

    Text Label(string title, Vector2 anchor, float y)
    {
        var text = Instantiate(weapon, weapon.transform.parent);
        text.name = title;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = anchor;
        text.rectTransform.anchoredPosition = new Vector2(0, y);
        text.rectTransform.sizeDelta = new Vector2(680, 36);
        text.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -2);
        return text;
    }

    public void Edge() => edgeUntil = Time.time + .45f;

    public void ResetFeedback()
    {
        history.gameObject.SetActive(false);
        page = 0;
        notice.rectTransform.anchoredPosition = noticeHome;
        dealt.text = taken.text = "";
        previousPlayer = previousBot = -1;
        edgeUntil = 0;
    }

    static string TargetName(Part hit) => hit switch
    {
        Part.GunArm => "GUN ARM",
        Part.GuardArm => "GUARD ARM",
        _ => hit.ToString().ToUpperInvariant()
    };

    // dodged: the shot missed because the target moved, not because it was aimed wide (P06).
    public void Result(bool local, Part hit, bool dodged, int pellets)
    {
        string target = pellets > 0 ? $"{pellets}/{DuelRules.PelletCount} PELLETS" : TargetName(hit);
        if (local)
        {
            dealt.text = hit == Part.Shield ? "THEY BLOCKED" :
                hit != Part.Miss ? "HIT   /   " + target : dodged ? "THEY DODGED" : "MISSED";
            dealtUntil = Time.time + .7f;
        }
        else
        {
            taken.text = hit == Part.Shield ? "BLOCKED" :
                hit != Part.Miss ? "HIT   /   " + target : dodged ? "DODGED" : "THEY MISSED";
            takenUntil = Time.time + .7f;
        }
    }

    void ShowShot(bool pending)
    {
        marker.gameObject.SetActive(pending);
        bool shifted = false;
        if (pending)
        {
            var view = duel.view;
            marker.anchorMin = marker.anchorMax =
                view.WorldToViewportPoint(view.transform.position + duel.Rules.Player.Direction.ToUnity());
            lockPoint.anchorMin = lockPoint.anchorMax = view.WorldToViewportPoint(duel.PlayerAimAtLock);
            Vector2 delta = marker.localPosition - lockPoint.localPosition;
            // Leave room for the diamond and crosshair at either end.
            float length = delta.magnitude - 24;
            shifted = length > 0;
            if (shifted)
            {
                shiftLine.localPosition = lockPoint.localPosition + (Vector3)(delta.normalized * (8 + length / 2));
                shiftLine.sizeDelta = new Vector2(length, 2);
                shiftLine.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            }
        }
        lockPoint.gameObject.SetActive(shifted);
        shiftLine.gameObject.SetActive(shifted);
    }

    void LateUpdate()
    {
        var rules = duel.Rules;
        int hp = rules.Player.HP, enemy = rules.Bot.HP;
        bool healthChanged = hp != previousPlayer || enemy != previousBot;
        if (healthChanged)
        {
            playerStatus.text = $"YOU     {hp}";
            botStatus.text = $"{enemy}     RIVAL";
            score.text = $"<size=26>{rules.PlayerWins}</size>      FIRST TO {rules.WinsRequired}      " +
                $"<color=#{ColorUtility.ToHtmlStringRGB(botStatus.color)}><size=26>{rules.BotWins}</size></color>";
            playerHealth.sizeDelta = new Vector2(260f * hp / duel.tuning.hp, 8);
            botHealth.sizeDelta = new Vector2(260f * enemy / duel.tuning.hp, 8);
            previousPlayer = hp;
            previousBot = enemy;
        }
        if (Time.time > takenUntil) taken.text = "";
        if (Time.time > dealtUntil) dealt.text = "";
        bool overlay = rules.Finished || duel.Paused;
        bool hints = overlay || rules.Countdown > 0;
        var footwork = duel.tuning.footwork;
        bool free = footwork == Footwork.Strafe;
        string mode = free ? "FREE MOVE" : footwork == Footwork.Steps ? "STEPS" : "LEANS";
        var p = rules.Player;
        bool quick = duel.tuning.QuickHands;
        playerStim.text = quick ? p.Hastened ? "QUICK HANDS" : p.SkillUsed ? "QUICK  0" : "[E]  QUICK  1"
            : p.Phase == Phase.Inject ? "INJECTING" : p.SkillUsed ? "STIM  0" : "[E]  STIM  1";
        botStim.text = quick ? rules.Bot.Hastened ? "QUICK HANDS" : rules.Bot.SkillUsed ? "QUICK  0" : "QUICK  1"
            : rules.Bot.Phase == Phase.Inject ? "INJECTING" : rules.Bot.SkillUsed ? "STIM  0" : "STIM  1";
        bool shields = duel.tuning.shields;
        string gun = duel.tuning.Gun switch { Weapon.Revolver => "REVOLVER", Weapon.Shotgun => "SHOTGUN", _ => "PISTOL" };
        int rounds = duel.tuning.Capacity > 0 && !hints ? p.RoundsLeft : -1;
        if (lastAmmo != rounds)
        {
            lastAmmo = rounds;
            ammo.text = rounds < 0 ? "" : $"{gun}    {rounds} / {duel.tuning.Capacity}";
            ammo.color = rounds <= 1 ? botStatus.color : playerStatus.color;
        }
        modes.text = hints ? $"[R] {(duel.tuning.RotateWeapons ? "ROTATE / " : "")}{gun}   [T] {(quick ? "QUICK HANDS" : "STIM")}   [F] {mode}   [G] SHIELD {(shields ? "ON" : "OFF")}" : "";
        shield.text = !shields || hints ? "" : p.Guard >= 1 ? "GUARD UP" :
            p.Guard > 0 ? "MOVING SHIELD" : p.GuardCooldown > 0 ? $"SHIELD    {p.GuardCooldown:0.0} s" :
            p.CanGuard ? "[RMB]  GUARD" : "GUARD BUSY";
        shield.color = p.Guard >= 1 ? botStatus.color : playerStatus.color;
        bool aiming = !hints && rules.Bot.Phase is Phase.Raise or Phase.Commit;
        track.gameObject.SetActive(free && !hints);
        if (free && !hints)
        {
            Mark(playerMark, p.HeadOffset, 0);
            feetMark.gameObject.SetActive(p.Lean != 0);
            Mark(feetMark, p.Step, -11);
            aimMark.gameObject.SetActive(aiming);
        }
        position.text = footwork != Footwork.Steps || hints ? "" : Time.time < edgeUntil ? "EDGE   /   STEP IN OR DUCK" :
            rules.Player.Lane switch
            {
                -1 => "[ LEFT ]      CENTER      RIGHT",
                1 => "LEFT      CENTER      [ RIGHT ]",
                _ => "LEFT      [ CENTER ]      RIGHT"
            };
        if (aiming)
        {
            var aim = duel.RivalAim;
            if (free) Mark(aimMark, aim.x, 15);
            string lane = aim.x < -.5f ? "LEFT" : aim.x > .5f ? "RIGHT" : "CENTER";
            // P19: no target height. Read it from the rival's pistol.
            warning.text = free ? "RIVAL AIM" : $"RIVAL AIM     {lane}";
            warning.color = rules.Bot.Phase == Phase.Commit ? botStatus.color : playerStatus.color;
        }
        else if (!overlay && rules.Bot.Phase == Phase.Feint)
        {
            warning.text = "RIVAL FEINT";
            warning.color = playerStatus.color;
        }
        else if (!overlay && rules.Bot.Phase == Phase.Reload)
        {
            warning.text = "RIVAL RELOADING";
            warning.color = playerStatus.color;
        }
        else if (!overlay && rules.Bot.Phase == Phase.Inject)
        {
            warning.text = "RIVAL HEALING";
            warning.color = botStatus.color;
        }
        else if (!overlay && rules.Countdown > 0 && Mathf.Max(rules.PlayerWins, rules.BotWins) == rules.WinsRequired - 1)
        {
            warning.text = rules.PlayerWins == rules.BotWins ? "DECIDING ROUND" : "MATCH POINT";
            warning.color = rules.BotWins > rules.PlayerWins ? botStatus.color : playerStatus.color;
        }
        else warning.text = "";
        // Keep the result and rematch input immediate, but let the final hit play behind them.
        shade.SetActive(overlay && !duel.ShowingFall);
        reticle.SetActive(!overlay);
        ShowShot(shotMarker && !overlay && rules.Player.Phase == Phase.Commit);
        if (rules.Finished)
        {
            if (healthChanged)
            {
                notice.rectTransform.anchoredPosition = new Vector2(0, 190);
                history.gameObject.SetActive(true);
                ChangePage(0);
                if (rules.MatchFinished)
                {
                    prompt.text = $"{duel.MatchTime:0.0} s    /    CLICK TO REMATCH    /    [L] LOADOUT";
                    notice.text = hp > 0 ? "MATCH WON" : "MATCH LOST";
                }
                else
                {
                    string action = hp == enemy ? "CLICK TO REPLAY ROUND" : "CLICK FOR NEXT ROUND";
                    prompt.text = $"{duel.RoundTime:0.0} s     /     {action}";
                    notice.text = hp == enemy ? "DRAW" : hp > 0 ? "ROUND WON" : "ROUND LOST";
                }
            }
            history.gameObject.SetActive(!duel.ShowingFall);
        }
        else if (duel.Paused)
        {
            notice.text = "PAUSED";
            prompt.text = "CLICK TO RESUME    /    [L] LOADOUT";
        }
        else
        {
            notice.text = "";
            string action = free ? "MOVE   Z/X (M4/5) LEAN" : footwork == Footwork.Steps ? "STEP" : "LEAN";
            prompt.text = rules.Countdown <= 0 ? "" :
                $"A/D {action}   S DUCK   LMB FIRE" + (shields ? "   RMB GUARD" : "");
        }
        weapon.text = hints ? "" : p.Guard > 0 ? "LOWER SHIELD TO FIRE" : p.FireQueued ? "SHOT QUEUED" : p.Phase switch
        {
            Phase.Ready when !p.CanDodge => "DODGE RECOVERING",
            Phase.Ready => p.FeintUsed ? "READY" : "READY     [Q]  FEINT",
            Phase.Raise => p.FeintUsed ? "RAISING" : "RAISING     [Q]  FEINT",
            Phase.Feint => "FEINT   /   LOWERING",
            Phase.Commit => "COMMITTED",
            Phase.Inject => "HEALING",
            Phase.Recover or Phase.Reload when p.CanQueueFire(duel.tuning) => "[LMB]  QUEUE SHOT",
            Phase.Reload when p.Hastened => "QUICK RELOAD",
            Phase.Recover when p.Hastened => "QUICK RECOVERY",
            Phase.Reload when quick && !p.SkillUsed => "RELOADING    [E] QUICK HANDS",
            Phase.Recover when quick && !p.SkillUsed => "RECOVERING    [E] QUICK HANDS",
            Phase.Reload => "RELOADING",
            _ => "RECOVERING"
        };
    }
}
