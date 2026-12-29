using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Halfstep;

internal sealed class BountyBoard : MenuDisplay
{
    GameObject confirm, lift, contracts, summary, shop, route;
    CanvasGroup liftFade;
    RectTransform liftProgress;
    RawImage portrait;
    Button fixedPay, replay, cancel;
    TextMeshProUGUI bank, stamp, rival, station, gun, skill, back, posted, wager, odds, tip;
    TextMeshProUGUI verdict, record, totals, score, best, destination, ascent;
    readonly Button[] items = new Button[3];
    readonly TextMeshProUGUI[] costs = new TextMeshProUGUI[3];
    System.Action<bool> showDifficulty;
    GameObject levels;

    internal void Init(LoadoutScreen loadout, Texture2D[] art)
    {
        var page = MakePage(loadout, art, "Bounty display", "BOUNTY RUN", out bank);
        var entry = Key(loadout.transform.Find("Armory/Header"), "board", 522, 1, 268, 52, Amber);
        Label(entry.transform, "BOUNTY RUN", 20, 0, 205, 52, 23, Ink);
        Arrow(entry.transform, 239, 26, Ink);

        var offline = Rect(loadout.transform.Find("Armory"), "Bot level", 450, 119, 363, 42);
        loadout.ShowDifficulty = MakeDifficulty(offline,
            () => loadout.SelectDifficulty(true), () => loadout.SelectDifficulty(false));
        var runLevel = Rect(page, "Bot level", 604, 38, 363, 42);
        levels = runLevel.gameObject;
        showDifficulty = MakeDifficulty(runLevel);
        MakePoster(page);
        MakeContracts(page);
        MakeResults(page);
        back = Label(Key(page, "back", 62, 740, 284, 50, Slate).transform, "", 20, 0, 244, 50, 19, Ivory);
        MakeConfirmation();
        MakeLift();
    }

    System.Action<bool> MakeDifficulty(Transform parent, UnityAction onEasy = null, UnityAction onStandard = null)
    {
        Label(parent, "DIFFICULTY", 0, 0, 106, 42, 18, Ivory);
        var easy = Key(parent, "Easy", 112, 0, 106, 42, Slate, onEasy);
        var standard = Key(parent, "Standard", 224, 0, 139, 42, Slate, onStandard);
        var easyLabel = Label(easy.transform, "EASY", 0, 0, 106, 42, 19, Ivory);
        var standardLabel = Label(standard.transform, "STANDARD", 0, 0, 139, 42, 19, Ivory);
        easyLabel.alignment = standardLabel.alignment = TextAlignmentOptions.Midline;
        return isEasy =>
        {
            easy.image.color = isEasy ? Amber : Slate;
            standard.image.color = isEasy ? Slate : Amber;
            easyLabel.color = isEasy ? Ink : Ivory;
            standardLabel.color = isEasy ? Ivory : Ink;
        };
    }

    void MakePoster(Transform page)
    {
        portrait = Picture(page, 62, 127, 704, 396, portraits[0]);
        Box(page, 62, 127, 704, 4, Amber);
        Box(page, 62, 131, 242, 40, Ink);
        stamp = Label(page, "", 80, 131, 214, 40, 18, Amber);
        Box(page, 62, 523, 704, 81, Ink);
        rival = Label(page, "", 84, 523, 404, 81, 50, Ivory);
        station = Label(page, "", 495, 523, 248, 81, 21, Amber, true);
    }

