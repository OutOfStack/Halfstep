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
    RectTransform marker, track, playerMark, aimMark;
    Text position, warning, modes, shield, score, playerStim, botStim;
    float dealtUntil, takenUntil, edgeUntil;
    int previousPlayer = -1, previousBot = -1;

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
        marker = (RectTransform)Instantiate(reticle, reticle.transform.parent).transform;
        marker.name = "Shot marker";
        foreach (var mark in marker.GetComponentsInChildren<Graphic>())
            mark.color = new Color(1, .67f, .23f);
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
        dealt.text = taken.text = "";
        previousPlayer = previousBot = -1;
        edgeUntil = 0;
    }

    // dodged: the shot missed because the target moved, not because it was aimed wide (P06).
    public void Result(bool local, Part hit, bool dodged)
    {
        string target = hit switch
        {
            Part.GunArm => "GUN ARM",
            Part.GuardArm => "GUARD ARM",
            _ => hit.ToString().ToUpperInvariant()
        };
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
        playerStim.text = p.Phase == Phase.Inject ? "INJECTING" : p.StimUsed ? "STIM  0" : "[E]  STIM  1";
        botStim.text = rules.Bot.Phase == Phase.Inject ? "INJECTING" : rules.Bot.StimUsed ? "STIM  0" : "STIM  1";
        bool shields = duel.tuning.shields;
        modes.text = hints ? $"[F]  {mode}         [G]  SHIELD {(shields ? "ON" : "OFF")}         /    TOGGLE & RESTART" : "";
        shield.text = !shields || hints ? "" : p.Guard >= 1 ? "GUARD UP" :
            p.Guard > 0 ? "MOVING SHIELD" : p.GuardCooldown > 0 ? $"SHIELD    {p.GuardCooldown:0.0} s" :
            p.CanGuard ? "[RMB]  GUARD" : "GUARD BUSY";
        shield.color = p.Guard >= 1 ? botStatus.color : playerStatus.color;
        bool aiming = !hints && rules.Bot.Phase is Phase.Raise or Phase.Commit;
        track.gameObject.SetActive(free && !hints);
        if (free && !hints)
        {
            Mark(playerMark, p.Step, 0);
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
        shade.SetActive(overlay);
        reticle.SetActive(!overlay);
        // The crosshair stays centered; the marker shows where the committed shot will go.
        bool pending = shotMarker && !overlay && rules.Player.Phase == Phase.Commit;
        marker.gameObject.SetActive(pending);
        if (pending)
        {
            var dir = rules.Player.Direction;
            marker.anchorMin = marker.anchorMax =
                duel.view.WorldToViewportPoint(duel.view.transform.position + new Vector3(dir.X, dir.Y, dir.Z));
        }
        if (rules.Finished)
        {
            if (healthChanged)
            {
                if (rules.MatchFinished)
                {
                    prompt.text = $"{duel.MatchTime:0.0} s MATCH     /     CLICK TO REMATCH";
                    notice.text = hp > 0 ? "MATCH WON" : "MATCH LOST";
                }
                else
                {
                    string action = hp == enemy ? "CLICK TO REPLAY ROUND" : "CLICK FOR NEXT ROUND";
                    prompt.text = $"{duel.RoundTime:0.0} s     /     {action}";
                    notice.text = hp == enemy ? "DRAW" : hp > 0 ? "ROUND WON" : "ROUND LOST";
                }
            }
        }
        else if (duel.Paused)
        {
            notice.text = "PAUSED";
            prompt.text = "CLICK TO RESUME";
        }
        else
        {
            notice.text = "";
            string action = free ? "HOLD TO MOVE" : footwork == Footwork.Steps ? "STEP" : "LEAN";
            prompt.text = rules.Countdown <= 0 ? "" :
                $"A / D   {action}      S   DUCK      LMB   FIRE" + (shields ? "      RMB   GUARD" : "");
        }
        weapon.text = hints ? "" : p.Guard > 0 ? "LOWER SHIELD TO FIRE" : p.Phase switch
        {
            Phase.Ready => rules.Player.CanDodge ? "READY" : "DODGE RECOVERING",
            Phase.Raise => "RAISING",
            Phase.Commit => "COMMITTED",
            Phase.Inject => "HEALING",
            _ => "RECOVERING"
        };
    }
}
