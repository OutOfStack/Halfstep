using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

public sealed class LoadoutScreen : MonoBehaviour
{
    [SerializeField] Texture2D[] previews;
    [SerializeField] Button[] weapons, skills, rivals;
    [SerializeField] Button shield, start, back;
    [SerializeField] RawImage preview;
    [SerializeField] UnityEngine.UI.Image shieldSwitch;
    [SerializeField] TMP_Text title, category, damage, damageLabel, recovery, reload, capacity, skillHelp, guard, format;
    [SerializeField] GameObject[] highlights;
    [SerializeField] Color active, idle;

    internal Tuning Choice { get; private set; }
    internal bool Sable { get; private set; }
    internal bool Confirmed { get; private set; }
    internal bool Cancelled { get; private set; }
    internal System.Action<bool> ShowDifficulty { get; set; }

    internal void PlaceMatchFormat()
    {
        format.rectTransform.SetParent(start.transform, false);
        format.rectTransform.sizeDelta = new(144, 68);
        format.rectTransform.anchoredPosition = new(344, -34);
        format.color = start.GetComponentInChildren<TMP_Text>().color;
        format.fontSize = 19;
        format.raycastTarget = false;
        start.transform.Find("Action").GetComponent<TMP_Text>().rectTransform.anchoredPosition = new(162, -34);
    }

    void Awake()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            int index = i;
            weapons[i].onClick.AddListener(() =>
            {
                Choice.RotateWeapons = index == previews.Length;
                Choice.Gun = Choice.RotateWeapons ? Weapon.Pistol : (Weapon)index;
                Refresh();
            });
        }
        skills[0].onClick.AddListener(() => SelectSkill(false));
        skills[1].onClick.AddListener(() => SelectSkill(true));
        rivals[0].onClick.AddListener(() => SelectRival(false));
        rivals[1].onClick.AddListener(() => SelectRival(true));
        shield.onClick.AddListener(() => Shortcuts(false, false, true));
        start.onClick.AddListener(() => Confirmed = true);
        back.onClick.AddListener(() => Cancelled = true);
    }

    internal void Open(Tuning tuning, bool canReturn, bool sable)
    {
        Choice = tuning.Preview();
        ShowDifficulty(Choice.Easy);
        Sable = sable;
        Confirmed = Cancelled = false;
        back.gameObject.SetActive(canReturn);
        gameObject.SetActive(true);
        Refresh();
        start.Select();
    }

    void SelectSkill(bool quick)
    {
        Choice.QuickHands = quick;
        Refresh();
    }

    internal void SelectDifficulty(bool easy)
    {
        Choice.Easy = easy;
        ShowDifficulty(easy);
    }

    void SelectRival(bool sable)
    {
        Sable = sable;
        Refresh();
    }

    internal void Shortcuts(bool gun, bool skill, bool guard)
    {
        if (!gun && !skill && !guard) return;
        if (gun) Choice.CycleWeapon();
        if (skill) Choice.QuickHands = !Choice.QuickHands;
        if (guard) Choice.shields = !Choice.shields;
        Refresh();
    }

    void Refresh()
    {
        var t = Choice;
        int gun = (int)t.Gun;
        int selected = t.RotateWeapons ? previews.Length : gun;
        for (int i = 0; i < weapons.Length; i++) Mark(weapons[i], i, i == selected);
        Mark(skills[0], weapons.Length, !t.QuickHands);
        Mark(skills[1], weapons.Length + 1, t.QuickHands);
        Mark(rivals[0], weapons.Length + skills.Length, !Sable);
        Mark(rivals[1], weapons.Length + skills.Length + 1, Sable);
        guard.text = t.shields ? "ON" : "OFF";
        guard.color = shieldSwitch.color = t.shields ? category.color : skillHelp.color;
        shieldSwitch.rectTransform.anchoredPosition = new Vector2(t.shields ? 13 : -13, 0);
        format.text = $"FIRST TO {Mathf.Max(1, t.roundsToWin)}";
        skillHelp.text = t.QuickHands
            ? $"[E]  Double recovery or reload speed for up to {t.quickHandsTime:0.##} s."
            : $"[E]  Heal up to {t.stimHealth} HP over {t.stimTime:0.##} s while exposed.";
        preview.texture = previews[gun];
        title.text = t.Gun switch { Weapon.Revolver => "LONGSPUR", Weapon.Shotgun => "RATTLER", _ => "SIDEWINDER" };
        category.text = (t.RotateWeapons ? "ROUND 1    /    " : "") + t.Gun switch
        {
            Weapon.Revolver => "SIX-SHOT REVOLVER",
            Weapon.Shotgun => "DOUBLE-BARREL SHOTGUN",
            _ => "SEMI-AUTOMATIC PISTOL"
        };
        bool shotgun = t.Gun == Weapon.Shotgun;
        damageLabel.text = shotgun ? "FULL SPREAD" : "BODY / HEAD";
        damage.text = shotgun ? $"{t.centerDamage + (DuelRules.PelletCount - 1) * t.pelletDamage} MAX"
            : $"{t.Damage(Part.Torso)} / {t.Damage(Part.Head)}";
        recovery.text = $"{t.ActiveRecoveryTime * 1000:0} ms";
        reload.text = t.Capacity == 0 ? "NONE" : $"{t.ReloadTime:0.##} s";
        capacity.text = t.Capacity == 0 ? "UNLIMITED" : $"{t.Capacity} ROUNDS";
    }

    void Mark(Button button, int index, bool selected)
    {
        highlights[index].SetActive(selected);
        button.image.color = selected ? active : idle;
    }
}