    void MakeContracts(Transform page)
    {
        var panel = Rect(page, "Contracts", 0, 0, 1440, 810);
        contracts = panel.gameObject;
        tip = Label(panel, "", 390, 740, 988, 50, 20, Ash, true, true);
        Label(panel, "TAKE A CONTRACT", 798, 118, 580, 62, 38, Ivory);
        Label(panel, "Win two matches to advance. Each match is first to three rounds.", 798, 175, 580, 32, 19, Ash, prose: true);
        fixedPay = Key(panel, "fixedPay", 798, 221, 580, 91, Amber);
        Label(fixedPay.transform, "FIXED PAY", 22, 7, 290, 44, 27, Ink);
        Label(fixedPay.transform, "Full pay for any win.", 22, 48, 350, 29, 19, Ink, prose: true);
        posted = Label(fixedPay.transform, "", 341, 0, 180, 91, 29, Ink, true);
        Arrow(fixedPay.transform, 548, 45, Ink);

        var high = Key(panel, "high", 798, 324, 580, 91, Slate);
        Label(high.transform, "HIGH STAKES", 22, 7, 276, 44, 27, Ivory);
        odds = Label(high.transform, "", 22, 48, 497, 29, 19, Ivory, prose: true);
        wager = Label(high.transform, "", 324, 7, 197, 44, 26, Amber, true);
        Arrow(high.transform, 548, 45, Amber);

        Label(panel, "BOTH FIGHTERS", 62, 604, 320, 42, 18, Amber);
        Label(panel, "SHIELDS ALWAYS ON", 402, 604, 364, 42, 18, Ivory, true);
        gun = Equipment(panel, 62, "weapon", "WEAPON   [ R ]");
        skill = Equipment(panel, 420, "skill", "SKILL   [ T ]");
        var strip = Rect(panel, "Route", 798, 445, 580, 276);
        route = strip.gameObject;
        Label(strip, "THE ROUTE", 0, 0, 580, 37, 22, Amber);
        for (int i = 0; i < 3; i++)
        {
            Picture(strip, 198 * i, 51, 184, 104, portraits[i]);
            Box(strip, 198 * i, 155, 184, 42, Ink);
            Label(strip, $"0{i + 1}    {BountyRun.Target(i)}", 198 * i + 12, 155, 165, 42, 21, Ivory);
        }
        Label(strip, "Lose a contract and the run ends. Buy gear between stops.\nYour unspent credits are your final score.", 0, 211, 580, 65, 19, Ash, prose: true);

        var counter = Rect(panel, "Outfitter", 798, 445, 580, 276);
        shop = counter.gameObject;
        Label(counter, "OUTFITTER   /   YOU ONLY", 0, 0, 285, 37, 21, Ivory);
        Label(counter, "GEAR LASTS FOR THIS RUN", 285, 0, 295, 37, 17, Ash, true);
        for (int i = 0; i < items.Length; i++)
        {
            var item = items[i] = Key(counter, "buy" + i, 0, 49 + 79 * i, 580, 70, Slate);
            Label(item.transform, BountyRun.Gear(i), 20, 2, 385, 36, 22, Ivory);
            Label(item.transform, BountyRun.Benefit(i), 20, 35, 416, 28, 19, Ash, prose: true);
            costs[i] = Label(item.transform, "", 439, 0, 121, 70, 21, Amber, true);
        }
    }

    TextMeshProUGUI Equipment(Transform p, float x, string action, string title)
    {
        var b = Key(p, action, x, 646, 346, 75, Slate);
        Label(b.transform, title, 18, 7, 265, 26, 17, Ash);
        Arrow(b.transform, 314, 37, Amber);
        return Label(b.transform, "", 18, 32, 275, 36, 24, Ivory);
    }

    void MakeResults(Transform page)
    {
        var panel = Rect(page, "Run summary", 0, 0, 1440, 810);
        summary = panel.gameObject;
        verdict = Label(panel, "", 798, 119, 580, 100, 64, Ivory);
        record = Label(panel, "", 798, 224, 580, 42, 23, Amber);
        Box(panel, 798, 286, 580, 2, Slate);
        var labels = Label(panel, "MATCHES   /   WON - LOST\nROUNDS\nSHOTS   /   HITS\nHEADSHOTS\nTIME", 798, 303, 360, 266, 24, Ash);
        totals = Label(panel, "", 1143, 303, 235, 266, 24, Ivory, true);
        labels.lineSpacing = totals.lineSpacing = 24;
        Box(panel, 798, 582, 580, 2, Slate);
        Label(panel, "FINAL SCORE", 62, 642, 236, 73, 24, Ash);
        score = Label(panel, "", 308, 642, 458, 73, 44, Amber, true);
        best = Label(panel, "", 798, 589, 580, 42, 20, Amber);
        replay = Key(panel, "replay", 798, 646, 580, 75, Amber);
        Label(replay.transform, "RUN AGAIN", 24, 0, 458, 75, 29, Ink);
        Arrow(replay.transform, 545, 37, Ink);
    }

