using UnityEngine;
using UnityEngine.InputSystem;
using Aim = System.Numerics.Vector3;

namespace Halfstep;

[RequireComponent(typeof(DuelAudio), typeof(DuelHud))]
public sealed partial class Duel : MonoBehaviour
{
    [SerializeField] DuelFighter player, bot;
    [SerializeField] DuelFighter sablePrefab;
    [SerializeField] LoadoutScreen loadoutPrefab;
    [SerializeField] RedrockStation stationPrefab;
    [SerializeField] internal Camera view;
    [SerializeField] Renderer[] lamps;
    [SerializeField] Material lit, dark;
    [SerializeField] float spacing = 6;
    [SerializeField] float sensitivity = .055f;
    [Tooltip("P01: keep the first-person pistol on the locked shot during commitment.")]
    [SerializeField] bool holdPistol = true;
    [Tooltip("P06: seconds each shot's tracer stays visible.")]
    [SerializeField] float tracerTime = .12f;
    [Tooltip("P14: blend fighter poses between combat ticks so movement is smooth at any frame rate.")]
    [SerializeField] bool smoothPoses = true;
    // The playtest harness reads and overrides these serialized settings by name.
#pragma warning disable CA1051
    public Tuning tuning = new();
    public float leanDistance = .47f, duckDistance = .52f;
    [Header("Bot")]
    [Tooltip("Seconds before the first raise of each round.")]
    [SerializeField] Vector2 thinkTime = new(.45f, 1.15f);
    [Tooltip("Seconds the bot waits when ready after recovering from a shot.")]
    [SerializeField] Vector2 followUpTime = new(.15f, .5f);
    [Tooltip("Chance to prepare a guard after taking a torso hit.")]
    [SerializeField, Range(0, 1)] float torsoGuardChance = 1f / 3;
    [Tooltip("P22: minimum sideways shift between lock and fire, in step lengths.")]
    [SerializeField, Range(0, 2)] float evasionThreshold = .09f;
    [Tooltip("P25: consecutive early defenses before the bot bluffs. Zero disables bot feints.")]
    [SerializeField, Min(0)] int feintAfter = 2;
    [Tooltip("P22: in free movement, chance to aim lower on the next shot after a shift or duck.")]
    [SerializeField, Range(0, 1)] float lowAimChance = .5f;
    [Tooltip("Meters below eye level for a low follow-up or below standing eye level against an early duck.")]
    public float lowAimDrop = .55f;
    [Tooltip("Chance to aim an ordinary shot at eye level. Otherwise the bot aims chestAimDrop lower.")]
    [SerializeField, Range(0, 1)] float headAimChance = .4f;
    [Tooltip("Meters below eye level for an ordinary chest shot.")]
    [SerializeField] float chestAimDrop = .36f;
    [Tooltip("The shotgun gets no headshot bonus. Aim for the widest part of the torso.")]
    [SerializeField] float shotgunAimDrop = .42f;
    [Tooltip("How long the bot holds A/D as a fraction of the center-to-edge travel time.")]
    [SerializeField] Vector2 strafeDuration = new(.5f, 1f);
    [Tooltip("P26: chance of adding a lean to a sideways defense. Half of those keep the feet planted.")]
    [SerializeField, Range(0, 1)] float leanChance = .6f;
    [Tooltip("Seconds from the player's commit glint to the bot's dodge, min to max (P08).")]
    public Vector2 reaction = new(.2f, .3f);
    [Tooltip("Base chance to dodge on the raise instead of waiting for the glint.")]
    [Range(0, 1)] public float guessChance = .2f;
    [Tooltip("Seconds from the start of the player's raise to a guessed dodge.")]
    [SerializeField] float guessTime = .32f;
    [Range(0, 1)] public float duckChance = .68f;
    [Tooltip("P10: once the player repeats a dodge this many times, the bot aims its next shot where that dodge puts their head. 0 turns it off.")]
    public int readAfter = 2;
    [Tooltip("P20: in free movement, once the player answers the same situation (where they stand plus their previous answer) the same way this many times, the bot aims for that answer: a lead or a duck. Replaces P10 in free movement. 0 turns it off.")]
    public int moveReadAfter = 2;
    [Header("Bot response to rapid fire (P30)")]
    [Tooltip("Seconds between player shots. Full response at X, normal at Y. Set both to zero to disable.")]
    public Vector2 rapidFireIntervals = new(1.22f, 1.64f);
    [SerializeField] Vector2 rapidFollowUpTime = new(0, .1f);
    [SerializeField, Range(0, 1)] float rapidDuckChance = .24f;
    [SerializeField, Range(0, 1)] float rapidGuessChance = .72f;
    [SerializeField, Min(0)] float rapidGuessTime = .24f;
    [Header("Easy bots")]
    [Tooltip("Maximum horizontal aiming error in metres, sampled once per shot.")]
    [SerializeField, Min(0)] float easyAimError = .38f;
    [SerializeField, Range(0, 1)] float easyAnticipation = .35f;
    [SerializeField, Min(0)] float easyExtraThinkTime = .2f;
    [Header("Sable")]
    [SerializeField] Vector2 openingDraw = new(.18f, .42f), pressureDraw = new(.025f, .18f);
    [SerializeField, Range(0, 1)] float crossingStride = .82f;
#pragma warning restore CA1051

