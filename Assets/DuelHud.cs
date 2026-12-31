using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

public sealed class DuelHud : MonoBehaviour
{
    [SerializeField] Text playerStatus, botStatus, notice, prompt, weapon, dealt, taken;
    [SerializeField] RectTransform playerHealth, botHealth;
    [SerializeField] GameObject reticle, shade;
    [SerializeField] Font displayFont;
    [Tooltip("P01: show an amber marker where the committed shot will go.")]
    [SerializeField] bool shotMarker = true;
    Duel duel;
    GameObject display, warningPlate, weaponPlate, shieldPlate, ammoPlate, dealtPlate, takenPlate, promptPlate;
    static readonly Color Steel = new Color32(12, 22, 30, 238);
    static readonly Color Ivory = new Color32(255, 243, 219, 255);
    static readonly Color Amber = new Color32(255, 180, 77, 255);
    static readonly Color Muted = new Color32(184, 199, 209, 255);
    static readonly Color Line = new Color32(92, 113, 127, 255);
    RectTransform marker, lockPoint, shiftLine, movement, track, playerMark, feetMark, aimMark, readiness;
    Text position, warning, shield, score, playerStim, botStim, ammo;
    int lastAmmo = -1;
    const int RowsPerPage = 9;
    RectTransform sheet, history;
    Text elapsed, pages, times, actors, actions, changes, controls, modes, resume;
    int page;
    Text menuHint, contract, station;
    GameObject contractPlate;
    string RivalName => duel.Bot.Warden ? "WARDEN" : duel.RivalName;
    int displayedPing = -2;
    string networkWarning;
    float dealtUntil, takenUntil, edgeUntil, resultTime;
    int previousPlayer = -1, previousBot = -1;

    internal void SetVisible(bool visible)
    {
        enabled = visible;
        display.SetActive(visible);
    }

