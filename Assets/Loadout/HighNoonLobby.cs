using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Halfstep;

internal sealed class HighNoonLobby : MenuDisplay
{
    static readonly Color Mint = new Color32(123, 236, 208, 255);
    GameObject setup, room, confirm;
    TMP_InputField callsign, invite, endpoint;
    TextMeshProUGUI heading, message, back, roomCode, copied, series, settings, readyText;
    Button jack, sable, create, join, ready, resume;
    RawImage portrait;
    readonly Button[] options = new Button[3];
    readonly GameObject[] arrows = new GameObject[3];
    readonly TextMeshProUGUI[] values = new TextMeshProUGUI[3];
    readonly RawImage[] photos = new RawImage[2];
    readonly TextMeshProUGUI[] names = new TextMeshProUGUI[2], states = new TextMeshProUGUI[2];
    float copiedUntil;
    bool readyReset;
    int displayedPing;
    (int Wins, int Losses) displayedSeries;

    internal string PlayerName => string.IsNullOrWhiteSpace(callsign.text) ? "Gunslinger" : callsign.text.Trim();
    internal string Relay => endpoint.text.Trim();
    internal string Code => invite.text.ToUpperInvariant();
    internal bool Sable { get; private set; }
    internal bool Editing => callsign.isFocused || invite.isFocused || endpoint.isFocused;

    internal void Init(LoadoutScreen loadout, Texture2D[] posters)
    {
        var page = MakePage(loadout, posters, "High Noon display", "HIGH NOON", out heading);
        var header = loadout.transform.Find("Armory/Header");
        var entry = Key(header, "noon", 802, 1, 214, 52, Slate);
        Label(entry.transform, "HIGH NOON", 20, 0, 157, 52, 23, Ivory);
        Arrow(entry.transform, 185, 26, Amber);
        var format = header.Find("Match").GetComponent<TextMeshProUGUI>();
        format.rectTransform.sizeDelta = new Vector2(284, 54);
        format.rectTransform.anchoredPosition = new Vector2(1174, -27);
        format.enableAutoSizing = true;
        format.fontSizeMin = 16;
        format.fontSizeMax = 18;

        MakeSetup(page);
        MakeRoom(page);
        back = Label(Key(page, "back", 62, 740, 284, 50, Slate).transform, "", 20, 0, 244, 50, 19, Ivory);
        message = Label(page, "", 370, 732, 1008, 66, 20, Ash, true, true);
        message.richText = false;
        message.textWrappingMode = TextWrappingModes.Normal;
        message.overflowMode = TextOverflowModes.Ellipsis;
        MakeConfirmation();
    }

    void MakeSetup(Transform page)
    {
        var panel = Rect(page, "Connect", 0, 0, 1440, 810);
        setup = panel.gameObject;
        portrait = Picture(panel, 62, 127, 704, 396, portraits[0]);
        Box(panel, 62, 127, 704, 4, Amber);
        Label(Box(panel, 62, 131, 197, 40, Ink), "YOUR FIGHTER", 18, 0, 165, 40, 18, Amber);
        jack = Key(panel, "jack", 62, 535, 346, 68, Slate, () => SelectFighter(false));
        sable = Key(panel, "sable", 420, 535, 346, 68, Slate, () => SelectFighter(true));
        Label(jack.transform, "RUST JACK", 20, 0, 306, 68, 23, Ivory);
        Label(sable.transform, "SABLE", 20, 0, 306, 68, 23, Ivory);
        Label(panel, "YOUR NAME", 62, 615, 340, 38, 19, Amber);
        Label(panel, "UP TO 12 CHARACTERS", 402, 615, 364, 38, 17, Ash, true);
        callsign = Field(panel, "callsign", "Gunslinger", 62, 657, 704, 12);
        callsign.onValidateInput = (_, _, c) => char.IsAsciiLetterOrDigit(c) || c is ' ' or '-' or '_' ? c : '\0';

        Label(panel, "PRIVATE DUEL", 798, 117, 580, 68, 44, Ivory);
        Label(panel, "The host sets the weapon, skill and shields for both fighters.", 798, 181, 580, 32, 20, Ash, prose: true);
        create = Key(panel, "create", 798, 232, 580, 78, Amber);
        Label(create.transform, "HOST A ROOM", 22, 0, 460, 78, 28, Ink);
        Arrow(create.transform, 546, 39, Ink);
        Label(panel, "OR ENTER A ROOM CODE", 798, 339, 580, 40, 19, Amber);
        invite = Field(panel, "invite", "6 characters", 798, 384, 340, 6);
        invite.onValidateInput = (_, _, c) => char.IsAsciiLetterOrDigit(c) ? char.ToUpperInvariant(c) : '\0';
        join = Key(panel, "join", 1150, 384, 228, 64, Slate);
        Label(join.transform, "JOIN", 22, 0, 145, 64, 23, Ivory);
        Arrow(join.transform, 196, 32, Amber);
        invite.onValueChanged.AddListener(code => join.interactable = code.Length == 6);
        Box(panel, 798, 489, 580, 2, Slate);
        Label(panel, "RELAY ADDRESS", 798, 516, 380, 40, 19, Amber);
        Label(panel, "OPTIONAL", 1178, 516, 200, 40, 17, Ash, true);
        endpoint = Field(panel, "relay", "Local network", 798, 561, 580, 256);
        Label(panel, "On the same network? Leave this blank.\nFor online play, both players use the same relay URL.", 798, 637, 580, 78, 19, Ash, prose: true);
    }

