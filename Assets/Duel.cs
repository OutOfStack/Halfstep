using UnityEngine;
using UnityEngine.InputSystem;
using Aim = System.Numerics.Vector3;

namespace Halfstep;

[RequireComponent(typeof(DuelAudio), typeof(DuelHud))]
public sealed class Duel : MonoBehaviour
{
    [SerializeField] DuelFighter player, bot;
    [SerializeField] internal Camera view;
    [SerializeField] Renderer[] lamps;
    [SerializeField] Material lit, dark;
    [SerializeField] float spacing = 6, duckDistance = .52f;
    [SerializeField] float sensitivity = .055f;
    [Tooltip("P01: keep the first-person pistol on the locked shot during commitment.")]
    [SerializeField] bool holdPistol = true;
    [Tooltip("P06: seconds each shot's tracer and impact spark stay visible.")]
    [SerializeField] float tracerTime = .12f;
    [Tooltip("P14: blend fighter poses between combat ticks so movement is smooth at any frame rate.")]
    [SerializeField] bool smoothPoses = true;
    // The playtest harness reads and overrides these serialized settings by name.
#pragma warning disable CA1051
    public Tuning tuning = new();
    public float leanDistance = .47f;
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
    [SerializeField] float lowAimDrop = .55f;
    [Tooltip("How long the bot holds A/D as a fraction of the center-to-edge travel time.")]
    [SerializeField] Vector2 strafeDuration = new(.5f, 1f);
    [Tooltip("P26: chance of adding a lean to a sideways defense. Half of those keep the feet planted.")]
    [SerializeField, Range(0, 1)] float leanChance = .6f;
    [Tooltip("Seconds from the player's commit glint to the bot's dodge, min to max (P08).")]
    public Vector2 reaction = new(.2f, .3f);
    [Tooltip("Share of shots the bot dodges on the raise instead of waiting for the glint. 1 is the original bot.")]
    [Range(0, 1)] public float guessChance = .2f;
    [Tooltip("Seconds from the start of the player's raise to a guessed dodge.")]
    [SerializeField] float guessTime = .32f;
    [Range(0, 1)] public float duckChance = .68f;
    [Tooltip("P10: once the player repeats a dodge this many times, the bot aims its next shot where that dodge puts their head. 0 turns it off.")]
    public int readAfter = 2;
    [Tooltip("P20: in free movement, once the player answers the same situation (where they stand plus their previous answer) the same way this many times, the bot aims for that answer: a lead or a duck. Replaces P10 in free movement. 0 turns it off.")]
    public int moveReadAfter = 2;
#pragma warning restore CA1051

    public DuelFighter Player => player;
    public DuelFighter Bot => bot;
    public DuelRules Rules { get; private set; }
    public bool Paused { get; private set; }
    public int Lights { get; private set; }
    public float RoundTime => Rules.RoundTime;
    public float MatchTime { get; private set; }