    void Awake()
    {
        duel = GetComponent<Duel>();
        display = weapon.transform.parent.gameObject;
        if (displayFont)
        {
            foreach (var label in display.GetComponentsInChildren<Text>(true))
            {
                label.font = displayFont;
                label.fontStyle = FontStyle.Normal;
                label.verticalOverflow = VerticalWrapMode.Overflow;
            }
        }
        playerStatus.color = weapon.color = Ivory;
        botStatus.color = prompt.color = Amber;
        playerHealth.GetComponent<Graphic>().color = Ivory;
        botHealth.GetComponent<Graphic>().color = Amber;
        playerStatus.fontSize = botStatus.fontSize = 24;
        prompt.fontSize = 20;
        weapon.fontSize = 20;
        Nameplate(playerStatus);
        Nameplate(botStatus);
        dealtPlate = Plate(dealt, 286, 33);
        takenPlate = Plate(taken, 286, 33);
        promptPlate = Plate(prompt, 454, 42);
        position = Label("Footwork", new Vector2(.5f, 0), 83);
        movement = Bar("Movement", weapon.transform.parent, 332, 44, Steel);
        movement.anchorMin = movement.anchorMax = new Vector2(.5f, 0);
        movement.anchoredPosition = new Vector2(0, 76);
        track = Bar("Movement range", movement, 242, 4, Line);
        track.anchoredPosition = new Vector2(0, -2);
        for (int i = -2; i <= 2; i++)
            Mark(Bar("Range tick", track, 3, i % 2 == 0 ? 13 : 7, Muted), i * .5f, 0);
        foreach (int side in new[] { -1, 1 })
        {
            var key = Label("Move", Vector2.one * .5f, 0);
            key.rectTransform.SetParent(movement, false);
            key.rectTransform.sizeDelta = new Vector2(30, 30);
            key.rectTransform.anchoredPosition = new Vector2(145 * side, 0);
            key.text = side < 0 ? "A" : "D";
            key.color = Muted;
            key.fontSize = 19;
        }
        playerMark = Bar("You", track, 9, 17, Ivory);
        feetMark = Bar("Foot position", track, 17, 4, Ivory);
        aimMark = Bar("Rival target", track, 12, 12, Amber);
        aimMark.localRotation = Quaternion.Euler(0, 0, 45);
        score = Label("Match score", new Vector2(.5f, 1), -45);
        score.supportRichText = true;
        score.fontSize = 17;
        score.color = Muted;
        Plate(score, 204, 44);
        contract = Label("Contract", new Vector2(.5f, 1), -84);
        contract.fontSize = 17;
        contract.color = Amber;
        contractPlate = Plate(contract, 302, 30);
        playerStim = StimLabel("Your stim", playerStatus, true);
        botStim = StimLabel("Rival stim", botStatus, false);
        warning = Label("Rival aim", new Vector2(.5f, 1), -164);
        warning.fontSize = 21;
        warningPlate = Plate(warning, 202, 36);
        shield = Label("Guard state", new Vector2(0, 0), 46);
        shield.rectTransform.anchoredPosition = new Vector2(121, 46);
        shieldPlate = Plate(shield, 192, 40);
        ammo = Label("Rounds left", Vector2.right, 46);
        ammo.text = "";
        ammo.rectTransform.anchoredPosition = new Vector2(-121, 46);
        ammoPlate = Plate(ammo, 192, 40);
        weapon.rectTransform.anchoredPosition = new Vector2(0, 35);
        weaponPlate = Plate(weapon, 332, 38);
        readiness = Bar("Weapon readiness", weaponPlate.transform, 0, 4, Amber);
        readiness.anchorMin = readiness.anchorMax = readiness.pivot = Vector2.zero;
        foreach (var mark in reticle.GetComponentsInChildren<Graphic>())
        {
            if (mark.TryGetComponent<Shadow>(out var shadow)) shadow.enabled = false;
            else mark.rectTransform.sizeDelta = new Vector2(5, 5);
            var outline = mark.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, .95f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            mark.color = Color.white;
        }
        marker = (RectTransform)Instantiate(reticle, reticle.transform.parent).transform;
        marker.name = "Shot marker";
        foreach (var mark in marker.GetComponentsInChildren<Graphic>())
            mark.color = new Color(1, .67f, .23f);
        lockPoint = Bar("Aim at lock", marker.parent, 11, 11, new Color(1, .77f, .4f, .85f));
        lockPoint.localRotation = Quaternion.Euler(0, 0, 45);
        Bar("Inset", lockPoint, 6, 6, new Color(.15f, .1f, .05f, .9f));
        shiftLine = Bar("Shot shift", marker.parent, 0, 2, new Color(1, .77f, .4f, .65f));
        shade.transform.SetAsFirstSibling();
        BuildRecap();
    }

    static GameObject Plate(Text label, float width, float height, float offset = 0)
    {
        var r = label.rectTransform;
        var plate = Bar(label.name + " panel", r.parent, width, height, Steel);
        plate.anchorMin = plate.anchorMax = r.anchorMin;
        plate.anchoredPosition = r.anchoredPosition + new Vector2(0, offset);
        plate.SetAsFirstSibling();
        return plate.gameObject;
    }

    static void Nameplate(Text label)
    {
        Plate(label, 286, 63, -6);
        for (int i = 1; i < 5; i++)
        {
            var tick = Bar("Health notch", label.transform, 2, 9, Steel);
            tick.anchoredPosition = new Vector2(i * 52 - 130, -26);
        }
    }

