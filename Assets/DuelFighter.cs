using UnityEngine;

namespace Halfstep;

public sealed class DuelFighter : MonoBehaviour
{
    [SerializeField] Transform eye;
    [SerializeField] internal Transform muzzle;
    [SerializeField] Transform hips, spine, shoulder, guard, elbow, pistol;
    [SerializeField] GameObject carriedPistol, viewPistol;
    [SerializeField] Transform slide;
    [SerializeField] GameObject revolverPrefab, shotgunPrefab;
    [SerializeField] float revolverKick = 1.65f, shotgunKick = 1.95f;
    internal const float Eject = .22f, Seat = .76f;
    Transform load, action, spent;
    Vector3 socketRest;
    GameObject revolver, shotgun;
    Vector3 pistolMuzzle;
    Weapon equipped;
    [SerializeField] Transform plate, viewWrist, injector, dose;
    [SerializeField] SkinnedMeshRenderer viewGlove, guardHand, rightGlove;
    [SerializeField] float slideTravel = .034f;
    [SerializeField] float guardClearance = .062f;
    [SerializeField] Transform[] thighs, shins, ankles;
    const float LegSegmentLength = .41f;
    const float HipHalfWidth = .105f;
    static readonly Vector3 PlateSize = new(.56f, .655f, .035f);
    [SerializeField] Vector3 shieldSize = PlateSize;
    [SerializeField] Vector3 shieldOffset = new(0, -.4675f, .38f);
    [SerializeField] Vector3 foldedView = new(-.184f, -.103f, .539f);
    [SerializeField] Vector3 foldedScale = new(.21f, .21f, .14f);
    static readonly Quaternion WristRest = Quaternion.AngleAxis(22, Vector3.forward) * Quaternion.Euler(-121, -48, 0);
    static readonly Quaternion StimGrip = Quaternion.Euler(0, 0, 90);
    static readonly Vector3 StimTip = Vector3.down * .143f;
    Vector3 wristTip;
    [SerializeField] Vector3 forearmMount = new(-.112f, -.17f, .091f);
    [Header("Idle")]
    [SerializeField, Min(.1f)] float breathCycle = 3.6f, weightCycle = 5.8f;
    [SerializeField] float chestLift = .008f, idleShift = .018f;
    [Header("Sidestep")]
    [SerializeField] float bootLift = .065f, pistolSway = .006f;
    [SerializeField] float stepShift = .032f, stepDrop = .014f, shoulderTurn = 4;
    [Header("Duck and lean")]
    [SerializeField] float sitBack = .078f, duckPitch = 11, chinTuck = 9, kneeTurn = 6;
    [SerializeField] float leanBrace = .038f, leanTurn = 7, headLevel = 9;
    [Header("Countdown stance")]
    [SerializeField] float settleTime = .7f;
    [SerializeField] float footSpread = .213f, footStagger, hipDrop = .052f, stepHeight = .035f;
    [Header("Hit reactions")]
    [SerializeField, Min(.01f)] float flinchTime = .27f, fallTime = .62f;
    Part hit;
    float hitAge, hitSide, flinch, fall;
    bool fatal;
    internal bool Falling => fatal && fall < 1;
    Vector3[] feetAtRest;
    BoxCollider shield;
    SkinnedMeshRenderer panels;
    Vector3 plateScale;
    Transform offElbow;
    Transform belt, jacket, scarf, hem, gunSleeve, guardSleeve, helmet, gunHand;
    Renderer optics;
    Quaternion helmetRest;
    MaterialPropertyBlock iris;
    public Transform Eye => eye;
    internal bool Sable { get; set; }
    internal bool IsJack => !Sable && !Warden;
    internal bool Warden { get; set; }

    internal void ShowHands(bool visible)
    {
        pistol.gameObject.SetActive(visible);
        viewWrist.gameObject.SetActive(visible);
    }
    bool firstPerson;
    Quaternion guardRest, elbowRest, pistolRotation, carry;
    Vector3 pistolPosition, gunGrip, wristSway;

    void Awake()
    {
        guardRest = guard.localRotation;
        offElbow = guard.Find("Elbow");
        elbowRest = offElbow.localRotation;
        belt = hips.Find("Hips shell");
        jacket = spine.Find("Jacket shell");
        FitCoat();
        gunSleeve = shoulder.Find("GunArm shell");
        guardSleeve = guard.Find("GuardArm shell");
        gunHand = elbow.Find("Trigger arm shell");
        gunGrip = pistol.localPosition;
        pistolMuzzle = muzzle.localPosition;
        helmet = eye.Find("Optics shell");
        optics = helmet.GetComponent<Renderer>();
        helmetRest = helmet.localRotation;
        feetAtRest = System.Array.ConvertAll(ankles, foot => foot.localPosition);

        var zone = new GameObject("Shield");
        zone.transform.SetParent(transform, false);
        shield = zone.AddComponent<BoxCollider>();
        shield.size = shieldSize;
        zone.AddComponent<HitZone>().part = Part.Shield;
        plate.SetParent(guardHand.transform, false);
        injector.localScale = new(.7f, .84f, .7f);
        StowStim();
        panels = plate.GetComponent<SkinnedMeshRenderer>();
        plateScale = new Vector3(shieldSize.x / PlateSize.x, shieldSize.y / PlateSize.y, shieldSize.z / PlateSize.z);
    }

    void FitCoat()
    {
        // All coat bones share the hip origin. The Warden's cuirass stays rigid.
        var mesh = jacket.GetComponent<MeshFilter>().sharedMesh;
        if (mesh.bindposeCount == 0) return;
        var shell = jacket.GetComponent<MeshRenderer>();
        scarf = new GameObject("Scarf").transform;
        scarf.SetParent(jacket, false);
        var coat = new GameObject("Coat").AddComponent<SkinnedMeshRenderer>();
        coat.transform.SetParent(jacket, false);
        coat.sharedMesh = mesh;
        coat.sharedMaterials = shell.sharedMaterials;
        coat.rootBone = jacket;
        if (mesh.bindposeCount == 4)
        {
            hem = new GameObject("Hem").transform;
            hem.SetParent(belt, false);
            coat.bones = [jacket, belt, scarf, hem];
        }
        else coat.bones = [jacket, belt, scarf];
        shell.enabled = false;
    }

