using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

internal sealed class PauseMenu : MenuDisplay
{
    Button resume;

    internal void Init(LoadoutScreen loadout)
    {
        MakeOverlay(loadout, "Pause menu");
        overlay.GetComponent<Canvas>().sortingOrder = 31;
        var layer = Layer("Resume backdrop", Color.clear);
        // Resume on release so pressing a menu button cannot also resume or fire.
        var backdrop = layer.gameObject.AddComponent<Button>();
        backdrop.navigation = new Navigation { mode = Navigation.Mode.None };
        backdrop.onClick.AddListener(() => Choose("resume"));
        var card = Box(Center(layer), 916, 303, 468, 204, Ink);
        Box(card, 0, 0, 468, 4, Amber);
        resume = Key(card, "resume", 32, 32, 404, 64, Amber);
        Label(resume.transform, "RESUME", 20, 0, 240, 64, 25, Ink);
        Label(resume.transform, "ESC", 290, 0, 94, 64, 19, Ink, right: true);
        ExitButtons(card, 32, 108, 404);
    }

    internal void Show(bool visible)
    {
        if (overlay.activeSelf == visible) return;
        overlay.SetActive(visible);
        if (visible) resume.Select();
    }
}