    public DuelFighter Player => player;
    public DuelFighter Bot => bot;
    public bool Sable => bot.Sable;
    DuelFighter jack, sable;
    public DuelRules Rules { get; private set; }
    public bool Paused { get; private set; }
    internal bool SceneryPaused => Paused && !Rules.Finished && !InTransit;
    public bool Choosing => loadout && loadout.gameObject.activeSelf;
    public float RoundTime => Rules.RoundTime;
    public float MatchTime { get; private set; }
    internal bool ShowingFall => player.Falling || bot.Falling;
    internal float ResultAge { get; private set; }

    InputAction look, attack, feint, move, leanLeft, leanRight, cancel, toggleFootwork, toggleShield, toggleWeapon, toggleSkill, guard, skill;
    DuelAudio sound;
    DuelHud hud;
    InputAction choose;
    LoadoutScreen loadout;
    GraphicsMenu graphics;
    bool resumeAfterMenu, started, introduction;
    PauseMenu pauseMenu;
    string pauseAction;
    RedrockStation station;
    DuelEffects effects;
    internal bool Introducing => introduction && Rules.Countdown > RedrockStation.Reveal;
    HitZone[] playerZones, botZones;
    Command input;
    Vector2 angles, previousMove;
    float botShoot, botDodge, botHeight;
    float aimError;
    float botMove, botMoveLeft, botLeanLeft;
    bool botGuess, guardNext;
    int playerDodge, repeats, edgeResponse;
    readonly MoveRead moves = new();
    readonly FireRead fireRead = new();
    Vector3? predictedTarget;
    Vector3 center, eyeRest, playerEyeAtTick, botEyeAtTick;
    (float Step, float Lean, FootPose Feet) playerAtLock, botAtLock;
    float playerHeadAtRaise;
    int earlyDefenses;
    internal Vector3 PlayerAimAtLock { get; private set; }
    readonly Transform[] lanes = new Transform[3];
    float playerRaise, botRaise, playerKick, botKick;
    GameObject playerFlash, botFlash;
    const float GlintDepth = .02f;
    System.Func<bool, Aim, Part> trace;
    // P06, indexed 0 for the player's shot and 1 for the bot's.
    readonly LineRenderer[] tracers = new LineRenderer[2];
    readonly LineRenderer[,] spread = new LineRenderer[2, DuelRules.PelletCount - 1];
    readonly Vector3[] shotEnd = new Vector3[2];
    readonly bool[] shotDodged = new bool[2];
    readonly float[] tracerUntil = new float[2];
    readonly record struct FighterPose(float Step, float Lean, float Duck, float Raise, float Kick, float Guard, float Stim, FootPose Feet, float Chamber, float Reload)
    {
        public static FighterPose Lerp(FighterPose a, FighterPose b, float t) =>
            new(Mathf.Lerp(a.Step, b.Step, t), Mathf.Lerp(a.Lean, b.Lean, t), Mathf.Lerp(a.Duck, b.Duck, t),
                Mathf.Lerp(a.Raise, b.Raise, t), Mathf.Lerp(a.Kick, b.Kick, t), Mathf.Lerp(a.Guard, b.Guard, t),
                Mathf.Lerp(a.Stim, b.Stim, t), FootPose.Lerp(a.Feet, b.Feet, t), Mathf.Lerp(a.Chamber, b.Chamber, t),
                b.Reload == 0 ? 0 : Mathf.Lerp(a.Reload, b.Reload, t));
    }
    (FighterPose Player, FighterPose Bot) previousPose, currentPose;
    float snapTime;
    int lights;