    internal void React(Part part, Vector3 point, bool lethal)
    {
        hit = part;
        hitSide = Mathf.Sign(spine.InverseTransformPoint(point).x);
        fatal = lethal;
        hitAge = flinch = fall = 0;
    }

    internal bool AdvanceReaction(float dt)
    {
        if (hit == Part.Miss || fall >= 1) return false;
        hitAge += dt;
        float t = hitAge / flinchTime;
        // A sharp blow followed by a slower recovery. Only a finished round can collapse the rig.
        flinch = t < .17f ? Mathf.SmoothStep(0, 1, t / .17f) : Mathf.SmoothStep(1, 0, (t - .17f) / .83f);
        if (fatal) fall = Mathf.SmoothStep(0, 1, hitAge / fallTime);
        else if (t >= 1) hit = Part.Miss;
        return true;
    }

    void StowStim()
    {
        injector.SetParent(belt, false);
        injector.SetLocalPositionAndRotation(new(-.017f, .031f, .139f), Quaternion.Euler(0, 0, 147));
        injector.gameObject.SetActive(true);
    }

    public void Inject(float progress, bool spent = false)
    {
        if (fall > 0 && progress > 0) progress = Mathf.Lerp(progress, 1, Mathf.Min(1, fall * 3));
        float time = Mathf.Min(progress, 1 - progress);
        float drained = progress == 0 && spent ? 1 : Mathf.InverseLerp(.34f, .66f, progress);
        dose.localScale = new Vector3(1, 1 - drained, 1);
        dose.localPosition = Vector3.down * (.066f + .03f * drained);
        if (firstPerson)
        {
            injector.gameObject.SetActive(time >= .1f);
            viewWrist.gameObject.SetActive(plate.gameObject.activeSelf || time >= .1f);
        }
        else if (time < .1f && injector.parent != belt) StowStim();
        offElbow.localRotation = elbowRest;
        guardHand.transform.localRotation = hit == Part.GuardArm
            ? Quaternion.Euler(14 * flinch, 0, -9 * flinch) : Quaternion.identity;
        if (time <= 0) return;

        float reach = Mathf.SmoothStep(0, 1, time * 4);
        guard.localRotation = Quaternion.Slerp(guardRest, Quaternion.Euler(-54, 0, 0), reach);
        FitSleeve(guardSleeve, offElbow);
        var across = Quaternion.FromToRotation(Vector3.down, new Vector3(.22f, .17f, -.09f));
        offElbow.localRotation = Quaternion.Slerp(elbowRest, Quaternion.Inverse(guard.localRotation) * across, reach);
        float grab = Mathf.SmoothStep(0, 1, time / .1f);
        float lift = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.1f, .27f, time));
        float press = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.27f, .34f, time));
        float grip = Mathf.SmoothStep(0, .66f, Mathf.InverseLerp(.055f, .12f, time));
        SetGrip(guardHand, grip);

        // Turn the visible forearm from the belt to the jacket without moving the hit zone.
        var pickup = GripRotation(new(.545f, .84f, 0), new(.8f, -.52f, .25f));
        var chest = GripRotation(new(-.4f, 1, -.8f), new(.95f, .28f, Mathf.Lerp(.215f, -.018f, press)));
        var hand = guardHand.transform;
        hand.rotation = Quaternion.Slerp(offElbow.rotation, spine.rotation * Quaternion.Slerp(pickup, chest, lift), grab);
        if (!firstPerson)
        {
            plate.localPosition = forearmMount + Vector3.up * (.045f * lift);
            if (time >= .1f && injector.parent != hand)
            {
                injector.SetParent(hand, false);
                injector.SetLocalPositionAndRotation(new(.02f, -.338f, -.006f), StimGrip);
            }
            return;
        }

        // Pin the tip to the moving gun cuff, then withdraw along the barrel.
        SetGrip(viewGlove, grip * Mathf.Lerp(.58f, 1, lift));
        var hold = GripRotation(new(.9f, -.42f, -.15f), new(.62f, .6f, .65f));
        var cuff = viewPistol.transform.TransformPoint(new(-.004f, -.016f, -.11f));
        var tip = viewWrist.parent.InverseTransformPoint(cuff) - hold * Vector3.right * (.03f * (1 - press));
        var rotation = hold * Quaternion.Inverse(viewGlove.transform.localRotation);
        var draw = foldedView + new Vector3(-.06f, -.168f, 0) * grab;
        var turn = Quaternion.AngleAxis(38 * grab * (1 - lift), Vector3.forward);
        viewWrist.SetLocalPositionAndRotation(Vector3.Lerp(draw, tip - rotation * wristTip, lift),
            turn * Quaternion.Slerp(WristRest, rotation, grab));
    }

    // The injector runs across the palm, pointing out past the thumb.
    static Quaternion GripRotation(Vector3 direction, Vector3 forearm) =>
        Quaternion.LookRotation(Vector3.Cross(direction, -forearm), -forearm);

    public void Guard(float amount, bool shields = true)
    {
        amount *= 1 - fall;
        shield.enabled = shields && amount >= 1;
        plate.gameObject.SetActive(shields);
        if (firstPerson) viewWrist.gameObject.SetActive(shields || injector.gameObject.activeSelf);
        float roll = shields ? Mathf.SmoothStep(0, 1, amount / .72f) : 0;
        SetGrip(guardHand, roll);
        if (!shields) return;
        if (amount > 0)
        {
            shield.transform.position = eye.position + transform.rotation * shieldOffset;
            guard.localRotation *= Quaternion.Euler(-20 * amount, 0, 30 * amount);
            FitSleeve(guardSleeve, offElbow);
        }

        // The end rows slide out first. The side panels lock at the existing guard threshold.
        float ends = Mathf.SmoothStep(0, 1, amount / .8f);
        float sides = Mathf.SmoothStep(0, 1, (amount - .2f) / .8f);
        panels.SetBlendShapeWeight(0, 100 * (1 - sides));
        panels.SetBlendShapeWeight(1, 100 * (1 - ends));
        float depth = Mathf.Lerp(firstPerson ? .18f : .15f, 1, sides * sides);
        float lift = Mathf.SmoothStep(0, 1, amount);
        float arc = .03f * 4 * lift * (1 - lift);
        var scale = firstPerson ? Vector3.Lerp(foldedScale, Vector3.one, lift) : Vector3.one;
        scale.z *= depth;
        plate.localScale = Vector3.Scale(plateScale, scale);
        if (firstPerson)
        {
            pistol.localPosition = pistolPosition + Vector3.right * (guardClearance * amount);
            // Roll the wrist first, then extend the panels down to keep the top edge below the sights.
            var position = Vector3.Lerp(foldedView + wristSway, new(-.18f, -.142f, .52f), lift);
            position.y += arc;
            position += LeftHandImpact();
            SetGrip(viewGlove, roll);
            viewWrist.SetLocalPositionAndRotation(position, Quaternion.Slerp(WristRest, Quaternion.identity, roll));
            plate.SetLocalPositionAndRotation(Vector3.down * (.233f * lift), Quaternion.identity);
        }
        else
        {
            // Stow parallel to the forearm and swing clear of the closing fingers.
            var folded = Quaternion.Euler(0, -62, -10);
            var target = offElbow.InverseTransformPoint(shield.transform.position);
            var facing = Quaternion.Inverse(offElbow.rotation) * transform.rotation;
            var rotation = Quaternion.Slerp(folded, facing, lift);
            var position = Vector3.Lerp(forearmMount, target, lift) + rotation * Vector3.forward * arc;
            plate.SetLocalPositionAndRotation(position, rotation);
        }
        if (hit == Part.Shield)
        {
            float shake = flinch * Mathf.Cos(hitAge * 93);
            plate.localRotation *= Quaternion.Euler(2 * shake, 4 * hitSide * shake, 2 * shake);
            plate.localPosition -= plate.localRotation * Vector3.forward * ((firstPerson ? .012f : .03f) * flinch);
        }
    }

    Vector3 LeftHandImpact()
    {
        var offset = hit switch
        {
            Part.Head => new Vector3(-hitSide * .01f, -.017f, -.012f),
            Part.Torso => new Vector3(-hitSide * .014f, -.009f, -.018f),
            Part.Leg => new Vector3(hitSide * .006f, -.022f, 0),
            Part.GuardArm => new Vector3(-.035f, -.022f, -.012f),
            Part.Shield => Vector3.back * .012f,
            _ => Vector3.zero
        };
        return offset * flinch + Vector3.down * (.38f * fall);
    }

    void PoseGunHand(Vector3 sway, float raise)
    {
        // Roll the grip around the bore. Keep the muzzle planted, even during a committed shot.
        float roll = hit switch
        {
            Part.GunArm => 13,
            Part.GuardArm => -4,
            Part.Head => -8 * hitSide,
            Part.Torso => -6 * hitSide,
            Part.Leg => 4 * hitSide,
            _ => 0
        };
        float dip = hit == Part.Leg ? 5 : 3;
        var bend = Quaternion.Euler(roll == 0 ? 0 : -dip * (1 - raise) * flinch, 0, roll * flinch);
        var pivot = muzzle.localPosition;
        var kick = pivot - bend * pivot;
        viewPistol.transform.SetLocalPositionAndRotation(sway + kick + Vector3.down * (.38f * fall), bend);
    }

    static void SetGrip(SkinnedMeshRenderer hand, float roll)
    {
        // Both hands pass through HalfCurl so the fingertips arc around the palm.
        hand.SetBlendShapeWeight(0, 100 * Mathf.Max(0, 1 - 2 * roll));
        hand.SetBlendShapeWeight(1, 100 * (1 - Mathf.Abs(2 * roll - 1)));
    }

    // Called after the normal pose, exclusively after the last hit. A rematch can cut it short.
    internal void Celebrate(float age)
    {
        float Ease(float from, float to) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, age));
        float settle = Ease(.1f, .43f);
        float lift = Ease(.38f, .84f);
        float lower = Ease(1.13f, 1.8f);
        if (firstPerson)
        {
            // Turn the hot barrel away, inspect the side of the weapon, then relax the grip.
            float catchGrip = Ease(.78f, .9f) - Ease(.9f, 1.16f);
            float arc = lift - lower + .12f * catchGrip;
            float tilt = equipped == Weapon.Shotgun ? 19 : 34;
            var home = new Vector3(.126f, -.105f, .52f);
            pistol.localPosition = Vector3.Lerp(pistol.localPosition, home, settle)
                + new Vector3(-.052f, .047f, -.035f) * arc;
            pistol.localRotation = Quaternion.Slerp(pistol.localRotation, Quaternion.Euler(4, -13, 9), settle)
                * Quaternion.Euler(-tilt * arc, -15 * arc, -27 * (Ease(.47f, .98f) - lower));
            viewWrist.localPosition += Vector3.down * (.065f * settle);
            slide.localPosition *= 1 - settle;
            rightGlove.SetBlendShapeWeight(1, 100 * (1 - lower) * (.55f + .45f * catchGrip));
            rightGlove.SetBlendShapeWeight(2, 65 * catchGrip);
            return;
        }

        // Jack turns his pistol upright. Sable lowers hers and dips her hat.
        float salute = Sable ? -.24f * lift : Warden ? -.6f * lift : lift - .35f * lower;
        shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Euler(-17, 0, 13), settle);
        elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.Euler(-12 - 118 * salute, 0, 0), settle);
        pistol.localRotation = Quaternion.Slerp(pistol.localRotation, Quaternion.Euler(84 - 10 * salute, 0, -22), settle);
        float nod = Ease(.75f, 1.13f) - Ease(1.16f, 1.68f);
        float turn = Sable ? -23 : Warden ? 12 : -8;
        jacket.localRotation *= Quaternion.Euler(-4 * nod, turn * lift, 0);
        FitSleeve(gunSleeve, elbow);
        FitSleeve(guardSleeve, offElbow);
        helmet.localRotation = Quaternion.Euler((Sable ? 19 : 8) * nod, turn * (lift - .75f * lower),
            (Sable ? 7 : -4) * lift) * helmet.localRotation;
    }

    internal void Equip(Weapon gun)
    {
        if (gun == equipped) return;
        equipped = gun;
        if (revolver) revolver.SetActive(false);
        if (shotgun) shotgun.SetActive(false);
        bool original = gun == Weapon.Pistol;
        // The Rattler and Sidewinder have the same handle. The Longspur curves back under the fingers.
        if (firstPerson) rightGlove.SetBlendShapeWeight(0, gun == Weapon.Revolver ? 100 : 0);
        carriedPistol.SetActive(!firstPerson && original);
        viewPistol.transform.Find("Frame").gameObject.SetActive(firstPerson && original);
        slide.gameObject.SetActive(firstPerson && original);
        muzzle.localPosition = pistolMuzzle;
        if (original) return;

        bool twin = gun == Weapon.Shotgun;
        ref var model = ref (twin ? ref shotgun : ref revolver);
        if (!model)
        {
            model = Instantiate(twin ? shotgunPrefab : revolverPrefab, firstPerson ? viewPistol.transform : pistol, false);
            model.transform.Find("Knuckles").gameObject.SetActive(!firstPerson);
        }
        model.SetActive(true);
        var root = model.transform;
        load = root.Find(twin ? "Shells" : "Cylinder");
        action = root.Find(twin ? "Barrels" : "Hammer");
        spent = root.Find("Spent");
        if (!spent)
        {
            spent = Instantiate(load, root, false);
            spent.name = "Spent";
            spent.gameObject.SetActive(false);
        }
        socketRest = (twin ? shotgunPrefab : revolverPrefab).transform.Find(load.name).localPosition;
        muzzle.localPosition = root.Find("Bore").localPosition;
    }

    internal void CycleWeapon(float chamber, float raise, float recoil, float reload)
    {
        bool twin = equipped == Weapon.Shotgun;
        float Ease(float from, float to) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, reload));
        float open = Ease(.085f, Eject) * (1 - Ease(Seat, .86f));
        float snap = Ease(Seat, .86f) - Ease(.86f, .96f);
        action.localRotation = Quaternion.Euler(twin ? 43 * open : -36 * Mathf.Max(0, raise - recoil), 0, 0);
        var index = twin ? action.localRotation : Quaternion.AngleAxis(-60 * chamber, Vector3.forward);
        var home = twin ? action.localPosition + index * (socketRest - action.localPosition) : socketRest;
        load.SetLocalPositionAndRotation(home, index);
        bool visible = reload is < Eject or >= .32f;
        if (load.gameObject.activeSelf != visible) load.gameObject.SetActive(visible);
        bool dropping = reload is >= Eject and < .55f;
        if (spent.gameObject.activeSelf != dropping) spent.gameObject.SetActive(dropping);
        if (reload <= 0) return;

        float turn = Ease(.055f, .29f) * (1 - Ease(.79f, 1)) * (1 - fall);
        float reach = Ease(.26f, .62f) * (1 - Ease(Seat, .96f));
        float grip = Ease(.24f, .34f) * (1 - Ease(.71f, .81f));
        float insert = Ease(.61f, Seat);
        // Bring the cylinder in from the left, or feed two shells down the open breech.
        // Both rigs turn their arms, so a reload exposes the same hit zones on either fighter.
        shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Euler(-20, 0, -11), turn);
        elbow.rotation = Quaternion.Slerp(elbow.rotation,
            spine.rotation * Quaternion.FromToRotation(Vector3.down, new(-.155f, .04f, .255f)), turn);
        FitSleeve(gunSleeve, elbow);
        var held = Quaternion.Slerp(elbow.rotation * carry, spine.rotation * Quaternion.Euler(-8, 29, 34), turn);
        if (firstPerson)
        {
            pistol.localPosition += (twin ? new Vector3(.003f, -.016f, -.09f) : new Vector3(-.03f, .018f, -.115f)) * turn;
            // Catch the break action against the palm, or roll the fresh cylinder into the frame.
            float toss = Ease(.12f, Eject) - Ease(Eject, .36f);
            pistol.localPosition += Vector3.up * (.014f * toss - .008f * snap);
            pistol.localRotation *= twin
                ? Quaternion.Euler(-2 * turn + 6 * toss - 8 * snap, 43 * turn, 15 * turn)
                : Quaternion.Euler(-8 * turn, 43 * turn - 5 * toss, 29 * turn + 8 * toss - 11 * snap);
        }
        else pistol.rotation = held;
        Vector3 exit = twin ? index * Vector3.back : Vector3.left;
        if (dropping)
        {
            float t = (reload - Eject) / (.55f - Eject);
            spent.localPosition = home + exit * (.073f + .27f * t);
            spent.position += Vector3.down * (1.55f * t * t);
            spent.localRotation = Quaternion.Euler(230 * t, 0, -320 * t) * index;
        }
        if (reload < Eject)
        {
            load.localPosition += exit * (.073f * Ease(.16f, Eject));
            return;
        }

        var model = load.parent;
        var mouth = home + exit * (.095f * (1 - insert));
        var socket = model.TransformPoint(mouth);
        var hand = firstPerson ? viewGlove : guardHand;
        SetGrip(hand, .62f * grip);
        var palm = new Vector3(.018f, -.34f, -.01f);
        if (firstPerson)
        {
            viewWrist.gameObject.SetActive(true);
            var rotation = GripRotation(new(.15f, .2f, 1), new(.8f, .47f, .55f)) * Quaternion.Inverse(hand.transform.localRotation);
            var hold = viewWrist.InverseTransformPoint(hand.transform.TransformPoint(palm));
            var target = viewWrist.parent.InverseTransformPoint(socket) - rotation * hold + Vector3.left * (.035f * insert);
            var draw = foldedView + Vector3.down * (.245f * Ease(.22f, .34f) * (1 - Ease(.41f, .7f)));
            viewWrist.SetLocalPositionAndRotation(Vector3.Lerp(draw, target, reach), Quaternion.Slerp(WristRest, rotation, reach));
        }
        // The first-person weapon hangs from the camera. Reach for where the body would hold it.
        var bodySocket = elbow.TransformPoint(gunGrip) +
            held * (model.localPosition + model.localRotation * Vector3.Scale(model.localScale, mouth));
        var pickup = spine.TransformPoint(new(-.175f, .055f, .145f));
        guard.localRotation = Quaternion.Slerp(guard.localRotation, Quaternion.Euler(-22, 0, -12), grip);
        FitSleeve(guardSleeve, offElbow);
        var aim = Quaternion.FromToRotation(guard.rotation * palm, Vector3.Lerp(pickup, bodySocket, reach) - offElbow.position);
        offElbow.rotation = Quaternion.Slerp(offElbow.rotation, aim * guard.rotation, Mathf.Max(grip, reach));
        if (reload < Seat) load.position = Vector3.Lerp(hand.transform.TransformPoint(palm), socket, insert);
    }

    public void SetFirstPerson(Transform view)
    {
        firstPerson = true;
        carriedPistol.SetActive(false);
        viewPistol.SetActive(true);
        viewWrist.SetParent(view, false);
        plate.SetParent(viewWrist, false);
        plate.gameObject.SetActive(true);
        injector.SetParent(viewGlove.transform, false);
        injector.SetLocalPositionAndRotation(new(.02f, -.34f, -.012f), StimGrip);
        wristTip = viewWrist.InverseTransformPoint(injector.TransformPoint(StimTip));
        injector.gameObject.SetActive(false);
        foreach (var mesh in GetComponentsInChildren<Renderer>())
            if (!mesh.transform.IsChildOf(pistol) && !mesh.transform.IsChildOf(viewWrist))
                mesh.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        pistol.SetParent(view, false);
        pistol.localScale = Vector3.one * .685f;
    }

    // Only used while the countdown blocks combat. Finish at the ordinary ready pose.
    internal void FaceOff(float secondsLeft, bool portrait = false)
    {
        float Ease(float from, float to) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(from, to, secondsLeft));
        float remaining = settleTime > 0 ? Mathf.Clamp01(secondsLeft / settleTime) : 0;
        float t = Mathf.SmoothStep(0, 1, remaining);
        // Lift one boot at a time as the rival steps in from the wide stance.
        for (int i = 0; i < ankles.Length; i++)
        {
            float side = Mathf.Sign(feetAtRest[i].x);
            // Sable turns out of a staggered stance. The Warden plants one heavy step.
            float step = Mathf.SmoothStep(0, 1, Warden ? (remaining - .15f) / .77f : remaining * 2 - (Sable ? 1 - i : i));
            if (Warden && side < 0) step = 0;
            float lift = 4 * step * (1 - step) * stepHeight;
            ankles[i].localPosition = feetAtRest[i] + new Vector3(side * footSpread * step, lift, side * footStagger * step);
            ankles[i].localRotation = Quaternion.Euler(0, side * 11 * step, 0);
        }
        PoseBody(0, t, 0, 0, 0, hipDrop);
        if (Sable) spine.localRotation *= Quaternion.Euler(0, -26 * t, 0);
        FitLegs(0, 0, 0);
        eye.localRotation = Quaternion.Euler(4 * t, (Sable ? 19 : -6) * t, 2 * t);
        if (portrait && IsJack)
        {
            // Open the shutter as the chin lifts, then focus on the challenger.
            float open = Ease(2.48f, 2.12f);
            float focus = Ease(2.02f, 1.65f);
            iris ??= new MaterialPropertyBlock();
            iris.SetFloat("_Aperture", .1f + .59f * open - .23f * focus);
            optics.SetPropertyBlock(iris);
        }
        else if (iris != null)
        {
            optics.SetPropertyBlock(null);
            iris = null;
        }
        if (portrait)
        {
            // Lift the mask toward the challenger without moving the eye or hit zones.
            float glance = Ease(1.7f, 2.67f);
            helmet.localRotation = (Warden ? Quaternion.Euler(22 * glance, 0, 0)
                : Sable ? Quaternion.Euler(14 * glance, -18 * glance, 5 * glance)
                : Quaternion.Euler(11 * glance, 17 * glance, -6 * glance)) * helmetRest;
            float draw = Ease(2.48f, 1.28f);
            float brace = 4 * draw * (1 - draw);
            jacket.localRotation *= Quaternion.Euler(0, (Sable ? -12 : 7) * brace, Warden ? 0 : -3 * brace);
            if (scarf) scarf.localPosition += new Vector3(Sable ? .047f : -.02f, .026f, .017f) * brace;
        }
        var raised = Sable ? Quaternion.Euler(-18, 0, -13) : Quaternion.Euler(-34, 0, -6);
        var across = Quaternion.FromToRotation(Vector3.down, Sable ? new(.27f, -.115f, .09f) : new(.274f, .115f, .09f));
        guard.localRotation = Quaternion.Slerp(guardRest, raised, t);
        offElbow.localRotation = Quaternion.Slerp(elbowRest, Quaternion.Inverse(raised) * across, t);
        shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Euler(-4, 0, IsJack ? 21 : 15), t);
        elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.Euler(-8, 0, 0), t);
        pistol.localRotation = Quaternion.Slerp(pistol.localRotation, IsJack ? Quaternion.Euler(77, 0, -75) : Quaternion.Euler(91, 0, -54), t);
        if (Sable)
        {
            // Touch the brim as the camera pulls back, then flick the wrist away.
            float tip = Ease(1.48f, 1.04f) * Ease(.36f, .8f);
            var reach = Quaternion.Euler(-101, 0, 1);
            guard.localRotation = Quaternion.Slerp(guard.localRotation, reach, tip);
            offElbow.localRotation = Quaternion.Slerp(offElbow.localRotation,
                Quaternion.Inverse(reach) * Quaternion.Euler(-193, 0, 19), tip);
            shoulder.localRotation *= Quaternion.Euler(16 * t, 0, 2 * t);
        }
        else if (Warden)
        {
            // Keep the weapon upright until the boot lands, then lower it to ready.
            float high = Mathf.SmoothStep(0, 1, remaining * 2.8f);
            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Euler(-32, 0, 39), high);
            elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.Euler(-120, 0, 0), high);
            pistol.localRotation = Quaternion.Slerp(pistol.localRotation, Quaternion.Euler(62, 0, -22), high);
        }
        FitSleeve(gunSleeve, elbow);
        FitSleeve(guardSleeve, offElbow);
    }

    // The Last Shift layers this over the neutral pose while combat is suspended.
    internal void Warn(float alarm, float silence, float cower)
    {
        float glance = alarm * (1 - silence) * (1 - cower);
        if (cower > 0)
        {
            PoseBody(0, cower, 0, 0, 0, .28f);
            FitLegs(cower, 0, 0);
        }
        spine.localRotation *= Quaternion.Euler(22 * cower, 28 * glance, 13 * cower);
        helmet.localRotation = Quaternion.Euler(-33 * glance + 17 * cower, 74 * glance, -7 * silence) * helmet.localRotation;

        // Draw the elbow back and tuck the muzzle down against the outside of the hip.
        shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Euler(27, 0, 3), alarm);
        elbow.localRotation = Quaternion.Slerp(elbow.localRotation, Quaternion.Euler(-41, 0, 0), alarm);
        pistol.localRotation = Quaternion.Slerp(pistol.localRotation, Quaternion.Euler(94, 0, -10), alarm);
        FitSleeve(gunSleeve, elbow);

        // Lift the relaxed fingers to the mask, then shield the eye from the rush.
        var raised = Quaternion.Euler(-46, 0, 21);
        var hush = Quaternion.Euler(-170, 0, 15) * Quaternion.Euler(0, -55, 0);
        guard.localRotation = Quaternion.Slerp(guardRest, raised, silence);
        offElbow.localRotation = Quaternion.Slerp(elbowRest, Quaternion.Inverse(raised) * hush, silence);
        guard.localRotation *= Quaternion.Euler(-24 * cower, 0, -12 * cower);
        if (cower > 0) SetGrip(guardHand, .62f * cower);
        FitSleeve(guardSleeve, offElbow);
    }

    public void Pose(float lean, float duck, float raise, float recoil, float leanDistance, float duckDistance,
        FootPose feet = default, float poseTime = 0)
    {
        // Both lift arcs overlap at the handoff. Plant the lower sole without moving either hit zone.
        float overlap = Mathf.Min(feet.LeftLift, feet.RightLift);
        for (int i = 0; i < ankles.Length; i++)
        {
            float side = Mathf.Sign(feetAtRest[i].x);
            float lift = side < 0 ? feet.LeftLift : feet.RightLift;
            ankles[i].localPosition = feetAtRest[i] + new Vector3(side * feet.Spread * leanDistance, bootLift * lift, 0);
            var roll = Quaternion.Euler(9 * lift, 0, -side * 5 * lift);
            ankles[i].localRotation = roll;
            var boot = ankles[i].GetChild(0);
            var offset = side < 0 ? feet.LeftBoot : feet.RightBoot;
            var unroll = Quaternion.Inverse(roll);
            float swing = Mathf.Max(0, lift - overlap + offset.Y);
            // Change the free boot's arc only. The planted sole and ankle hit zone stay on the shared stride.
            float stride = swing * (Sable ? 1.38f : Warden ? .72f : 1);
            var travel = new Vector3(side * leanDistance * offset.X, bootLift * (stride - lift),
                (Sable ? -.075f : Warden ? .035f : 0) * swing);
            float toe = side * ((Sable ? 7 : Warden ? 14 : 11) + 5 * swing);
            boot.SetLocalPositionAndRotation(unroll * travel, unroll * Quaternion.Euler(9 * stride, toe, -side * 5 * stride));
        }
        float support = feet.LeftLift - feet.RightLift;
        if (fall > 0 && !firstPerson)
        {
            lean = Mathf.Lerp(lean, (Warden ? 0 : Sable ? -.79f : -.48f) * hitSide, fall);
            duck = Mathf.Lerp(duck, 1, Warden ? fall * fall : fall);
            raise *= 1 - fall;
        }
        PoseBody(lean, duck, raise, recoil, leanDistance, duckDistance);
        ShiftWeight(support, feet.Spread, lean, duck, raise, recoil, poseTime);
    }

    // Only the shells move relative to the combat rig. Eyes, weapon and hit zones keep their original paths.
    void ShiftWeight(float support, float spread, float lean, float duck, float raise, float recoil, float poseTime)
    {
        // Brace over the feet as the near shoulder leads. Cap the twist for full-width leans.
        float brace = Mathf.Clamp(lean / .4f, -1, 1);
        float tuck = duck * (2 - duck);
        const float maxSpread = .35f, collarHeight = .6f;
        float idle = (1 - raise) * (1 - tuck) * (1 - Mathf.Abs(brace));
        float breath = idle * chestLift * Mathf.Sin(2 * Mathf.PI * poseTime / breathCycle);
        float sway = idle * Mathf.Sin(2 * Mathf.PI * poseTime / weightCycle);
        if (firstPerson)
        {
            // The loose wrist follows the chest. The gun stays steadier and plants on raise.
            var step = new Vector3(support, -spread, 0) * (pistolSway * (1 - raise));
            wristSway = new Vector3(idleShift * .18f * sway, breath * .45f, 0) - step;
            pistolPosition += new Vector3(idleShift * .1f * sway, breath * .25f, 0);
            pistol.localPosition = pistolPosition;
            // Tighten the fingers on draw and let the wrist absorb the kick without rotating the bore.
            rightGlove.SetBlendShapeWeight(1, 100 * raise);
            rightGlove.SetBlendShapeWeight(2, 100 * recoil);
            PoseGunHand(step, raise);
        }
        float shift = stepShift * support - leanBrace * brace + idleShift * sway;
        float turn = shoulderTurn * (support + .35f * sway) + (shoulderTurn * tuck - leanTurn * brace) * (1 - .6f * raise);
        // Settle into the double plant, then rise over the supporting boot.
        float plant = (spread / maxSpread) * (1 - .55f * Mathf.Abs(support));
        float drop = stepDrop * plant;
        float roll = Mathf.Atan2(shift, collarHeight) * Mathf.Rad2Deg;
        float back = sitBack * tuck;
        float twist = hit switch
        {
            Part.Torso => 12 * hitSide,
            Part.GunArm => 9,
            Part.GuardArm => -9,
            Part.Head => 4 * hitSide,
            _ => 0
        };
        turn += twist * flinch;
        float buckle = hit == Part.Leg ? flinch : 0;
        float snap = hit == Part.Head ? flinch : 0;
        shift += .03f * buckle * hitSide;
        drop += .045f * buckle;
        roll += (3 * buckle + 2 * snap) * hitSide;
        float jolt = 4 * buckle - (hit == Part.Torso ? 6 * flinch : 0);
        float pitch = duckPitch * tuck + jolt;
        float sink = stepDrop * (3 * plant + support * support) * (1 - tuck) * (Sable ? .78f : Warden ? 1.2f : 1);
        float bank = (Warden ? 2 : 4) * support * (1 - .5f * tuck);
        belt.SetLocalPositionAndRotation(new(shift, -drop * .5f - sink, -back),
            Quaternion.Euler(pitch * .5f, -turn, roll * .5f - 2 * sway + bank));
        // Hips fold first. The shooting shoulder takes the kick before the cloth swings out.
        float kick = recoil * recoil;
        jacket.SetLocalPositionAndRotation(new(shift, -drop - sink * .45f, -back),
            Quaternion.Euler(duckPitch * duck + jolt - 2 * kick, turn + shoulderTurn * kick, roll));
        jacket.localScale = new Vector3(1, 1 + breath / collarHeight, 1 + 2 * breath / collarHeight);
        if (scarf)
        {
            float gust = Mathf.Sin(4.1f * poseTime) + .42f * Mathf.Sin(7.7f * poseTime);
            float pull = (.012f * gust - .025f * support - .016f * brace) * (Sable ? 1.45f : 1);
            float lift = stepDrop * Mathf.Max(plant, 4 * duck * (1 - duck));
            float flick = .032f * recoil * (1 - raise);
            scarf.localPosition = new(pull, .013f * tuck + .3f * Mathf.Abs(pull) + lift,
                .009f + .006f * gust + .018f * tuck + .012f * flinch + flick);
            if (hem)
            {
                // The free corners ride up over the belt and lag the hip turn.
                hem.SetLocalPositionAndRotation(new(-.018f * support, lift + .022f * tuck, .024f * tuck + .01f * kick),
                    Quaternion.Euler(-6 * tuck, 5 * support, .8f * gust - bank + 4 * brace));
            }
        }
        helmet.SetLocalPositionAndRotation(new(-.028f * snap * hitSide, -.044f * buckle, back * .6f - .046f * snap + .01f * jolt),
            Quaternion.Euler(chinTuck * tuck - 17 * snap + 22 * fall, 12 * snap * hitSide - sway, lean * headLevel + roll * flinch - sway) * helmetRest);
        // Deflect the gun elbow around the grip, leaving the barrel and muzzle on target.
        float arm = hit == Part.GunArm ? flinch : 0;
        var bend = Quaternion.Euler(9 * arm, 0, -11 * arm);
        gunHand.SetLocalPositionAndRotation(gunGrip - bend * gunGrip, bend);
        FitSleeve(gunSleeve, elbow);
        FitSleeve(guardSleeve, offElbow);

        FitLegs(duck, brace, buckle);
    }

    // Fit the visible legs between the moving belt and planted soles. The collider rig keeps its own pose.
    void FitLegs(float duck, float brace, float buckle)
    {
        var root = transform;
        var rootRotation = root.rotation;
        var facing = rootRotation * Vector3.forward;
        for (int i = 0; i < ankles.Length; i++)
        {
            float side = Mathf.Sign(feetAtRest[i].x);
            var hip = belt.TransformPoint(Vector3.right * (HipHalfWidth * side));
            var ankle = ankles[i].GetChild(0).position;
            var axis = hip - ankle;
            float angle = side * (9 + kneeTurn * (Mathf.Max(0, side * brace) - .5f * duck));
            if (side == hitSide) angle -= side * 24 * buckle;
            var forward = Vector3.ProjectOnPlane(facing, axis).normalized;
            // Ease into extension to avoid a knee snap. Keep the cap near its hit zone even in a deep crouch.
            float bendSq = LegSegmentLength * LegSegmentLength - axis.sqrMagnitude * .25f;
            const float softness = .08f;
            float bend = bendSq >= softness * softness ? Mathf.Sqrt(bendSq)
                : 2 * softness / (3 - bendSq / (softness * softness));
            var target = (ankle + hip) * .5f + Quaternion.AngleAxis(angle, axis) * forward * bend;
            var joint = shins[i].TransformPoint(Vector3.up * (LegSegmentLength * .5f));
            var drift = Vector3.ProjectOnPlane(target - joint, facing);
            target += Vector3.ClampMagnitude(drift, .045f) - drift;
            var knee = ankle + (target - ankle).normalized * LegSegmentLength;
            Fit(shins[i], knee, ankle);
            Fit(thighs[i], knee + (hip - knee).normalized * LegSegmentLength, knee);
        }

        void Fit(Transform bone, Vector3 top, Vector3 bottom)
        {
            var rotation = Quaternion.FromToRotation(Vector3.up, root.InverseTransformDirection(top - bottom));
            bone.GetChild(0).SetPositionAndRotation((top + bottom) * .5f, rootRotation * rotation);
        }
    }

    void FitSleeve(Transform sleeve, Transform joint)
    {
        var socket = sleeve.parent.localPosition;
        var delta = jacket.localPosition + (jacket.localRotation * Vector3.Scale(socket, jacket.localScale) - socket);
        var offset = Quaternion.Inverse(sleeve.parent.localRotation) * delta;
        var arm = joint.localPosition;
        var reach = arm - offset;
        if (joint == elbow && hit == Part.GunArm) reach += joint.localRotation * gunHand.localPosition;
        sleeve.SetLocalPositionAndRotation(offset, Quaternion.FromToRotation(arm, reach));
        sleeve.localScale = new Vector3(1, reach.magnitude / arm.magnitude, 1);
    }

    void PoseBody(float lean, float duck, float raise, float recoil, float leanDistance, float duckDistance)
    {
        // Shift weight over the planted boot, then tilt the torso the rest of the way.
        float slip = lean * leanDistance;
        float weightShift = slip * .66f;
        float slump = firstPerson ? 0 : fall;
        hips.localPosition = new Vector3(weightShift, .90f - duck * duckDistance - weightShift * weightShift - .17f * slump, -.43f * slump);
        float tilt = Mathf.Asin(Mathf.Clamp((slip - weightShift) / eye.localPosition.y, -1, 1)) * Mathf.Rad2Deg;
        spine.localRotation = Quaternion.Euler(32 * slump * slump, -12 * hitSide * slump, -tilt);
        if (slump > 0 && Sable)
            spine.localRotation *= Quaternion.Euler(-15 * slump, -39 * hitSide * slump, 23 * hitSide * slump);
        // Arms hang plumb instead of tilting with the torso, so the trailing arm
        // leaves the line the head and chest just left (P07).
        var plumb = Quaternion.Euler(0, 0, tilt);
        guard.localRotation = plumb * guardRest;

        for (int i = 0; i < ankles.Length; i++)
        {
            var ankle = ankles[i].localPosition;
            var hip = hips.localPosition + Vector3.right * (HipHalfWidth * Mathf.Sign(ankle.x));
            // At full reach let the thigh pivot inside the hip armor instead of splitting the knee.
            var axis = Vector3.ClampMagnitude(hip - ankle, 2 * LegSegmentLength);
            hip = ankle + axis;
            var forward = Vector3.ProjectOnPlane(Vector3.forward, axis).normalized;
            var bend = Mathf.Sqrt(Mathf.Max(0, LegSegmentLength * LegSegmentLength - axis.sqrMagnitude * .25f));
            var knee = (ankle + hip) * .5f + forward * bend;
            Align(thighs[i], hip, knee);
            Align(shins[i], knee, ankle);
        }

        shoulder.localRotation = plumb * Quaternion.Euler(-96 * raise - 4 * recoil, 0, 8 - 13 * raise + 18 * slump);
        elbow.localRotation = Quaternion.Euler(-28 * (1 - raise) - 7 * recoil, 0, 0);
        if (slump > 0)
        {
            // Sable spins away. The Warden braces both arms as the knees give out.
            float sweep = 4 * slump * (1 - slump);
            var arm = Sable ? Quaternion.Euler(-29 + 10 * hitSide, 0, 32 + 58 * sweep)
                : Quaternion.Euler(-23, 0, Warden ? 9 : 26);
            shoulder.localRotation = Quaternion.Slerp(shoulder.localRotation, Quaternion.Inverse(spine.localRotation) * arm, slump);
            if (Sable || Warden)
                guard.localRotation = Quaternion.Slerp(guard.localRotation, Sable
                    ? Quaternion.Euler(-22, 0, -19 - 68 * sweep) : Quaternion.Euler(-45, 0, -9), slump);
        }
        // The slide returns first. The wrist follows through and settles within the same kick window.
        float slideBack = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.54f, .88f, recoil));
        float rebound = Mathf.Sin(2 * Mathf.PI * recoil);
        recoil = (recoil - .24f * rebound) * (equipped switch { Weapon.Revolver => revolverKick, Weapon.Shotgun => shotgunKick, _ => 1 });
        carry = Quaternion.Euler(72 + 24 * raise - 6 * recoil, 0, 0);
        if (firstPerson)
        {
            pistolPosition = Vector3.Lerp(new(.131f, -.075f, .554f), new(.086f, -.077f, .49f), raise);
            pistolPosition.z -= (equipped == Weapon.Shotgun ? .044f : .03f) * recoil;
            // Let the heavier grips roll back into the palm as the barrel settles.
            float twist = equipped switch { Weapon.Revolver => -5 * recoil + 3 * rebound, Weapon.Shotgun => recoil - 2 * rebound, _ => -2 * recoil };
            pistolRotation = Quaternion.Euler(-2 - 5 * raise - 13 * recoil, -11 + 3 * raise + 1.5f * recoil, 7 - 5 * raise + twist);
            if (equipped != Weapon.Pistol)
            {
                pistolPosition += new Vector3(.009f, -.018f, .025f);
                pistolRotation *= Quaternion.Euler(1, -3, -6);
            }
            pistol.SetLocalPositionAndRotation(pistolPosition, pistolRotation);
            slide.localPosition = Vector3.back * (slideTravel * slideBack);
        }
        else
        {
            pistol.localRotation = carry;
        }
    }

    // Draw the first-person pistol as if the camera still looked along the locked shot.
    public void Hold(Quaternion shot) =>
        pistol.SetPositionAndRotation(pistol.parent.position + shot * pistolPosition, shot * pistolRotation);

    public void AimAt(System.Numerics.Vector3 direction, float raise)
    {
        if (raise <= 0 || direction.Z == 0) return;
        pistol.rotation = Quaternion.Slerp(pistol.rotation, Quaternion.LookRotation(direction.ToUnity()), raise * (1 - fall));
    }

    static void Align(Transform bone, Vector3 top, Vector3 bottom)
    {
        bone.localPosition = (top + bottom) * .5f;
        bone.localRotation = Quaternion.FromToRotation(Vector3.up, top - bottom);
    }
}