    void MakeConfirmation()
    {
        var backdrop = Layer("Abandon bounty", new Color32(9, 15, 20, 200));
        confirm = backdrop.gameObject;
        var card = Box(Center(backdrop), 400, 250, 640, 310, Ink);
        Box(card, 0, 0, 640, 4, Amber);
        Label(card, "BOUNTY RUN", 36, 22, 568, 40, 22, Amber);
        Label(card, "ABANDON RUN?", 36, 62, 568, 80, 52, Ivory);
        Label(card, "Your gear, credits and progress in this run will be lost.", 36, 146, 568, 38, 20, Ash, prose: true);
        cancel = Key(card, "cancel", 36, 211, 278, 64, Amber);
        Label(cancel.transform, "KEEP PLAYING", 22, 0, 234, 64, 23, Ink);
        var leave = Key(card, "leave", 326, 211, 278, 64, Slate);
        Label(leave.transform, "ABANDON RUN", 22, 0, 234, 64, 23, Ivory);
    }

    void MakeLift()
    {
        var backdrop = Layer("Lift ascent", Color.clear);
        lift = backdrop.gameObject;
        liftFade = lift.AddComponent<CanvasGroup>();
        liftFade.blocksRaycasts = false;
        var panel = Box(Center(backdrop), 62, 536, 659, 204, new Color32(14, 23, 31, 232));
        ascent = Label(panel, "", 30, 18, 599, 40, 22, Amber);
        destination = Label(panel, "", 28, 54, 604, 88, 59, Ivory);
        Label(panel, "[ LMB ]   SKIP", 30, 151, 290, 34, 18, Ash);
        Box(panel, 0, 200, 659, 4, Slate);
        liftProgress = Box(panel, 0, 200, 0, 4, Amber);
    }

    internal void Show(BountyRun run)
    {
        bool opening = !menu.activeInHierarchy;
        Present(run, false);
        showDifficulty(run.Loadout.Easy);
        stamp.text = $"{(run.Stage == 1 ? "WANTED" : run.Loadout.Easy ? "EASY" : "STANDARD")}     /     0{run.Stage}   OF   03";
        tip.text = run.Stage switch
        {
            1 => "Jack learns your dodges. Vary your timing and direction.",
            2 => "Sable crosses the deck before she fires. Track her visor as she moves.",
            _ => "The Warden guards early. Press Q to bait his shield, then shoot as it drops."
        };
        posted.text = $"{run.Reward(false)} CR";
        wager.text = $"UP TO {run.Reward(true)} CR";
        odds.text = $"Win 2-0 for double pay. A 2-1 win pays {run.Reward(false) / 2} CR.";
        gun.text = run.Gun;
        skill.text = run.QuickHands ? "QUICK HANDS" : "STIM INJECTOR";
        back.text = run.Stage == 1 ? "BACK TO LOADOUT" : "ABANDON RUN";
        route.SetActive(run.Stage == 1);
        shop.SetActive(run.Stage > 1);
        for (int i = 0; i < items.Length; i++)
        {
            bool owned = run.Owned(i);
            items[i].interactable = !owned && run.Credits >= BountyRun.Price(i);
            costs[i].text = owned ? "EQUIPPED" : $"{BountyRun.Price(i)} CR";
            costs[i].color = items[i].interactable ? Amber : Ash;
        }
        if (opening || EventSystem.current && !EventSystem.current.currentSelectedGameObject) fixedPay.Select();
    }

