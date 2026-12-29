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
    Button main;
    GameObject choices;

    internal void Init(LoadoutScreen loadout)
    {
        var events = MakeOverlay(loadout, "Shift display");
        loadout.PlaceMatchFormat();
        var entry = Key(loadout.transform.Find("Armory/Header"), "lastShift", 1028, 1, 288, 52,
            new Color32(92, 40, 35, 255));
        Label(entry.transform, "THE LAST SHIFT", 15, 0, 144, 52, 21, Ivory);
        Label(entry.transform, "SHORT SCENE", 157, 0, 94, 52, 15, Amber, right: true);
        Arrow(entry.transform, 259, 26, Amber);

        var veil = Layer("Blackout", Color.clear);
        shade = veil.GetComponent<Image>();
        sight = Box(veil, 0, 0, 4, 4, Ivory).gameObject;
        var dot = (RectTransform)sight.transform;
        dot.anchorMin = dot.anchorMax = dot.pivot = Vector2.one * .5f;
        var frame = Center(veil);
        Box(frame, 44, 458, 514, 304, new Color32(9, 15, 21, 233));
        card = frame.gameObject.AddComponent<CanvasGroup>();
        Box(frame, 72, 486, 56, 4, Amber);
        Label(frame, "THE LAST SHIFT", 72, 501, 456, 34, 20, Amber);
        title = Label(frame, "", 70, 530, 456, 80, 60, Ivory);
        hint = Label(frame, "", 72, 614, 456, 36, 20, Ash, prose: true);
        var row = Rect(frame, "Ending", 72, 670, 458, 64);
        choices = row.gameObject;
        events.transform.SetParent(row, false);
        main = Key(row, "mainMenu", 0, 0, 218, 64, Amber);
        Label(main.transform, "MAIN MENU", 20, 0, 178, 64, 23, Ink);
        Label(Key(row, "retryDescent", 230, 0, 228, 64, Slate).transform, "RETRY DESCENT", 20, 0, 188, 64, 23, Ivory);
        choices.SetActive(false);
    }

    internal void Present(LastShift story, bool paused)
    {
        choices.SetActive(story.Finished);
        overlay.SetActive(true);
        float fade = story.Fired ? Mathf.InverseLerp(.98f, 1.06f, story.After)
            : .32f * Mathf.InverseLerp(2.6f, 3.3f, story.After);
        shade.color = new(0, .006f, .012f, paused ? .72f : fade);
        sight.SetActive(!paused && story.Listening);
        card.alpha = paused || story.Finished ? 1 : 0;
        if (card.alpha == 0) return;
        title.text = paused ? "PAUSED" : story.Fired ? "IT HEARD YOU" : "IT PASSED";
        hint.text = paused ? "Esc to resume. L to leave the lift." : story.Fired
            ? "Your shot drew it to the lift." : "You held fire. The lift made it through.";
        if (story.Finished) main.Select();
    }
}