    void Start()
    {
        look = InputSystem.actions.FindAction("Player/Look", true);
        attack = InputSystem.actions.FindAction("Player/Attack", true);
        feint = InputSystem.actions.FindAction("Player/Feint", true);
        move = InputSystem.actions.FindAction("Player/Move", true);
        leanLeft = InputSystem.actions.FindAction("Player/LeanLeft", true);
        leanRight = InputSystem.actions.FindAction("Player/LeanRight", true);
        cancel = InputSystem.actions.FindAction("UI/Cancel", true);
        toggleFootwork = InputSystem.actions.FindAction("Player/ToggleFootwork", true);
        toggleShield = InputSystem.actions.FindAction("Player/ToggleShield", true);
        toggleWeapon = InputSystem.actions.FindAction("Player/ToggleWeapon", true);
        toggleSkill = InputSystem.actions.FindAction("Player/ToggleSkill", true);
        choose = InputSystem.actions.FindAction("Player/Loadout", true);
        guard = InputSystem.actions.FindAction("Player/Guard", true);
        skill = InputSystem.actions.FindAction("Player/Interact", true);
        center = player.transform.position;
        sound = GetComponent<DuelAudio>();
        hud = GetComponent<DuelHud>();
        jack = bot;
        playerZones = player.GetComponentsInChildren<HitZone>();
        botZones = bot.GetComponentsInChildren<HitZone>();
        view.transform.SetParent(player.Eye, false);
        view.transform.localPosition = Vector3.zero;
        player.SetFirstPerson(view.transform);
        playerFlash = LitShape(PrimitiveType.Sphere, "Commit glint", player.muzzle, .011f);
        botFlash = LitShape(PrimitiveType.Sphere, "Commit glint", view.transform, .085f * GlintDepth);
        botFlash.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for (int i = 0; i < lanes.Length; i++)
            lanes[i] = LitShape(PrimitiveType.Cube, "Step mark").transform;
        for (int i = 0; i < 2; i++)
        {
            tracers[i] = new GameObject("Shot tracer").AddComponent<LineRenderer>();
            tracers[i].sharedMaterial = lit;
            tracers[i].startWidth = .012f;
            tracers[i].endWidth = .004f;
            tracers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tracers[i].enabled = false;
            for (int j = 0; j < DuelRules.PelletCount - 1; j++)
            {
                var pellet = Instantiate(tracers[i]);
                pellet.name = "Pellet tracer";
                pellet.startWidth = .003f;
                pellet.endWidth = .001f;
                spread[i, j] = pellet;
            }
        }
        station = Instantiate(stationPrefab);
        effects = gameObject.AddComponent<DuelEffects>();
        trace = Trace;
        tuning.Easy = PlayerPrefs.GetInt(EasyPreference) == 1;
        Rules = new DuelRules(tuning);
        loadout = Instantiate(loadoutPrefab);
        InitBounties();
        OpenLoadout();
        InitHighNoon();
        graphics = loadout.gameObject.AddComponent<GraphicsMenu>();
        graphics.Init(view, station);
        if (Debug.isDebugBuild)
        {
            shiftDisplay = gameObject.AddComponent<ShiftDisplay>();
            shiftDisplay.Init(loadout);
            shiftDisplay.Choose = action => shiftAction = action;
        }
        pauseMenu = gameObject.AddComponent<PauseMenu>();
        pauseMenu.Init(loadout);
        pauseMenu.Choose = action => pauseAction = action;
    }

    void OnDestroy()
    {
        link?.Dispose();
        claw?.Dispose();
    }

    GameObject LitShape(PrimitiveType type, string name, Transform parent = null, float size = 1)
    {
        var shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        Destroy(shape.GetComponent<Collider>());
        shape.transform.SetParent(parent, false);
        shape.transform.localScale = Vector3.one * size;
        shape.GetComponent<Renderer>().sharedMaterial = lit;
        return shape;
    }

    void Focus(bool active)
    {
        if (pauseMenu) pauseMenu.Hide();
        pauseAction = null;
        Paused = !active;
        if (!active) Rules.Player.CancelQueuedFire();
        input = default;
        Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !active;
        if (active && shift == null) AimCamera();
    }

    // P20: the bot's read of free movement lasts across rematches, like a person learning an opponent.
    // Switching a playtest mode starts it fresh.
    public void ForgetPlayer() => moves.Reset();

    const string EasyPreference = "Halfstep.Easy";

    static void RememberDifficulty(bool easy)
    {
        int value = easy ? 1 : 0;
        if (PlayerPrefs.GetInt(EasyPreference) == value) return;
        PlayerPrefs.SetInt(EasyPreference, value);
        PlayerPrefs.Save();
    }

    public void OpenLoadout()
    {
        resumeAfterMenu = !Paused;
        Focus(false);
        hud.SetVisible(false);
        loadout.Open(tuning, started, Sable);
    }

    void SelectRival(bool useSable)
        => SelectOpponent(useSable ? 2 : 1);

    void SelectOpponent(int rival)
    {
        if (rival == 2 && !sable)
        {
            sable = Instantiate(sablePrefab, jack.transform.position, jack.transform.rotation);
            sable.Sable = true;
        }
        if (rival == 3 && !warden)
        {
            warden = Instantiate(wardenPrefab, jack.transform.position, jack.transform.rotation);
            warden.Warden = true;
        }
        var target = rival switch { 2 => sable, 3 => warden, _ => jack };
        if (bot == target) return;
        bot.gameObject.SetActive(false);
        bot = target;
        bot.gameObject.SetActive(true);
        botZones = bot.GetComponentsInChildren<HitZone>();
        ForgetPlayer();
    }

    void CloseLoadout()
    {
        loadout.gameObject.SetActive(false);
        hud.SetVisible(true);
    }

    public void Restart()
    {
        if (Choosing) CloseLoadout();
        started = true;
        station.RepairDial();
        Rules.Reset();
        MatchTime = 0;
        playerDodge = repeats = edgeResponse = 0;
        PrepareRound();
    }

    public void NextRound()
    {
        if (Rules.NextRound()) PrepareRound();
    }