    void Present(BountyRun run, bool done)
    {
        Display(menu);
        levels.SetActive(!done && run.Stage == 1);
        contracts.SetActive(!done);
        summary.SetActive(done);
        portrait.texture = portraits[run.Stage - 1];
        rival.text = run.Rival;
        station.text = run.Station;
        bank.text = done ? "RUN REPORT" : run.Stage == 1 ? $"BANK     /     {run.Credits} CR"
            : $"+{run.LastReward} CR     /     BANK   {run.Credits} CR";
    }

    internal void Result(BountyRun run)
    {
        Present(run, true);
        stamp.text = run.Cleared ? "BOUNTY CLAIMED" : "STILL AT LARGE";
        verdict.text = run.Cleared ? "RUN COMPLETE" : "RUN FAILED";
        record.text = $"{(run.Cleared ? 3 : run.Stage - 1)} / 3  CONTRACTS     /     {run.Earned} CR EARNED";
        totals.text = $"{run.Wins} - {run.Losses}\n{run.Rounds}\n{run.Shots} / {run.Hits}\n{run.Headshots}\n{(int)run.Seconds / 60}:{(int)run.Seconds % 60:00}";
        score.text = $"{run.Credits} CR";
        best.text = $"BEST ON {(run.Loadout.Easy ? "EASY" : "STANDARD")}     /     {run.Best} CR";
        back.text = "DUEL LOADOUT";
        replay.Select();
    }

    internal void Ride(BountyRun run, float progress)
    {
        if (!lift.activeInHierarchy)
        {
            Display(lift);
            destination.text = run.Cleared ? "THE SUMMIT" : run.Station;
            ascent.text = run.Cleared ? "ALL BOUNTIES CLAIMED" : $"STOP  0{run.Stage}   /   03       {run.Rival}";
        }
        float reveal = Mathf.SmoothStep(0, 1, progress * 5);
        liftFade.alpha = reveal * Mathf.Clamp01((1 - progress) * 7);
        destination.rectTransform.anchoredPosition = new Vector2(28, -54 - 22 * (1 - reveal));
        liftProgress.sizeDelta = new Vector2(659 * Mathf.Clamp01(progress), 4);
    }

    internal void ConfirmExit()
    {
        Display(confirm);
        cancel.Select();
    }

    void Display(GameObject visible)
    {
        menu.SetActive(visible == menu);
        confirm.SetActive(visible == confirm);
        lift.SetActive(visible == lift);
        overlay.SetActive(true);
    }
}

internal abstract class MenuDisplay : MonoBehaviour
{
    protected static readonly Color Ink = new Color32(14, 23, 31, 255);
    protected static readonly Color Slate = new Color32(35, 49, 61, 255);
    protected static readonly Color Amber = new Color32(255, 180, 77, 255);
    protected static readonly Color Ivory = new Color32(255, 243, 219, 255);
    protected static readonly Color Ash = new Color32(192, 207, 216, 255);

    internal System.Action<string> Choose { get; set; }
    TMP_FontAsset face, body;
    protected Texture2D[] portraits;
    protected GameObject overlay, menu;

    protected EventSystem MakeOverlay(LoadoutScreen loadout, string display)
    {
        var armory = loadout.transform.Find("Armory");
        face = armory.Find("Header/Game").GetComponent<TextMeshProUGUI>().font;
        body = armory.Find("Shared equipment/Skill effect").GetComponent<TextMeshProUGUI>().font;
        overlay = new GameObject(display, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        overlay.SetActive(false);
        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;
        var scale = overlay.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1440, 810);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        // The loadout and its input module are inactive on these screens.
        var events = Instantiate(loadout.GetComponentInChildren<EventSystem>(true), overlay.transform, false);
        events.firstSelectedGameObject = null;
        return events;
    }