    InputAction look, attack, feint, move, leanLeft, leanRight, cancel, toggleFootwork, toggleShield, guard, stim;
    DuelAudio sound;
    DuelHud hud;
    HitZone[] playerZones, botZones;
    Command input;
    Vector2 angles, previousMove;
    float botShoot, botDodge, botHeight;
    float botMove, botMoveLeft, botLeanLeft;
    bool botGuess, guardNext;
    int playerDodge, repeats, edgeResponse;
    readonly MoveRead moves = new();
    Vector3? predictedTarget;
    Vector3 center, eyeRest, playerEyeAtTick, botEyeAtTick;
    (float Step, float Lean, FootPose Feet) playerAtLock, botAtLock;
    float playerHeadAtRaise;
    int earlyDefenses;
    internal Vector3 PlayerAimAtLock { get; private set; }
    readonly Transform[] lanes = new Transform[3];
    float playerRaise, botRaise, playerKick, botKick;
    GameObject playerFlash, botFlash;
    System.Func<bool, Aim, Part> trace;
    // P06, indexed 0 for the player's shot and 1 for the bot's.
    readonly LineRenderer[] tracers = new LineRenderer[2];
    readonly GameObject[] sparks = new GameObject[2];
    readonly Vector3[] shotEnd = new Vector3[2];
    readonly bool[] shotDodged = new bool[2];
    readonly float[] tracerUntil = new float[2];
    readonly record struct FighterPose(float Step, float Lean, float Duck, float Raise, float Kick, float Guard, float Stim, FootPose Feet);
    (FighterPose Player, FighterPose Bot) previousPose, currentPose;
    float snapTime;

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
        guard = InputSystem.actions.FindAction("Player/Guard", true);
        stim = InputSystem.actions.FindAction("Player/Interact", true);
        center = player.transform.position;
        sound = GetComponent<DuelAudio>();
        hud = GetComponent<DuelHud>();
        playerZones = player.GetComponentsInChildren<HitZone>();
        botZones = bot.GetComponentsInChildren<HitZone>();
        view.transform.SetParent(player.Eye, false);
        view.transform.localPosition = Vector3.zero;
        player.SetFirstPerson(view.transform);
        playerFlash = Glint(player.muzzle, .011f);
        playerFlash.transform.localPosition = new Vector3(0, .021f, -.042f);
        botFlash = Glint(bot.muzzle, .085f);
        for (int i = 0; i < lanes.Length; i++)
        {
            var mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Step mark";
            Destroy(mark.GetComponent<Collider>());
            mark.GetComponent<Renderer>().sharedMaterial = lit;
            lanes[i] = mark.transform;
        }
        for (int i = 0; i < 2; i++)
        {
            tracers[i] = new GameObject("Shot tracer").AddComponent<LineRenderer>();
            tracers[i].sharedMaterial = lit;
            tracers[i].startWidth = .012f;
            tracers[i].endWidth = .004f;
            tracers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tracers[i].enabled = false;
            sparks[i] = Glint(null, .07f);
            sparks[i].name = "Impact spark";
            sparks[i].SetActive(false);
        }
        trace = Trace;
        Rules = new DuelRules(tuning);
        Restart();
    }

    GameObject Glint(Transform muzzle, float size)
    {
        var glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        glow.name = "Commit glint";
        Destroy(glow.GetComponent<Collider>());
        glow.transform.SetParent(muzzle, false);
        glow.transform.localScale = Vector3.one * size;
        glow.GetComponent<Renderer>().sharedMaterial = lit;
        return glow;
    }

    void Focus(bool active)
    {
        Paused = !active;
        input = default;
        Cursor.lockState = active ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !active;
        if (active) AimCamera();
    }

    // P20: the bot's read of free movement lasts across rematches, like a person learning an opponent.
    // Switching movement or shield mode starts it fresh.
    public void ForgetPlayer() => moves.Reset();

    public void Restart()
    {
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
        playerRaise = botRaise = playerKick = botKick = 0;
        botDodge = float.PositiveInfinity;
        botMove = botMoveLeft = botLeanLeft = 0;
        guardNext = false;
        earlyDefenses = 0;
        playerAtLock = botAtLock = default;
        previousMove = default;
        tracerUntil[0] = tracerUntil[1] = 0;
        NextTarget(thinkTime);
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

    void AimCamera()
    {
        view.transform.rotation = Quaternion.Euler(angles.x, angles.y, 0);
        var d = view.transform.forward;
        input.Aim = new Aim(d.x, d.y, d.z);
    }

    void Update()
    {
        if (smoothPoses) PoseBetweenTicks();
        if (Rules.Countdown > 0) bot.FaceOff(Rules.Countdown);
        for (int i = 0; i < 2; i++)
        {
            if (Time.time <= tracerUntil[i]) continue;
            tracers[i].enabled = false;
            sparks[i].SetActive(false);
        }
        bool click = attack.WasPressedThisFrame();
        bool switchSteps = toggleFootwork.WasPressedThisFrame();
        bool switchShield = toggleShield.WasPressedThisFrame();
        if (switchSteps || switchShield)
        {
            if (switchSteps)
                tuning.footwork = tuning.footwork switch
                {
                    Footwork.Strafe => Footwork.Steps,
                    Footwork.Steps => Footwork.Leans,
                    _ => Footwork.Strafe
                };
            if (switchShield) tuning.shields = !tuning.shields;
            ForgetPlayer();
            Restart();
            return;
        }
        if (Rules.Finished)
        {
            float direction = move.ReadValue<Vector2>().x;
            if (direction != 0 && direction * previousMove.x <= 0)
                hud.ChangePage(direction > 0 ? 1 : -1);
            previousMove.x = direction;
            if (!click) return;
            if (Rules.MatchFinished) Restart();
            else NextRound();
            return;
        }
        if (cancel.WasPressedThisFrame() || (Paused && click))
        {
            Focus(Paused);
            return;
        }
        if (Paused) return;
        Vector2 delta = look.ReadValue<Vector2>() * sensitivity;
        angles.x = Mathf.Clamp(angles.x - delta.y, -13, 30);
        angles.y = Mathf.Clamp(angles.y + delta.x, -28, 28);
        AimCamera();
        if (holdPistol && Rules.Player.Phase == Phase.Commit)
        {
            var shot = Rules.Player.Direction;
            player.Hold(Quaternion.LookRotation(new Vector3(shot.X, shot.Y, shot.Z)));
        }
        input.Fire |= click;
        input.Feint |= feint.WasPressedThisFrame();
        input.Stim |= stim.WasPressedThisFrame();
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
        if (!focused && !Application.isEditor && Rules is { Finished: false }) Focus(false);
    }

    void NextTarget(Vector2 delay)
    {
        botShoot = Random.Range(delay.x, delay.y);
        botHeight = Random.value < .4f ? 0 : .36f;
        predictedTarget = null;
    }

    public bool ShouldInject(Fighter fighter, Fighter rival) =>
        rival.Fired && fighter.CanInject && tuning.stimHealth > 0 && fighter.HP <= tuning.hp - tuning.stimHealth;

    Command BotInput(float dt)
    {
        var command = new Command();
        var p = Rules.Player;
        var b = Rules.Bot;
        if (ShouldInject(b, p))
        {
            botDodge = float.PositiveInfinity;
            botMoveLeft = botLeanLeft = 0;
            return new Command { Stim = true };
        }
        command.Guard = tuning.shields && guardNext && b.CanGuard && p.Phase is Phase.Raise or Phase.Commit;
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
                float offset = tuning.footwork == Footwork.Strafe ? p.Step : p.Lane;
                var rest = center + eyeRest + Vector3.right * (offset * leanDistance);
                predictedTarget = prediction == 2 ? rest - Vector3.up * duckDistance :
                    rest + Vector3.right * (prediction * leanDistance);
            }
        }
        // Use the last combat tick, never the interpolated root from the rendered frame.
        var target = predictedTarget ?? playerEyeAtTick - Vector3.up * botHeight;
        // P20: in free movement, aim for the answer the player keeps giving in this situation.
        if (predictedTarget == null && tuning.footwork == Footwork.Strafe)
        {
            var (step, duck) = moves.Predict(p.HeadOffset, moveReadAfter);
            target = duck ? center + eyeRest + Vector3.right * (step * leanDistance) - Vector3.up * duckDistance
                : target + Vector3.right * ((step - p.HeadOffset) * leanDistance);
            // P23: don't follow an early duck down past the standing chest. Keep P20's learned aim.
            if (!duck && p.Duck > 0) target.y = center.y + eyeRest.y - lowAimDrop;
        }
        var d = (target - botEyeAtTick).normalized;
        command.Aim = new Aim(d.x, d.y, d.z);
        if ((botDodge -= dt) <= 0)
        {
            command.Dodge = Random.value < duckChance ? 2 : (Random.value < .5f ? -1 : 1);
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
        if (Paused || Rules.Finished) return;
        float dt = Time.fixedDeltaTime;
        MatchTime += dt;
        var p = Rules.Player;
        var b = Rules.Bot;
        var prevP = p.Phase;
        var prevB = b.Phase;
        bool waiting = Rules.Countdown > 0;
        bool couldDodge = p.CanDodge;
        int fromLane = p.Lane;
        if (!waiting && p.AtBoundary(input.Dodge)) hud.Edge();
        Rules.Tick(dt, input, waiting ? default : BotInput(dt), trace);
        bool locked = p.Phase == Phase.Commit && prevP != Phase.Commit;
        if (locked) botAtLock = (b.Step, tuning.footwork == Footwork.Strafe ? b.Lean : 0, b.Feet);
        if (b.Phase == Phase.Raise && prevB == Phase.Ready) playerHeadAtRaise = p.HeadOffset;
        if (b.Phase == Phase.Commit && prevB == Phase.Raise)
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
        input.Fire = input.Feint = input.Stim = false;
        input.Dodge = 0;
        if (waiting)
        {
            if (Rules.Countdown <= 0) bot.FaceOff(0);
            SetLamps(Mathf.CeilToInt(lamps.Length * Rules.Countdown / tuning.countdown));
            return;
        }
        // The bot either reads the raise (a guess) or waits for the glint like a person (P08).
        // A guessChance of 1 skips the draw, so seeded rounds match the original bot.
        if (p.Phase == Phase.Raise && prevP == Phase.Ready)
        {
            botGuess = guessChance >= 1 || Random.value < guessChance;
            botDodge = botGuess ? guessTime : float.PositiveInfinity;
        }
        if (locked && !botGuess) botDodge = Random.Range(reaction.x, reaction.y);
        if (b.Fired)
        {
            float headAtLock = playerAtLock.Step + playerAtLock.Lean;
            if (tuning.footwork == Footwork.Strafe) moves.Record(headAtLock, p.HeadOffset, p.Duck > 0);
            NextTarget(followUpTime);
            bool evaded = tuning.footwork == Footwork.Strafe &&
                (p.Duck > 0 || Mathf.Abs(p.HeadOffset - headAtLock) > evasionThreshold);
            if (evaded && Random.value < lowAimChance) botHeight = lowAimDrop;
        }
        Present(p, prevP, true, ref playerRaise, ref playerKick, playerFlash);
        Present(b, prevB, false, ref botRaise, ref botKick, botFlash);
        Pose();
        Snapshot();
        if (locked)
        {
            var dir = p.Direction;
            float distance = (center.z + spacing - playerEyeAtTick.z) / dir.Z;
            PlayerAimAtLock = playerEyeAtTick + new Vector3(dir.X, dir.Y, dir.Z) * distance;
        }
        if (Rules.Finished)
        {
            if (p.HP != b.HP) sound.End(p.HP > 0);
            Focus(false);
        }
    }

    void SetLamps(int count)
    {
        if (Lights == count) return;
        Lights = count;
        for (int i = 0; i < lamps.Length; i++)
            lamps[i].sharedMaterial = i < count ? lit : dark;
        sound.Lamp(count == 0);
    }

    void Present(Fighter fighter, Phase last, bool local, ref float raise, ref float kick, GameObject flash)
    {
        bool locked = fighter.Phase == Phase.Commit;
        if (locked && last != Phase.Commit) sound.Commit(local);
        if (fighter.Fired)
        {
            sound.Fire(local, fighter.Hit);
            int i = local ? 0 : 1;
            hud.Result(local, fighter.Hit, shotDodged[i]);
            tracers[i].SetPosition(0, (local ? player : bot).muzzle.position);
            tracers[i].SetPosition(1, shotEnd[i]);
            tracers[i].enabled = true;
            sparks[i].transform.position = shotEnd[i];
            sparks[i].SetActive(fighter.Hit != Part.Miss);
            tracerUntil[i] = Time.time + tracerTime;
        }
        float dt = Time.fixedDeltaTime;
        kick = fighter.Fired ? 1 : Mathf.MoveTowards(kick, 0, dt * 5);
        raise = Mathf.MoveTowards(raise, locked || fighter.Phase == Phase.Raise ? 1 : 0, dt / tuning.raiseTime);
        flash.SetActive(locked || kick > .75f);
    }

    // Keep idle motion continuous through the countdown and frozen during a pause.
    float PoseTime => Rules.RoundTime - Rules.Countdown;

    void Pose()
    {
        Place(player, Rules.Player.Step);
        Place(bot, Rules.Bot.Step);
        player.Pose(Rules.Player.Lean, Rules.Player.Duck, playerRaise, playerKick, leanDistance, duckDistance, Rules.Player.Feet, PoseTime);
        bot.Pose(Rules.Bot.Lean, Rules.Bot.Duck, botRaise, botKick, leanDistance, duckDistance, Rules.Bot.Feet, PoseTime);
        player.Guard(Rules.Player.Guard, tuning.shields);
        bot.Guard(Rules.Bot.Guard, tuning.shields);
        player.Inject(Rules.Player.StimProgress);
        bot.Inject(Rules.Bot.StimProgress, Rules.Bot.StimUsed);
        bot.AimAt(Rules.Bot.Direction, botRaise);
    }

    void Place(DuelFighter fighter, float step) =>
        fighter.transform.position = center + (fighter == player ? Vector3.zero : Vector3.forward * spacing)
            + fighter.transform.right * (step * leanDistance);

    public Vector2 RivalAim
    {
        get
        {
            var dir = Rules.Bot.Direction;
            var point = botEyeAtTick + new Vector3(dir.X, dir.Y, dir.Z) * ((center.z - botEyeAtTick.z) / dir.Z);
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

        static FighterPose Capture(Fighter f, float raise, float kick) =>
            new(f.Step, f.Lean, f.Duck, raise, kick, f.Guard, f.StimProgress, f.Feet);
    }

    // Shows the fighters up to one tick behind the rules. Hit checks still pose them exactly.
    void PoseBetweenTicks()
    {
        float t = Mathf.Clamp01((Time.time - snapTime) / Time.fixedDeltaTime);
        Blend(player, previousPose.Player, currentPose.Player);
        Blend(bot, previousPose.Bot, currentPose.Bot);
        bot.AimAt(Rules.Bot.Direction, Mathf.Lerp(previousPose.Bot.Raise, currentPose.Bot.Raise, t));

        void Blend(DuelFighter fighter, FighterPose from, FighterPose to)
        {
            Place(fighter, Mathf.Lerp(from.Step, to.Step, t));
            fighter.Pose(Mathf.Lerp(from.Lean, to.Lean, t), Mathf.Lerp(from.Duck, to.Duck, t),
                Mathf.Lerp(from.Raise, to.Raise, t), Mathf.Lerp(from.Kick, to.Kick, t),
                leanDistance, duckDistance, FootPose.Lerp(from.Feet, to.Feet, t), PoseTime);
            fighter.Guard(Mathf.Lerp(from.Guard, to.Guard, t), tuning.shields);
            fighter.Inject(Mathf.Lerp(from.Stim, to.Stim, t), fighter == bot && Rules.Bot.StimUsed);
        }
    }

    Part Trace(bool local, Aim direction)
    {
        Pose();
        Physics.SyncTransforms();
        var origin = local ? player.Eye.position : bot.Eye.position;
        var ray = new Ray(origin, new Vector3(direction.X, direction.Y, direction.Z));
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
        shotEnd[i] = ray.GetPoint(result == Part.Miss ? 40 : nearest);
        shotDodged[i] = result == Part.Miss && HitsStandingTarget(local, ray);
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
