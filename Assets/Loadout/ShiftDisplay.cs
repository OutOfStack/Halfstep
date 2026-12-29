using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

internal sealed class ShiftDisplay : MenuDisplay
{
    Image shade;
    TextMeshProUGUI title, hint;
    GameObject sight;
    CanvasGroup card;

    internal void Init(LoadoutScreen loadout, UnityEngine.Events.UnityAction play)
    {
        MakeOverlay(loadout, "Shift display");
        loadout.PlaceMatchFormat();
        var entry = Key(loadout.transform.Find("Armory/Header"), "lastShift", 1028, 1, 288, 52,
            new Color32(92, 40, 35, 255), play);
        Label(entry.transform, "THE LAST SHIFT", 18, 0, 159, 52, 23, Ivory);
        Label(entry.transform, "STORY", 188, 0, 55, 52, 16, Amber);
        Arrow(entry.transform, 259, 26, Amber);

        var veil = Layer("Blackout", Color.clear);
        shade = veil.GetComponent<Image>();
        sight = Box(veil, 0, 0, 4, 4, Ivory).gameObject;
        var dot = (RectTransform)sight.transform;
        dot.anchorMin = dot.anchorMax = dot.pivot = Vector2.one * .5f;
        var frame = Center(veil);
        Box(frame, 44, 524, 496, 238, new Color32(9, 15, 21, 233));
        card = frame.gameObject.AddComponent<CanvasGroup>();
        Box(frame, 72, 553, 56, 4, Amber);
        Label(frame, "THE LAST SHIFT", 72, 568, 520, 34, 20, Amber);
        title = Label(frame, "", 68, 597, 980, 86, 62, Ivory);
        hint = Label(frame, "", 72, 700, 940, 40, 22, Ivory);
    }

    internal void Present(LastShift story, bool paused)
    {
        overlay.SetActive(true);
        float fade = story.Fired ? Mathf.InverseLerp(.98f, 1.06f, story.After)
            : .32f * Mathf.InverseLerp(2.6f, 3.3f, story.After);
        shade.color = new(0, .006f, .012f, paused ? .72f : fade);
        sight.SetActive(!paused && story.Listening);
        card.alpha = paused || story.Finished ? 1 : 0;
        if (card.alpha == 0) return;
        title.text = paused ? "PAUSED" : story.Fired ? "IT HEARD YOU" : "IT PASSED";
        hint.text = paused ? "[ESC]   RESUME         [L]   LOADOUT" : "CLICK TO RETRY DESCENT         [L]   LOADOUT";
    }
}