    protected RectTransform MakePage(LoadoutScreen loadout, Texture2D[] art, string display, string title,
        out TextMeshProUGUI heading)
    {
        portraits = art;
        MakeOverlay(loadout, display);
        var armory = loadout.transform.Find("Armory");
        var backdrop = Layer(title, Ink);
        menu = backdrop.gameObject;
        var page = Center(backdrop);
        var dusk = Instantiate(armory.Find("Canyon").GetComponent<RawImage>(), page, false);
        dusk.color = new Color(.8f, .8f, .8f);
        var brand = Instantiate(armory.Find("Header"), page, false);
        brand.Find("Section").GetComponent<TextMeshProUGUI>().text = title;
        var board = brand.Find("board");
        if (board) board.gameObject.SetActive(false);
        heading = brand.Find("Match").GetComponent<TextMeshProUGUI>();
        heading.color = Amber;
        heading.fontSize = 23;
        return page;
    }

    internal void Hide() => overlay.SetActive(false);

    protected void ExitButtons(RectTransform parent, float x, float y, float width)
    {
        float w = (width - 12) / 2;
        Label(Key(parent, "mainMenu", x, y, w, 64, Slate).transform, "MAIN MENU", 20, 0, w - 40, 64, 23, Ivory);
        Label(Key(parent, "exitGame", x + w + 12, y, w, 64, Slate, Quit).transform, "EXIT GAME", 20, 0, w - 40, 64, 23, Ivory);

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    protected RectTransform Layer(string title, Color tint)
    {
        var rect = Rect(overlay.transform, title, 0, 0, 0, 0);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = rect.gameObject.AddComponent<Image>();
        image.color = tint;
        return rect;
    }

    protected static RectTransform Center(RectTransform parent)
    {
        var rect = Rect(parent, "Layout", -720, -405, 1440, 810);
        rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
        return rect;
    }

    protected static RectTransform Rect(Transform parent, string title, float x, float y, float width, float height)
    {
        var rect = (RectTransform)new GameObject(title, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, -y);
        return rect;
    }

    protected static RectTransform Box(Transform parent, float x, float y, float width, float height, Color tint)
    {
        var rect = Rect(parent, "Plate", x, y, width, height);
        var image = rect.gameObject.AddComponent<Image>();
        image.raycastTarget = false;
        image.color = tint;
        return rect;
    }

    protected static RawImage Picture(Transform parent, float x, float y, float width, float height, Texture2D texture)
    {
        var picture = Rect(parent, "Portrait", x, y, width, height).gameObject.AddComponent<RawImage>();
        picture.texture = texture;
        picture.raycastTarget = false;
        return picture;
    }

    protected TextMeshProUGUI Label(Transform parent, string text, float x, float y, float width, float height, int size, Color tint,
        bool right = false, bool prose = false)
    {
        var label = Rect(parent, "Caption", x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = prose ? body : face;
        label.fontSize = size;
        label.alignment = right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.color = tint;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    protected Button Key(Transform parent, string action, float x, float y, float width, float height, Color color,
        UnityAction click = null)
    {
        var rect = Box(parent, x, y, width, height, color);
        rect.name = action;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        button.targetGraphic.raycastTarget = true;
        var colors = button.colors;
        colors.highlightedColor = new Color(1.48f, 1.48f, 1.48f);
        colors.selectedColor = new Color(1.21f, 1.21f, 1.21f);
        colors.pressedColor = new Color(.8f, .8f, .8f);
        colors.disabledColor = new Color(.62f, .62f, .62f);
        colors.fadeDuration = .08f;
        button.colors = colors;
        button.onClick.AddListener(click ?? (() => Choose(action)));
        return button;
    }

    protected static void Arrow(Transform parent, float x, float y, Color tint)
    {
        Box(parent, x, y - 10, 4, 16, tint).localRotation = Quaternion.Euler(0, 0, 45);
        Box(parent, x + 11, y + 1, 4, 16, tint).localRotation = Quaternion.Euler(0, 0, -45);
    }
}
