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
    [SerializeField] Vector2 thinkTime = new(.45f, 1.15f);
    [Tooltip("Seconds from the player's commit glint to the bot's dodge, min to max (P08).")]
    public Vector2 reaction = new(.2f, .3f);
    [Tooltip("Share of shots the bot dodges on the raise instead of waiting for the glint. 1 is the original bot.")]
    [Range(0, 1)] public float guessChance = .2f;
    [Tooltip("Seconds from the start of the player's raise to a guessed dodge.")]
    [SerializeField] float guessTime = .32f;
    [Range(0, 1)] public float duckChance = .68f;
    [Tooltip("P03: after being hit while ducking, the bot favors leaning for this many dodges. 0 turns it off.")]
    public int leanAfterHit = 1;
    [Tooltip("P10: once the player repeats a dodge this many times, the bot aims its next shot where that dodge puts their head. 0 turns it off.")]
    public int readAfter = 2;
#pragma warning restore CA1051

    public DuelFighter Player => player;
    public DuelFighter Bot => bot;
    public DuelRules Rules { get; private set; }
    public bool Paused { get; private set; }
    public int Lights { get; private set; }
    public float RoundTime { get; private set; }

    InputAction look, attack, move, cancel;
    DuelAudio sound;
    DuelHud hud;
    HitZone[] playerZones, botZones;
    Command input;
    Vector2 angles, previousMove;
    float botShoot, botDodge, botHeight;
    bool botGuess;
    int favorLean, playerDodge, repeats, botRead;
    Vector3 eyeRest, playerEyeAtTick, botEyeAtTick;
    float playerRaise, botRaise, playerKick, botKick;
    GameObject playerFlash, botFlash;
    System.Func<bool, Aim, Part> trace;
    // P06, indexed 0 for the player's shot and 1 for the bot's.
    readonly LineRenderer[] tracers = new LineRenderer[2];
    readonly GameObject[] sparks = new GameObject[2];
    readonly Vector3[] shotEnd = new Vector3[2];
    readonly bool[] shotDodged = new bool[2];
    readonly float[] tracerUntil = new float[2];
    readonly record struct FighterPose(float Lean, float Duck, float Raise, float Kick);
    (FighterPose Player, FighterPose Bot) previousPose, currentPose;
    float snapTime;

    void Start()
    {
        look = InputSystem.actions.FindAction("Player/Look", true);
        attack = InputSystem.actions.FindAction("Player/Attack", true);
        move = InputSystem.actions.FindAction("Player/Move", true);
        cancel = InputSystem.actions.FindAction("UI/Cancel", true);
        sound = GetComponent<DuelAudio>();
        hud = GetComponent<DuelHud>();
        playerZones = player.GetComponentsInChildren<HitZone>();
        botZones = bot.GetComponentsInChildren<HitZone>();
        view.transform.SetParent(player.Eye, false);
        view.transform.localPosition = Vector3.zero;
        player.SetFirstPerson(view.transform);
        playerFlash = Glint(player.muzzle, .018f);
        playerFlash.transform.localPosition = Vector3.up * .047f;
        botFlash = Glint(bot.muzzle, .085f);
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

    public void Restart()
    {
        Rules.Reset();
        RoundTime = playerRaise = botRaise = playerKick = botKick = 0;
        botDodge = float.PositiveInfinity;
        favorLean = playerDodge = repeats = 0;
        tracerUntil[0] = tracerUntil[1] = 0;
        NextTarget();
        bot.transform.position = player.transform.position + Vector3.forward * spacing;
        angles = Vector2.zero; // Level with the rival's eyes, so the default aim beats no dodge (P07).
        Pose();
        Snapshot();
        previousPose = currentPose;
        eyeRest = player.Eye.position - player.transform.position;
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
        for (int i = 0; i < 2; i++)
        {
            if (Time.time <= tracerUntil[i]) continue;
            tracers[i].enabled = false;
            sparks[i].SetActive(false);
        }
        bool click = attack.WasPressedThisFrame();
        if (Rules.Finished)
        {
            if (click) Restart();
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
        var movement = move.ReadValue<Vector2>();
        if (movement.y < 0 && previousMove.y >= 0) input.Dodge = 2;
        else if (movement.x * previousMove.x <= 0 && movement.x != 0)
            input.Dodge = movement.x > 0 ? 1 : -1;
        previousMove = movement;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused && !Application.isEditor && Rules is { Finished: false }) Focus(false);
    }

    void NextTarget()
    {
        botShoot = Random.Range(thinkTime.x, thinkTime.y);
        botHeight = Random.value < .4f ? 0 : .36f;
        botRead = 0;
    }

    Command BotInput(float dt)
    {
        var target = playerEyeAtTick - Vector3.up * botHeight;
        // P10: aim where the player's repeated dodge puts their head.
        var rest = player.transform.position + eyeRest;
        if (botRead == 2) target = rest - Vector3.up * duckDistance;
        else if (botRead != 0) target = rest + player.transform.right * (botRead * leanDistance);
        var d = (target - botEyeAtTick).normalized;
        var command = new Command { Aim = new Aim(d.x, d.y, d.z) };
        if (Rules.Bot.Phase == Phase.Ready && (botShoot -= dt) <= 0)
        {
            command.Fire = true;
            if (readAfter > 0 && repeats >= readAfter)
            {
                botRead = playerDodge;
                repeats = 0;
            }
        }
        if ((botDodge -= dt) <= 0)
        {
            // P03: right after a hit while ducking, the habit flips to leaning.
            bool lean = favorLean > 0;
            if (lean) favorLean--;
            command.Dodge = Random.value < (lean ? 1 - duckChance : duckChance) ? 2 : (Random.value < .5f ? -1 : 1);
            botDodge = float.PositiveInfinity;
        }
        return command;
    }

    void FixedUpdate()
    {
        if (Paused || Rules.Finished) return;
        float dt = Time.fixedDeltaTime;
        var p = Rules.Player;
        var b = Rules.Bot;
        var prevP = p.Phase;
        var prevB = b.Phase;
        bool waiting = Rules.Countdown > 0;
        bool couldDodge = p.CanDodge;
        Rules.Tick(dt, input, waiting ? default : BotInput(dt), trace);
        if (couldDodge && !p.CanDodge)
        {
            int kind = p.Duck > 0 ? 2 : (int)Mathf.Sign(p.Lean);
            repeats = kind == playerDodge ? repeats + 1 : 1;
            playerDodge = kind;
        }
        if (p.Hit != Part.Miss)
        {
            if (b.Duck > 0) favorLean = leanAfterHit;
            else if (b.Lean != 0) favorLean = 0;
        }
        input.Fire = false;
        input.Dodge = 0;
        if (waiting)
        {
            SetLamps(Mathf.CeilToInt(lamps.Length * Rules.Countdown / tuning.countdown));
            return;
        }
        RoundTime += dt;
        // The bot either reads the raise (a guess) or waits for the glint like a person (P08).
        // A guessChance of 1 skips the draw, so seeded rounds match the original bot.
        if (p.Phase == Phase.Raise && prevP == Phase.Ready)
        {
            botGuess = guessChance >= 1 || Random.value < guessChance;
            botDodge = botGuess ? guessTime : float.PositiveInfinity;
        }
        if (p.Phase == Phase.Commit && prevP != Phase.Commit && !botGuess)
            botDodge = Random.Range(reaction.x, reaction.y);
        if (b.Fired) NextTarget();
        Present(p, prevP, true, ref playerRaise, ref playerKick, playerFlash);
        Present(b, prevB, false, ref botRaise, ref botKick, botFlash);
        Pose();
        Snapshot();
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
            sound.Fire(local, fighter.Hit != Part.Miss);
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

    void Pose()
    {
        player.Pose(Rules.Player.Lean, Rules.Player.Duck, playerRaise, playerKick, leanDistance, duckDistance);
        bot.Pose(Rules.Bot.Lean, Rules.Bot.Duck, botRaise, botKick, leanDistance, duckDistance);
    }

    // P14: remember the pose at each tick, so frames between ticks can blend the last two.
    void Snapshot()
    {
        previousPose = currentPose;
        currentPose.Player = new(Rules.Player.Lean, Rules.Player.Duck, playerRaise, playerKick);
        currentPose.Bot = new(Rules.Bot.Lean, Rules.Bot.Duck, botRaise, botKick);
        playerEyeAtTick = player.Eye.position;
        botEyeAtTick = bot.Eye.position;
        snapTime = Time.time;
    }

    // Shows the fighters up to one tick behind the rules. Hit checks still pose them exactly.
    void PoseBetweenTicks()
    {
        float t = Mathf.Clamp01((Time.time - snapTime) / Time.fixedDeltaTime);
        Blend(player, previousPose.Player, currentPose.Player);
        Blend(bot, previousPose.Bot, currentPose.Bot);

        void Blend(DuelFighter fighter, FighterPose from, FighterPose to) =>
            fighter.Pose(Mathf.Lerp(from.Lean, to.Lean, t), Mathf.Lerp(from.Duck, to.Duck, t),
                Mathf.Lerp(from.Raise, to.Raise, t), Mathf.Lerp(from.Kick, to.Kick, t),
                leanDistance, duckDistance);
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
            if (zone.GetComponent<Collider>().Raycast(ray, out var hit, nearest))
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

    // A miss counts as dodged only if the target, standing still, would have been hit.
    bool HitsStandingTarget(bool local, Ray ray)
    {
        if (local) bot.Pose(0, 0, botRaise, botKick, leanDistance, duckDistance);
        else player.Pose(0, 0, playerRaise, playerKick, leanDistance, duckDistance);
        Physics.SyncTransforms();
        bool hit = false;
        foreach (var zone in local ? botZones : playerZones)
            hit |= zone.GetComponent<Collider>().Raycast(ray, out _, 100);
        Pose();
        Physics.SyncTransforms();
        return hit;
    }
}