    TMP_InputField Field(Transform panel, string title, string hint, int x, int y, int width, int limit)
    {
        var field = Box(panel, x, y, width, 64, Slate);
        field.name = title;
        var viewport = Rect(field, "Viewport", 18, 0, width - 36, 64);
        viewport.gameObject.AddComponent<RectMask2D>();
        var input = field.gameObject.AddComponent<TMP_InputField>();
        input.targetGraphic = field.GetComponent<Image>();
        input.targetGraphic.raycastTarget = true;
        input.textViewport = viewport;
        input.textComponent = Label(viewport, "", 0, 0, width - 36, 64, 23, Ivory, prose: true);
        var placeholder = Label(viewport, hint, 0, 0, width - 36, 64, 21, Ash, prose: true);
        // TMP's geometry alignment centers the caret on the top-left pivot of our labels.
        input.textComponent.alignment = placeholder.alignment = TextAlignmentOptions.Left;
        input.placeholder = placeholder;
        input.richText = false;
        input.characterLimit = limit;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.customCaretColor = true;
        input.caretColor = Amber;
        input.caretWidth = 2;
        return input;
    }

    void MakeRoom(Transform page)
    {
        var panel = Rect(page, "Room", 0, 0, 1440, 810);
        room = panel.gameObject;
        for (int i = 0; i < 2; i++)
        {
            int x = 62 + i * 358;
            Box(panel, x, 127, 346, 467, Ink);
            photos[i] = Picture(panel, x, 131, 346, 336, portraits[i]);
            photos[i].uvRect = new Rect(.21f, 0, .58f, 1);
            Box(panel, x, 127, 346, 4, i == 0 ? Amber : Ash);
            Label(Box(panel, x, 131, 135, 40, Ink), i == 0 ? "YOU" : "RIVAL", 18, 0, 104, 40, 18, i == 0 ? Amber : Ash);
            names[i] = Label(panel, "", x + 19, 474, 308, 60, 33, Ivory);
            names[i].richText = false;
            names[i].enableAutoSizing = true;
            names[i].fontSizeMin = 19;
            names[i].fontSizeMax = 33;
            states[i] = Label(panel, "", x + 19, 537, 308, 42, 19, Ash);
        }
        var score = Box(panel, 62, 610, 704, 111, Slate);
        Label(score, "SERIES   /   MATCH WINS", 20, 0, 380, 111, 21, Ash);
        series = Label(score, "", 402, 0, 282, 111, 54, Ivory, true);

        Label(panel, "ROOM CODE", 798, 117, 580, 42, 20, Amber);
        roomCode = Label(panel, "", 795, 157, 340, 89, 59, Ivory);
        roomCode.characterSpacing = 6;
        copied = Label(Key(panel, "copy", 1150, 169, 228, 64, Slate, Copy).transform, "", 22, 0, 192, 64, 22, Ivory);
        settings = Label(panel, "", 798, 269, 580, 40, 19, Amber);
        string[] actions = ["weapon", "skill", "shield"];
        for (int i = 0; i < options.Length; i++)
        {
            var key = options[i] = Key(panel, actions[i], 798, 318 + 92 * i, 580, 80, Slate);
            Label(key.transform, i == 2 ? "SHIELDS" : actions[i].ToUpperInvariant(), 22, 0, 170, 80, 19, Ash);
            values[i] = Label(key.transform, "", 202, 0, 315, 80, 24, Ivory, true);
            var arrow = Rect(key.transform, "Edit", 547, 40, 0, 0);
            arrows[i] = arrow.gameObject;
            Arrow(arrow, 0, 0, Amber);
        }
        ready = Key(panel, "ready", 798, 618, 580, 103, Amber);
        readyText = Label(ready.transform, "", 22, 0, 490, 103, 30, Ink);
        Arrow(ready.transform, 544, 51, Ink);
    }

    void MakeConfirmation()
    {
        var layer = Layer("Leave High Noon", new Color32(9, 15, 20, 200));
        confirm = layer.gameObject;
        var card = Box(Center(layer), 400, 250, 640, 310, Ink);
        Box(card, 0, 0, 640, 4, Amber);
        Label(card, "HIGH NOON", 36, 22, 568, 40, 22, Amber);
        Label(card, "LEAVE DUEL?", 36, 62, 568, 80, 52, Ivory);
        Label(card, "The duel continues while you decide.", 36, 146, 568, 38, 20, Ash, prose: true);
        resume = Key(card, "resume", 36, 211, 278, 64, Amber);
        Label(resume.transform, "RESUME", 22, 0, 234, 64, 23, Ink);
        Label(Key(card, "back", 326, 211, 278, 64, Slate).transform, "LEAVE DUEL", 22, 0, 234, 64, 23, Ivory);
    }

