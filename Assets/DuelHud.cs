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
    RectTransform marker;
    float dealtUntil, takenUntil;
    int previousPlayer = -1, previousBot = -1;

    void Awake()
    {
        duel = GetComponent<Duel>();
        marker = (RectTransform)Instantiate(reticle, reticle.transform.parent).transform;
        marker.name = "Shot marker";
        foreach (var mark in marker.GetComponentsInChildren<Graphic>())
            mark.color = new Color(1, .67f, .23f);
    }

    public void ResetFeedback()
    {
        dealt.text = taken.text = "";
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
            dealt.text = hit != Part.Miss ? "HIT   /   " + target : dodged ? "THEY DODGED" : "MISSED";
            dealtUntil = Time.time + .7f;
        }
        else
        {
            taken.text = hit != Part.Miss ? "HIT   /   " + target : dodged ? "DODGED" : "THEY MISSED";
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
            playerHealth.sizeDelta = new Vector2(260f * hp / duel.tuning.hp, 8);
            botHealth.sizeDelta = new Vector2(260f * enemy / duel.tuning.hp, 8);
            previousPlayer = hp;
            previousBot = enemy;
        }
        if (Time.time > takenUntil) taken.text = "";
        if (Time.time > dealtUntil) dealt.text = "";
        bool overlay = rules.Finished || duel.Paused;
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
                prompt.text = $"{duel.RoundTime:0.0} s     /     CLICK TO REMATCH";
            notice.text = hp == enemy ? "DRAW" : hp > 0 ? "VICTORY" : "DEFEAT";
        }
        else if (duel.Paused)
        {
            notice.text = "PAUSED";
            prompt.text = "CLICK TO RESUME";
        }
        else
        {
            notice.text = "";
            prompt.text = rules.Countdown > 0 ? "A / D    LEAN         S    DUCK         LMB    FIRE" : "";
        }
        weapon.text = overlay || rules.Countdown > 0 ? "" : rules.Player.Phase switch
        {
            Phase.Ready => rules.Player.CanDodge ? "READY" : "DODGE RECOVERING",
            Phase.Raise => "RAISING",
            Phase.Commit => "COMMITTED",
            _ => "RECOVERING"
        };
    }
}