    void BuildRecap()
    {
        // Keep the center and gun side of the frame clear for the winner.
        sheet = Bar("Duel recap", weapon.transform.parent, 468, 0, new Color32(16, 25, 34, 251));
        sheet.anchorMin = sheet.anchorMax = sheet.pivot = Vector2.up;
        sheet.anchoredPosition = new Vector2(25, -136);
        for (int i = 0; i < 3; i++)
        {
            var slash = Bar("Brand", sheet, 5, 11 + i * 4, Amber);
            slash.anchorMin = slash.anchorMax = Vector2.up;
            slash.anchoredPosition = new Vector2(27 + 8 * i, -30 + i * 2);
            slash.localRotation = Quaternion.Euler(0, 0, -22);
        }
        station = SheetLabel(sheet, "Station", 60, 14, 244);
        station.color = Amber;
        elapsed = SheetLabel(sheet, "Elapsed", 286, 14, 158, TextAnchor.UpperRight);
        elapsed.color = Muted;
        var title = notice.rectTransform;
        title.SetParent(sheet, false);
        title.anchorMin = title.anchorMax = title.pivot = Vector2.up;
        title.anchoredPosition = new Vector2(22, -32);
        title.sizeDelta = new Vector2(420, 73);
        notice.alignment = TextAnchor.MiddleLeft;
        notice.fontSize = 51;
        history = Bar("Round history", sheet, 420, 1, Line);
        history.anchorMin = history.anchorMax = history.pivot = Vector2.up;
        history.anchoredPosition = new Vector2(24, -144);
        var heading = SheetLabel(history, "Title", 0, -33, 200);
        heading.text = "ROUND LOG";
        heading.color = Amber;
        pages = SheetLabel(history, "Pages", 200, -33, 220, TextAnchor.UpperRight);
        pages.color = Muted;
        times = SheetLabel(history, "Time", 0, 10, 78);
        times.color = Muted;
        actors = SheetLabel(history, "Fighter", 83, 10, 94);
        actions = SheetLabel(history, "Hit or heal", 180, 10, 149);
        changes = SheetLabel(history, "HP change", 330, 10, 90, TextAnchor.UpperRight);
        controls = SheetLabel(sheet, "Controls", 24, 111, 226);
        modes = SheetLabel(sheet, "Playtest modes", 256, 111, 188);
        controls.lineSpacing = modes.lineSpacing = 1.28f;
        var footer = Bar("Continue", sheet, 468, 54, new Color32(34, 48, 59, 255));
        footer.anchorMin = footer.anchorMax = footer.pivot = Vector2.zero;
        resume = SheetLabel(footer, "Continue hint", 24, 14, 290);
        resume.color = Amber;
        menuHint = SheetLabel(footer, "Loadout hint", 308, 14, 136, TextAnchor.UpperRight);
        sheet.gameObject.SetActive(false);
    }