    void SelectFighter(bool useSable)
    {
        Sable = useSable;
        portrait.texture = portraits[Sable ? 1 : 0];
        jack.image.color = Sable ? Slate : Amber;
        sable.image.color = Sable ? Amber : Slate;
        jack.GetComponentInChildren<TMP_Text>(true).color = Sable ? Ivory : Ink;
        sable.GetComponentInChildren<TMP_Text>(true).color = Sable ? Ink : Ivory;
    }

    void Copy()
    {
        GUIUtility.systemCopyBuffer = roomCode.text;
        copiedUntil = Time.unscaledTime + 1.5f;
    }

    void Display(GameObject panel)
    {
        setup.SetActive(panel == setup);
        room.SetActive(panel == room);
        menu.SetActive(panel != confirm);
        confirm.SetActive(panel == confirm);
        overlay.SetActive(true);
    }

    internal void Open(bool sable, string relay = null, string message = null)
    {
        SelectFighter(sable);
        if (relay != null) endpoint.text = relay;
        callsign.interactable = invite.interactable = endpoint.interactable = true;
        jack.interactable = this.sable.interactable = create.interactable = true;
        join.interactable = Code.Length == 6;
        heading.text = "PRIVATE   /   FIRST TO 3";
        this.message.text = message ?? "";
        back.text = "BACK TO LOADOUT";
        Display(setup);
        create.Select();
    }

    internal void Wait(string status)
    {
        callsign.interactable = invite.interactable = endpoint.interactable = false;
        jack.interactable = sable.interactable = create.interactable = join.interactable = false;
        message.text = status;
        back.text = "CANCEL";
    }

    internal void RequireReady() => readyReset = true;

    internal void Room(string code, bool host, string peer, bool peerSable, bool ready, bool peerReady,
        Tuning gear, int wins, int losses, int pingMs)
    {
        bool connected = !string.IsNullOrEmpty(peer);
        bool opening = !room.activeInHierarchy;
        if (opening)
        {
            copiedUntil = 0;
            Display(room);
        }
        int ping = connected ? pingMs : -1;
        if (opening || ping != displayedPing)
        {
            displayedPing = ping;
            string mode = Relay.Length == 0 ? "LAN" : "ONLINE";
            heading.text = ping < 0 ? mode : $"{mode}    /    {ping} MS";
        }
        roomCode.text = code;
        copied.text = Time.unscaledTime < copiedUntil ? "COPIED" : "COPY CODE";
        photos[0].texture = portraits[Sable ? 1 : 0];
        photos[1].texture = connected ? portraits[peerSable ? 1 : 0] : null;
        photos[1].color = connected ? Color.white : Slate;
        names[0].text = PlayerName;
        names[1].text = connected ? peer : "OPEN SLOT";
        states[0].text = ready ? "READY" : "NOT READY";
        states[1].text = !connected ? "WAITING FOR RIVAL" : peerReady ? "READY" : "NOT READY";
        states[0].color = ready ? Mint : Ash;
        states[1].color = connected && peerReady ? Mint : Ash;
        if (opening || displayedSeries != (wins, losses))
        {
            displayedSeries = (wins, losses);
            series.text = $"{wins}   -   {losses}";
        }
        bool editable = host && !ready;
        settings.text = !host ? "BOTH FIGHTERS   /   SET BY HOST" :
            ready ? "BOTH FIGHTERS   /   CANCEL READY TO EDIT" : "BOTH FIGHTERS   /   YOU SET THE RULES";
        if (opening || ready) readyReset = false;
        SetOption(0, gear.RotateWeapons ? "ROTATION" : gear.Gun switch
        {
            Weapon.Pistol => "SIDEWINDER",
            Weapon.Revolver => "LONGSPUR",
            _ => "RATTLER"
        });
        SetOption(1, gear.QuickHands ? "QUICK HANDS" : "STIM INJECTOR");
        SetOption(2, gear.shields ? "ON FOR BOTH" : "OFF FOR BOTH");
        this.ready.interactable = connected;
        readyText.text = !connected ? "WAITING FOR RIVAL" : ready ? "CANCEL READY" : wins + losses > 0 ? "REMATCH" : "READY UP";
        back.text = "LEAVE ROOM";
        message.text = !connected ? "Share the room code with a friend." :
            readyReset ? "The host updated the rules. Check them and ready up again." :
            host && peerReady ? "Changing a rule will reset your rival's ready status." :
            "The duel starts when both players are ready.";
        if (opening && connected) this.ready.Select();

        void SetOption(int i, string value)
        {
            if (options[i].interactable != editable)
            {
                options[i].interactable = editable;
                arrows[i].SetActive(editable);
            }
            if (opening || ready) values[i].color = Ivory;
            else if (!host && values[i].text != value) values[i].color = Amber;
            values[i].text = value;
        }
    }

    internal void ConfirmLeave()
    {
        Display(confirm);
        resume.Select();
    }
}