    void PrepareRound()
    {
        ResultAge = 0;
        player.Equip(tuning.Gun);
        bot.Equip(tuning.Gun);
        playerFlash.transform.localPosition = tuning.Gun switch
        {
            Weapon.Revolver => new(0, .029f, -.039f),
            Weapon.Shotgun => new(0, .033f, -.033f),
            _ => new(0, .021f, -.042f)
        };
        playerRaise = botRaise = playerKick = botKick = 0;
        botDodge = float.PositiveInfinity;
        botMove = botMoveLeft = botLeanLeft = 0;
        guardNext = false;
        earlyDefenses = 0;
        fireRead.Reset();
        playerAtLock = botAtLock = default;
        previousMove = default;
        tracerUntil[0] = tracerUntil[1] = 0;
        player.React(Part.Miss, default, false);
        bot.React(Part.Miss, default, false);
        introduction = false;
        effects.Clear();
        for (int i = 0; i < 2; i++) HideTracers(i);
        NextTarget(Sable ? openingDraw : thinkTime);
        for (int i = 0; i < lanes.Length; i++)
        {
            lanes[i].gameObject.SetActive(tuning.footwork == Footwork.Steps);
            lanes[i].position = center + new Vector3((i - 1) * leanDistance, .006f, spacing - .4f);
            lanes[i].localScale = new Vector3(leanDistance * .55f, .01f, .045f);
        }
        angles = Vector2.zero; // Level with the rival's eyes, so the default aim beats no dodge (P07).
        Pose();
        Snapshot();
        previousPose = currentPose;
        eyeRest = player.Eye.position - player.transform.position;
        bot.FaceOff(Rules.Countdown); // Update may have posed this frame already.
        playerFlash.SetActive(false);
        botFlash.SetActive(false);
        SetLamps(lamps.Length);
        hud.ResetFeedback();
        Focus(true);
    }

    void HideTracers(int i)
    {
        tracers[i].enabled = false;
        for (int j = 0; j < DuelRules.PelletCount - 1; j++) spread[i, j].enabled = false;
    }

    void AimCamera()
    {
        view.transform.rotation = Quaternion.Euler(angles.x, angles.y, 0);
        input.Aim = view.transform.forward.ToAim();
    }

    void LateUpdate()
    {
        pauseMenu.Show(Paused && !privateRoom && !Rules.Finished && (hud.enabled || shift is { Finished: false }));
        station.Present(this);
        // Keep the glint's projected size and muzzle alignment even behind a raised barrel.
        if (botFlash.activeSelf)
            botFlash.transform.position = Vector3.Lerp(view.transform.position, bot.muzzle.position, GlintDepth);
    }