    Text SheetLabel(RectTransform parent, string title, float x, float y, float width, TextAnchor alignment = TextAnchor.UpperLeft)
    {
        var label = Label(title, Vector2.up, 0);
        var rect = label.rectTransform;
        rect.SetParent(parent, false);
        rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, 30);
        label.alignment = alignment;
        label.fontSize = 18;
        label.supportRichText = true;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.lineSpacing = 1.05f;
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
        string actor = RivalName;
        if (duel.Online && actor.Length > 8) actor = actor[..7] + ".";
        for (int i = start; i < end; i++)
        {
            var e = events[i];
            times.text += $"{e.Time:0.00} s\n";
            actors.text += e.Local ? "YOU\n" : $"<color=#{amber}>{actor}</color>\n";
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
        if (history.gameObject.activeSelf)
            sheet.sizeDelta = new Vector2(sheet.sizeDelta.x, 220 + times.preferredHeight);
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
        text.text = "";
        text.raycastTarget = false;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = anchor;
        text.rectTransform.anchoredPosition = new Vector2(0, y);
        text.rectTransform.sizeDelta = new Vector2(680, 36);
        text.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1, -2);
        return text;
    }

    public void Edge() => edgeUntil = Time.time + .45f;

    public void ResetFeedback()
    {
        sheet.gameObject.SetActive(false);
        page = 0;
        displayedPing = -2;
        notice.rectTransform.localScale = Vector3.one;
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
                view.WorldToViewportPoint(view.transform.position + duel.LocalView.Direction.ToUnity());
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
        bool visible = !duel.Introducing || duel.Paused;
        if (display.activeSelf != visible) display.SetActive(visible);
        if (!visible) return;
        int hp = rules.Player.HP, enemy = rules.Bot.HP;
        bool healthChanged = hp != previousPlayer || enemy != previousBot;
        if (healthChanged)
        {
            var run = duel.Run;
            station.text = duel.OnShift ? "THE LAST SHIFT" : run?.Station ?? "REDROCK STATION";
            contract.gameObject.SetActive(run != null || duel.Online);
            contractPlate.SetActive(run != null || duel.Online);
            if (run != null)
                contract.text = $"0{run.Stage} / 03     MATCHES   {run.MatchWins} - {run.MatchLosses}     {run.Payout} CR";
            menuHint.text = duel.Online ? "[ESC]   LEAVE" : run == null ? "[L]   LOADOUT" : "[L]   LEAVE RUN";
            playerStatus.text = $"YOU     {hp}";
            botStatus.text = $"{enemy}     {RivalName}";
            score.text = duel.OnShift ? "THE LAST SHIFT" : $"<color=#{ColorUtility.ToHtmlStringRGB(Ivory)}><size=27>{rules.PlayerWins}</size></color>      FIRST TO {rules.WinsRequired}      " +
                $"<color=#{ColorUtility.ToHtmlStringRGB(Amber)}><size=27>{rules.BotWins}</size></color>";
            playerHealth.sizeDelta = new Vector2(260f * hp / duel.tuning.hp, 8);
            botHealth.sizeDelta = new Vector2(260f * enemy / duel.tuning.hp, 8);
            previousPlayer = hp;
            previousBot = enemy;
        }
        if (Time.time > takenUntil) taken.text = "";
        if (Time.time > dealtUntil) dealt.text = "";
        dealtPlate.SetActive(dealt.text.Length > 0);
        takenPlate.SetActive(taken.text.Length > 0);
        bool overlay = rules.Finished || duel.Paused;
        bool hints = overlay || rules.Countdown > 0;
        var footwork = duel.tuning.footwork;
        bool free = footwork == Footwork.Strafe;
        if (duel.Online && (displayedPing != duel.NoonPing || networkWarning != duel.ConnectionWarning))
        {
            displayedPing = duel.NoonPing;
            networkWarning = duel.ConnectionWarning;
            string label = networkWarning ?? "HIGH NOON";
            contract.text = displayedPing < 0 || networkWarning == "WAITING FOR RIVAL"
                ? label : $"{label}     /     {displayedPing} MS";
        }
        var p = duel.LocalView;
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
        ammoPlate.SetActive(rounds >= 0);
        shieldPlate.SetActive(shields && !hints);
        weaponPlate.SetActive(!hints);
        shield.text = !shields || hints ? "" : p.Guard >= 1 ? "GUARD UP" :
            p.Guard > 0 ? "MOVING SHIELD" : p.GuardCooldown > 0 ? $"SHIELD    {p.GuardCooldown:0.0} s" :
            p.CanGuard ? "[RMB]  GUARD" : "GUARD BUSY";
        shield.color = p.Guard >= 1 ? Amber : p.CanGuard ? Ivory : Muted;
        float progress = p.Phase == Phase.Reload ? p.ReloadProgress(duel.tuning) : p.RecoveryProgress(duel.tuning);
        readiness.sizeDelta = new Vector2(332 * progress, 4);
        bool aiming = !hints && rules.Bot.Phase is Phase.Raise or Phase.Commit;
        movement.gameObject.SetActive(free && !hints);
        if (free && !hints)
        {
            Mark(playerMark, p.HeadOffset, 0);
            feetMark.gameObject.SetActive(p.Lean != 0);
            Mark(feetMark, p.Step, -13);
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
            if (free) Mark(aimMark, aim.x, 14);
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
        else if (!duel.OnShift && !overlay && rules.Countdown > 0 && Mathf.Max(rules.PlayerWins, rules.BotWins) == rules.WinsRequired - 1)
        {
            warning.text = rules.PlayerWins == rules.BotWins ? "DECIDING ROUND" : "MATCH POINT";
            warning.color = rules.BotWins > rules.PlayerWins ? botStatus.color : playerStatus.color;
        }
        else warning.text = "";
        warningPlate.SetActive(warning.text.Length != 0);
        shade.SetActive(duel.Paused && !rules.Finished);
        reticle.SetActive(!overlay);
        ShowShot(shotMarker && !overlay && p.Phase == Phase.Commit);
        prompt.text = !overlay && rules.Countdown > 0 && free ? "A/D  MOVE      Z/X  LEAN      S  DUCK      LMB  FIRE" : "";
        promptPlate.SetActive(prompt.text.Length > 0);
        bool opened = overlay && !sheet.gameObject.activeSelf;
        sheet.gameObject.SetActive(overlay);
        if (rules.Finished)
        {
            if (opened || healthChanged)
            {
                resultTime = Time.time;
                controls.gameObject.SetActive(false);
                modes.gameObject.SetActive(false);
                history.gameObject.SetActive(false);
                notice.color = hp == enemy ? Muted : hp > 0 ? Amber : Ivory;
                string result = hp > 0 ? "WON" : "LOST";
                notice.text = hp == enemy ? "DRAW" : rules.MatchFinished ? $"MATCH {result}" : $"ROUND {result}";
                elapsed.text = $"{(rules.MatchFinished ? duel.MatchTime : duel.RoundTime):0.0} s";
                resume.text = duel.OnShift ? "CLICK TO DESCEND" : rules.MatchFinished ? duel.Run == null ? "CLICK TO REMATCH" : "CLICK TO CONTINUE"
                    : hp == enemy ? "CLICK TO REPLAY ROUND" : "CLICK FOR NEXT ROUND";
                sheet.sizeDelta = new Vector2(sheet.sizeDelta.x, 168);
            }
            if (duel.Online)
                resume.text = duel.WaitingForPeer ? "WAITING FOR RIVAL" : rules.MatchFinished ? "CLICK FOR REMATCH LOBBY" : "CLICK FOR NEXT ROUND";
            if (!duel.ShowingFall && !history.gameObject.activeSelf)
            {
                history.gameObject.SetActive(true);
                ChangePage(0);
            }
            notice.rectTransform.localScale = Vector3.one * Mathf.SmoothStep(1.05f, 1, (Time.time - resultTime) / .2f);
        }
        else if (opened)
        {
            history.gameObject.SetActive(false);
            controls.gameObject.SetActive(true);
            modes.gameObject.SetActive(true);
            notice.text = "PAUSED";
            notice.color = Ivory;
            elapsed.text = $"VS   {RivalName}";
            string move = free ? "MOVE\n[Z/X]   LEAN  /  M4 OR M5" : footwork == Footwork.Steps ? "STEP" : "LEAN";
            string mode = free ? "FREE MOVE" : footwork == Footwork.Steps ? "STEPS" : "LEANS";
            string accent = ColorUtility.ToHtmlStringRGB(Amber);
            controls.text = $"<color=#{accent}>CONTROLS</color>\n[A/D]   {move}\n[S]   DUCK\n[LMB]   FIRE\n[Q]   FEINT\n[E]   USE SKILL"
                + (shields ? "\n[RMB]   GUARD" : "");
            if (duel.OnShift) modes.text = $"<color=#{accent}>THE LAST SHIFT</color>\nONE ROUND\nTHEN DESCEND";
            else if (duel.Run is { } run)
            {
                modes.text = $"<color=#{accent}>BOUNTY RUN</color>\n{(run.HighRisk ? "HIGH STAKES" : "FIXED PAY")}   /   {run.Payout} CR\nBANK   {run.Credits} CR";
                for (int i = 0; i < 3; i++)
                    if (run.Owned(i)) modes.text += "\n" + BountyRun.Gear(i);
            }
            else modes.text = $"<color=#{accent}>SWITCH & RESTART</color>\n[R]   {(duel.tuning.RotateWeapons ? "ROTATION" : gun)}\n" +
                    $"[T]   {(quick ? "QUICK HANDS" : "STIM")}\n[F]   {mode}\n[G]   SHIELD {(shields ? "ON" : "OFF")}";
            sheet.sizeDelta = new Vector2(sheet.sizeDelta.x, 185 + controls.preferredHeight);
            resume.text = "[ESC]   OR CLICK TO RESUME";
        }
        weapon.text = hints ? "" : p.Guard > 0 ? "LOWER SHIELD TO FIRE" : p.FireQueued ? "SHOT QUEUED" : p.Phase switch
        {
            Phase.Ready when !p.CanDodge => "DODGE RECOVERING",
            Phase.Ready => p.FeintUsed ? "[LMB]  FIRE" : p.FeintsLeft > 1 ? "[LMB]  FIRE     [Q]  FEINT x2" : "[LMB]  FIRE     [Q]  FEINT",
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