    void Update()
    {
        // Consume the menu click even when press and release arrive in one frame.
        if (pauseAction != null)
        {
            if (pauseAction == "resume") Focus(true);
            else if (OnShift) ExitShift();
            else if (Run != null) ConfirmExitRun();
            else OpenLoadout();
            return;
        }
        if (Choosing && graphics.HandleMenu(cancel.WasPressedThisFrame())) return;
        if (UpdateHighNoon() || UpdateBounties() || UpdateShift()) return;
        if (Choosing)
        {
            if (loadout.Confirmed)
            {
                if (tuning.ApplyLoadout(loadout.Choice)) ForgetPlayer();
                RememberDifficulty(tuning.Easy);
                SelectRival(loadout.Sable);
                Restart();
                introduction = true;
            }
            else if (started && (loadout.Cancelled || cancel.WasPressedThisFrame() || choose.WasPressedThisFrame()))
            {
                CloseLoadout();
                Focus(resumeAfterMenu);
            }
            else loadout.Shortcuts(toggleWeapon.WasPressedThisFrame(), toggleSkill.WasPressedThisFrame(), toggleShield.WasPressedThisFrame());
            return;
        }
        if (!Online && choose.WasPressedThisFrame())
        {
            OpenLoadout();
            return;
        }
        float dt = Paused && !Rules.Finished ? 0 : Time.deltaTime;
        bool reacting = player.AdvanceReaction(dt) | bot.AdvanceReaction(dt);
        if (smoothPoses || Online) PoseBetweenTicks();
        else if (reacting || Rules.Finished) Pose();
        if (Rules.Countdown > 0) bot.FaceOff(Rules.Countdown, Introducing);
        effects.Advance(dt);
        for (int i = 0; i < 2; i++)
            if (tracers[i].enabled && Time.time > tracerUntil[i]) HideTracers(i);
        bool click = attack.WasPressedThisFrame();
        bool switchSteps = toggleFootwork.WasPressedThisFrame();
        bool switchShield = toggleShield.WasPressedThisFrame();
        bool switchWeapon = toggleWeapon.WasPressedThisFrame();
        bool switchSkill = toggleSkill.WasPressedThisFrame();
        if (!Online && Run == null && !OnShift && (switchSteps || switchShield || switchWeapon || switchSkill))
        {
            if (switchSteps)
                tuning.footwork = tuning.footwork switch
                {
                    Footwork.Strafe => Footwork.Steps,
                    Footwork.Steps => Footwork.Leans,
                    _ => Footwork.Strafe
                };
            if (switchShield) tuning.shields = !tuning.shields;
            if (switchWeapon) tuning.CycleWeapon();
            if (switchSkill) tuning.QuickHands = !tuning.QuickHands;
            ForgetPlayer();
            Restart();
            return;
        }
        if (Rules.Finished)
        {
            ResultAge += dt;
            if (ResultAge > .1f)
            {
                playerFlash.SetActive(false);
                botFlash.SetActive(false);
            }
            if (Rules.Player.HP > 0) player.Celebrate(ResultAge);
            if (Rules.Bot.HP > 0) bot.Celebrate(ResultAge);
            float direction = move.ReadValue<Vector2>().x;
            if (direction != 0 && direction * previousMove.x <= 0)
                hud.ChangePage(direction > 0 ? 1 : -1);
            previousMove.x = direction;
            if (!click) return;
            if (Online) NoonContinue();
            else if (Run != null) AdvanceBounty();
            else if (OnShift) Descend();
            else if (Rules.MatchFinished) Restart();
            else NextRound();
            return;
        }
        if (!Online && cancel.WasPressedThisFrame())
        {
            Focus(Paused);
            return;
        }
        if (Paused) return;
        if (Introducing)
        {
            if (click) introduction = false;
            return;
        }
        Vector2 delta = look.ReadValue<Vector2>() * sensitivity;
        angles.x = Mathf.Clamp(angles.x - delta.y, -13, 30);
        angles.y = Mathf.Clamp(angles.y + delta.x, -28, 28);
        AimCamera();
        if (holdPistol && LocalView.Phase == Phase.Commit)
            player.Hold(Quaternion.LookRotation(LocalView.Direction.ToUnity()));
        input.Fire |= click;
        input.Feint |= feint.WasPressedThisFrame();
        input.UseSkill |= skill.WasPressedThisFrame();
        input.Guard = guard.IsPressed();
        var movement = move.ReadValue<Vector2>();
        input.Move = movement.x;
        input.Lean = leanRight.ReadValue<float>() - leanLeft.ReadValue<float>();
        if (movement.y < 0 && previousMove.y >= 0) input.Dodge = 2;
        else if (tuning.footwork != Footwork.Strafe && movement.x * previousMove.x <= 0 && movement.x != 0)
            input.Dodge = movement.x > 0 ? 1 : -1;
        previousMove = movement;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused && Online) input = default;
        else if (!focused && !Application.isEditor && Rules is { Finished: false }) Focus(false);
        if (focused && Online && !leaving && !Rules.Finished) Focus(true);
    }

    void NextTarget(Vector2 delay)
    {
        botShoot = Random.Range(delay.x, delay.y);
        aimError = tuning.Easy ? Random.Range(-easyAimError, easyAimError) : 0;
        if (tuning.Easy) botShoot += easyExtraThinkTime;
        // Cross between shots so Sable can plant her feet before the direction locks.
        if (Sable && tuning.footwork == Footwork.Strafe && botMoveLeft <= 0)
        {
            botMove = Rules.Bot.Step >= 0 ? -1 : 1;
            botMoveLeft = tuning.strafeTime * crossingStride;
            botLeanLeft = 0;
        }
        float roll = Random.value;
        botHeight = tuning.Gun == Weapon.Shotgun ? shotgunAimDrop : roll < headAimChance ? 0 : chestAimDrop;
        predictedTarget = null;
    }

    public bool ShouldUseSkill(Fighter fighter, Fighter rival) => tuning.QuickHands
        ? !fighter.SkillUsed && fighter.Fired && (fighter.Phase == Phase.Reload || rival.HP <= tuning.Damage(Part.Torso))
        : rival.Fired && fighter.CanInject && tuning.stimHealth > 0 && fighter.HP <= tuning.hp - tuning.stimHealth;

    Command BotInput(float dt)
    {
        var command = new Command();
        var p = Rules.Player;
        var b = Rules.Bot;
        command.UseSkill = ShouldUseSkill(b, p);
        if (command.UseSkill && !tuning.QuickHands)
        {
            botDodge = float.PositiveInfinity;
            botMoveLeft = botLeanLeft = 0;
            return new Command { UseSkill = true };
        }
        command.Guard = tuning.shields && guardNext && b.CanGuard &&
            (p.Phase is Phase.Raise or Phase.Commit || bot.Warden && p.Phase == Phase.Feint && b.Guard > 0);
        if (command.Guard) botDodge = float.PositiveInfinity;
        if (!command.Guard && b.Guard == 0 && b.Phase == Phase.Ready && (botShoot -= dt) <= 0)
        {
            command.Feint = !b.FeintUsed && feintAfter > 0 && earlyDefenses >= feintAfter;
            command.Fire = !command.Feint;
            predictedTarget = null;
            int prediction = 0;
            if (p.Lane != 0 && edgeResponse != 0 && readAfter > 0)
                prediction = edgeResponse == 2 ? 2 : -p.Lane;
            else if (readAfter > 0 && repeats >= readAfter && tuning.footwork != Footwork.Strafe)
            {
                prediction = playerDodge;
                if (command.Fire) repeats = 0; // A bluff keeps the read for the real shot.
            }
            if (prediction != 0)
            {
                var rest = center + eyeRest + Vector3.right * (p.Lane * leanDistance);
                predictedTarget = prediction == 2 ? rest - Vector3.up * duckDistance :
                    rest + Vector3.right * (prediction * leanDistance);
            }
        }
        // Use the last combat tick, never the interpolated root from the rendered frame.
        var target = predictedTarget ?? playerEyeAtTick - Vector3.up * botHeight;
        // P20: in free movement, aim for the answer the player keeps giving in this situation.
        if (tuning.footwork == Footwork.Strafe)
        {
            var (step, duck) = moves.Predict(p.HeadOffset, moveReadAfter);
            target = duck ? center + eyeRest + Vector3.right * (step * leanDistance) - Vector3.up * duckDistance
                : target + Vector3.right * ((step - p.HeadOffset) * leanDistance);
            // P23: don't follow an early duck down past the standing chest. Keep P20's learned aim.
            if (!duck && p.Duck > 0) target.y = center.y + eyeRest.y - lowAimDrop;
        }
        target.x += aimError;
        command.Aim = (target - botEyeAtTick).normalized.ToAim();
        if ((botDodge -= dt) <= 0)
        {
            float duck = tuning.BotDuckChance(Mathf.Lerp(duckChance, rapidDuckChance, fireRead.Strength));
            command.Dodge = Random.value < duck ? 2 : (Random.value < .5f ? -1 : 1);
            if (tuning.footwork == Footwork.Strafe && command.Dodge != 2)
            {
                // Leave enough room to evade, then release the same movement input the player uses.
                botMove = Mathf.Abs(b.Step) > .5f ? -Mathf.Sign(b.Step) : command.Dodge;
                botMoveLeft = tuning.strafeTime * Random.Range(strafeDuration.x, strafeDuration.y);
                if (tuning.strafeLean > 0 && Random.value < leanChance)
                {
                    botLeanLeft = tuning.holdTime;
                    if (Random.value < .5f) botMoveLeft = 0;
                }
                command.Dodge = 0;
            }
            else if (b.AtBoundary(command.Dodge)) command.Dodge = -command.Dodge;
            botDodge = float.PositiveInfinity;
        }
        if (botMoveLeft > 0)
        {
            command.Move = botMove;
            botMoveLeft -= dt;
        }
        if (botLeanLeft > 0)
        {
            command.Lean = botMove;
            botLeanLeft -= dt;
        }
        return command;
    }

    void FixedUpdate()
    {
        if (Paused || Rules.Finished || shift != null) return;
        float dt = Time.fixedDeltaTime;
        if (Online)
        {
            TickHighNoon(dt);
            return;
        }
        MatchTime += dt;
        var p = Rules.Player;
        var b = Rules.Bot;
        bool waiting = Rules.Countdown > 0;
        bool couldDodge = p.CanDodge;
        int fromLane = p.Lane;
        if (!waiting && p.AtBoundary(input.Dodge)) hud.Edge();
        Rules.Tick(dt, input, waiting ? default : BotInput(dt), trace);
        bool locked = p.Entered(Phase.Commit);
        if (locked) botAtLock = (b.Step, tuning.footwork == Footwork.Strafe ? b.Lean : 0, b.Feet);
        if (b.Entered(Phase.Raise)) playerHeadAtRaise = p.HeadOffset;
        if (b.Entered(Phase.Commit))
        {
            playerAtLock = (p.Step, tuning.footwork == Footwork.Strafe ? p.Lean : 0, p.Feet);
            bool defended = p.Guard > 0 || p.Duck > 0 || tuning.footwork == Footwork.Leans && p.Lean != 0 ||
                Mathf.Abs(p.HeadOffset - playerHeadAtRaise) > evasionThreshold; // A lean held since the raise isn't a dodge.
            earlyDefenses = defended ? earlyDefenses + 1 : 0;
        }
        if (couldDodge && !p.CanDodge && p.Guard == 0 && p.Phase != Phase.Inject)
        {
            int kind = input.Dodge;
            if (fromLane != 0) edgeResponse = kind;
            repeats = kind == playerDodge ? repeats + 1 : 1;
            playerDodge = kind;
        }
        if (p.Fired)
            guardNext = tuning.shields && (p.Hit == Part.Torso && Random.value < torsoGuardChance ||
                p.Hit == Part.Head && b.Duck > 0);
        else if (p.Phase == Phase.Feint && (bot.Warden ? b.Guard == 1 : p.Entered(Phase.Feint) && b.Guard > 0))
            guardNext = false;
        input.Fire = input.Feint = input.UseSkill = false;
        input.Dodge = 0;
        if (waiting)
        {
            if (Rules.Countdown <= 0) bot.FaceOff(0);
            SetLamps(Mathf.CeilToInt(lamps.Length * Rules.Countdown / tuning.countdown));
            return;
        }
        // The bot either reads the raise (a guess) or waits for the glint like a person (P08).
        // A guaranteed guess skips the draw, so seeded rounds match the original bot.
        if (p.Entered(Phase.Raise))
        {
            // The Warden spends a ready guard even on a bluff. A second draw can punish him.
            if (bot.Warden && b.CanGuard) guardNext = true;
            float chance = Mathf.Lerp(guessChance, Mathf.Max(guessChance, rapidGuessChance), fireRead.Strength);
            if (tuning.Easy) chance *= easyAnticipation;
            botGuess = chance >= 1 || Random.value < chance;
            botDodge = botGuess ? Mathf.Lerp(guessTime, rapidGuessTime, fireRead.Strength) : float.PositiveInfinity;
        }
        if (locked && !botGuess) botDodge = Random.Range(reaction.x, reaction.y);
        if (b.Fired)
        {
            float headAtLock = playerAtLock.Step + playerAtLock.Lean;
            if (tuning.footwork == Footwork.Strafe) moves.Record(headAtLock, p.HeadOffset, p.Duck > 0);
            NextTarget(Vector2.Lerp(Sable || bot.Warden ? pressureDraw : followUpTime, rapidFollowUpTime, fireRead.Strength));
            bool evaded = tuning.footwork == Footwork.Strafe &&
                (p.Duck > 0 || Mathf.Abs(p.HeadOffset - headAtLock) > evasionThreshold);
            if (evaded && Random.value < lowAimChance) botHeight = lowAimDrop;
        }
        // Shots on the same tick can't influence a decision already made by the rival.
        if (p.Fired) fireRead.Record(RoundTime, rapidFireIntervals.x, rapidFireIntervals.y);
        PresentTick(p, b);
    }

    void PresentTick(Fighter p, Fighter b)
    {
        Present(p, true, ref playerRaise, ref playerKick, playerFlash);
        Present(b, false, ref botRaise, ref botKick, botFlash);
        Pose();
        Snapshot();
        if (!Online && p.Entered(Phase.Commit)) PlayerAimAtLock = AimPoint(playerEyeAtTick, p.Direction, center.z + spacing);
        if (Rules.Finished)
        {
            if (p.HP != b.HP) sound.End(p.HP > 0);
            Focus(false);
        }
    }

    void SetLamps(int count)
    {
        if (lights == count) return;
        lights = count;
        for (int i = 0; i < lamps.Length; i++)
            lamps[i].sharedMaterial = i < count ? lit : dark;
        sound.Lamp(count == 0);
    }

    void WeaponCues(Fighter fighter, bool local, float before)
    {
        if (fighter.Entered(Phase.Commit)) sound.Commit(local);
        if (fighter.Activated) sound.QuickHands(local);
        if (fighter.Phase == Phase.Reload)
        {
            float now = fighter.ReloadProgress(tuning);
            if (before < DuelFighter.Eject && now >= DuelFighter.Eject) sound.Reload(local, false);
            if (before < DuelFighter.Seat && now >= DuelFighter.Seat) sound.Reload(local, true);
        }
    }

    void Discharge(bool local, Vector3 muzzle, Vector3 forward)
    {
        sound.Fire(local, tuning.Gun);
        effects.Fire(local, tuning.Gun, muzzle, forward);
    }

    (float Raise, float Kick, bool Flash) WeaponPose(Phase phase, bool fired, float raise, float kick, float dt)
    {
        kick = fired ? 1 : Mathf.MoveTowards(kick, 0, dt * 5);
        raise = Mathf.MoveTowards(raise, phase is Phase.Raise or Phase.Commit ? 1 : 0, dt / tuning.raiseTime);
        return (raise, kick, phase == Phase.Commit || kick > .75f);
    }

    void Present(Fighter fighter, bool local, ref float raise, ref float kick, GameObject flash)
    {
        bool predictedWeapon = local && Online;
        if (!predictedWeapon) WeaponCues(fighter, local, (local ? currentPose.Player : currentPose.Bot).Reload);
        if (fighter.Fired)
        {
            int i = local ? 0 : 1;
            var muzzle = (local ? player : bot).muzzle.position;
            var forward = (shotEnd[i] - muzzle).normalized;
            if (!predictedWeapon) Discharge(local, muzzle, forward);
            sound.Impact(fighter.Hit);
            hud.Result(local, fighter.Hit, shotDodged[i], fighter.PelletsHit);
            tracers[i].SetPosition(0, muzzle);
            if (tuning.Gun != Weapon.Shotgun) tracers[i].SetPosition(1, shotEnd[i]);
            tracers[i].enabled = true;
            effects.Impact(view, local, tuning.Gun, forward, shotEnd[i], fighter.Hit);
            if (fighter.Hit != Part.Miss)
            {
                var target = local ? bot : player;
                target.React(fighter.Hit, shotEnd[i], (local ? Rules.Bot : Rules.Player).HP == 0);
            }
            tracerUntil[i] = Time.time + tracerTime;
        }
        (raise, kick, bool visible) = WeaponPose(fighter.Phase, fighter.Fired, raise, kick, Time.fixedDeltaTime);
        if (!predictedWeapon) flash.SetActive(visible);
    }

    // Keep idle motion continuous through the countdown and frozen during a pause.
    float PoseTime => Rules.RoundTime - Rules.Countdown;

    void Pose()
    {
        Show(player, Capture(Rules.Player, playerRaise, playerKick));
        Show(bot, Capture(Rules.Bot, botRaise, botKick));
    }

    FighterPose Capture(Fighter f, float raise, float kick) =>
        new(f.Step, f.Lean, f.Duck, raise, kick, f.Guard, f.StimProgress, f.Feet,
            f.ShotsFired + Mathf.SmoothStep(0, 1, f.CommitProgress(tuning)), f.ReloadProgress(tuning));

    void Show(DuelFighter fighter, FighterPose pose)
    {
        Place(fighter, pose.Step);
        fighter.Pose(pose.Lean, pose.Duck, pose.Raise, pose.Kick, leanDistance, duckDistance, pose.Feet, PoseTime);
        fighter.Guard(pose.Guard, tuning.shields);
        fighter.Inject(pose.Stim, fighter == bot && (tuning.QuickHands || Rules.Bot.SkillUsed));
        if (tuning.Gun != Weapon.Pistol) fighter.CycleWeapon(pose.Chamber, pose.Raise, pose.Kick, pose.Reload);
        if (fighter == bot) bot.AimAt(Rules.Bot.Direction, pose.Raise);
    }

    void Place(DuelFighter fighter, float step) =>
        fighter.transform.position = center + (fighter == player ? Vector3.zero : Vector3.forward * spacing)
            + fighter.transform.right * (step * leanDistance);

    static Vector3 AimPoint(Vector3 eye, Aim direction, float z) =>
        eye + direction.ToUnity() * ((z - eye.z) / direction.Z);

    public Vector2 RivalAim
    {
        get
        {
            var point = AimPoint(botEyeAtTick, Rules.Bot.Direction, center.z);
            return new Vector2((point.x - center.x) / leanDistance, center.y + eyeRest.y - point.y);
        }
    }

    // P14: remember the pose at each tick, so frames between ticks can blend the last two.
    void Snapshot()
    {
        previousPose = currentPose;
        currentPose.Player = Capture(Rules.Player, playerRaise, playerKick);
        currentPose.Bot = Capture(Rules.Bot, botRaise, botKick);
        playerEyeAtTick = player.Eye.position;
        botEyeAtTick = bot.Eye.position;
        snapTime = Time.time;
    }

    // Shows the fighters up to one tick behind the rules. Hit checks still pose them exactly.
    void PoseBetweenTicks()
    {
        float t = Mathf.Clamp01((Time.time - snapTime) / Time.fixedDeltaTime);
        if (Online && predicted != null)
            Show(player, FighterPose.Lerp(previousLocal, currentLocal, Mathf.Clamp01((Time.time - localSnapTime) / Time.fixedDeltaTime)));
        else Show(player, FighterPose.Lerp(previousPose.Player, currentPose.Player, t));
        Show(bot, FighterPose.Lerp(previousPose.Bot, currentPose.Bot, t));
    }

    Part Trace(bool local, Aim direction)
    {
        var shooter = local ? Rules.Player : Rules.Bot;
        int index = shooter.RayIndex;
        if (index == 0)
        {
            Pose();
            Physics.SyncTransforms();
        }
        var origin = local ? player.Eye.position : bot.Eye.position;
        var ray = new Ray(origin, direction.ToUnity());
        float nearest = float.PositiveInfinity;
        Part result = Part.Miss;
        foreach (var zone in local ? botZones : playerZones)
        {
            var collider = zone.GetComponent<Collider>();
            if (collider.enabled && collider.Raycast(ray, out var hit, nearest))
            {
                nearest = hit.distance;
                result = zone.part;
            }
        }
        int i = local ? 0 : 1;
        var end = ray.GetPoint(result == Part.Miss ? 40 : nearest);
        if (local && result == Part.Miss) station.StrikeDial(ray, effects, ref end);
        if (tuning.Gun == Weapon.Shotgun)
        {
            var line = index == 0 ? tracers[i] : spread[i, index - 1];
            line.SetPosition(0, (local ? player : bot).muzzle.position);
            line.SetPosition(1, end);
            line.enabled = true;
        }
        if (index == 0 || (shooter.Hit is Part.Miss or Part.Shield && result != Part.Miss)) shotEnd[i] = end;
        if (index == 0) shotDodged[i] = result == Part.Miss && HitsStandingTarget(local, ray);
        return result;
    }

    // Test the target at lock, including any held lean the shooter aimed at.
    bool HitsStandingTarget(bool local, Ray ray)
    {
        var target = local ? bot : player;
        var stance = local ? botAtLock : playerAtLock;
        Place(target, stance.Step);
        target.Pose(stance.Lean, 0, local ? botRaise : playerRaise, local ? botKick : playerKick, leanDistance, duckDistance, stance.Feet);
        Physics.SyncTransforms();
        bool hit = false;
        foreach (var zone in local ? botZones : playerZones)
            if (zone.part != Part.Shield) hit |= zone.GetComponent<Collider>().Raycast(ray, out _, 100);
        Pose();
        Physics.SyncTransforms();
        return hit;
    }
}

static class AimVectors
{
    public static Vector3 ToUnity(this Aim v) => new(v.X, v.Y, v.Z);
    public static Aim ToAim(this Vector3 v) => new(v.x, v.y, v.z);
}
