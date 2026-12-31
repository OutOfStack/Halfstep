using UnityEngine;

namespace Halfstep;

public sealed partial class Duel
{
    [SerializeField, Min(1)] float listenTime = 4.5f;
    internal bool OnShift { get; private set; }
    internal bool StillAir => shift is { Time: >= LastShift.Brake } && (shift.Fired || shift.After < 1.2f);
    string shiftAction;
    LastShift shift;
    ShiftDisplay shiftDisplay;
    ShiftHand claw;
    Transform reach;
    Light signal;
    float normalFov;

    bool UpdateShift()
    {
        var action = shiftAction;
        shiftAction = null;
        if (action == "lastShift")
        {
            if (!Choosing) return false;
            standalone = loadout.Choice;
            previousSable = loadout.Sable;
            tuning = loadout.Choice.Preview();
            tuning.RotateWeapons = false;
            tuning.Gun = Weapon.Pistol;
            tuning.roundsToWin = 1;
            SelectRival(false);
            ForgetPlayer();
            OnShift = true;
            normalFov = view.fieldOfView;
            Rules = new DuelRules(tuning);
            Restart();
            return true;
        }
        if (!OnShift) return false;
        if (choose.WasPressedThisFrame() || action == "mainMenu")
        {
            ExitShift();
            return true;
        }
        if (shift == null) return false; // Play the opening round with the ordinary duel rules.
        bool click = attack.WasPressedThisFrame();
        if (shift.Finished)
        {
            if (action == "retryDescent") Descend();
            else if (cancel.WasPressedThisFrame()) ExitShift();
            return true;
        }
        if (cancel.WasPressedThisFrame())
        {
            Focus(Paused);
            shiftDisplay.Present(shift, Paused);
            return true;
        }
        if (Paused) shiftDisplay.Present(shift, true);
        else
        {
            if (shift.Listening)
            {
                var delta = look.ReadValue<Vector2>() * sensitivity;
                angles.x = Mathf.Clamp(angles.x - delta.y, -7, 9);
                angles.y = Mathf.Clamp(angles.y + delta.x, -12, 12);
            }
            AdvanceShift(Time.deltaTime, click);
        }
        return true;
    }

    void Descend()
    {
        Restart();
        hud.SetVisible(false);
        bot.FaceOff(0);
        shift = new LastShift(listenTime);
        lift.Ride(2, 0);
        if (!reach)
        {
            reach = new GameObject("The pit hand").transform;
            reach.SetParent(transform, false);
            claw = new ShiftHand(reach, lift.Iron);
            signal = new GameObject("Last signal").AddComponent<Light>();
            signal.transform.SetParent(transform, false);
            signal.type = LightType.Spot;
            signal.shadows = LightShadows.Soft;
            signal.spotAngle = 91;
            signal.innerSpotAngle = 54;
            signal.range = 9;
        }
        reach.gameObject.SetActive(true);
        signal.enabled = true;
        AdvanceShift(0, false);
    }

    void AdvanceShift(float dt, bool click)
    {
        float before = shift.Time;
        bool decided = shift.Resolved;
        float after = shift.After;
        shift.Advance(dt, click);
        float time = shift.Time;
        float stalled = time - LastShift.Brake;
        float escape = shift.Fired ? 0 : shift.After;
        float attackAge = shift.Fired ? shift.After : 0;
        bool Crossed(float at) => before < at && time >= at;

        if (before < LastShift.Brake && time > 0)
        {
            lift.Ride(2, .5f * Mathf.Min(1, time / LastShift.Brake));
            if (stalled >= 0) lift.Stall();
        }
        if (Crossed(LastShift.Brake + 1)) SetLamps(2);
        if (Crossed(LastShift.Brake + 2)) SetLamps(1);
        if (Crossed(LastShift.Brake + 2.45f)) sound.Strain(.64f);
        if (Crossed(LastShift.Warning + 1.65f)) sound.Strain(.34f);
        effects.Advance(dt);
        if (!decided && shift.Fired)
        {
            sound.Fire(true, Weapon.Pistol);
            sound.Impact(Part.Miss);
            var muzzle = player.muzzle.position;
            effects.Fire(true, Weapon.Pistol, muzzle, (view.transform.TransformPoint(0, 0, 10) - muzzle).normalized);
            sound.Strain(.92f);
        }
        if (escape >= 1.2f && after < 3.1f)
        {
            if (after < 1.2f)
            {
                lift.Release();
                SetLamps(0);
            }
            lift.Ride(2, .5f + .5f * Mathf.InverseLerp(1.2f, 3.1f, escape));
        }
        PoseShift(stalled, escape, attackAge);
        if (shift.Finished) Focus(false);
        shiftDisplay.Present(shift, false);
    }

    void PoseShift(float t, float escape, float rush)
    {
        static float Ease(float a, float b, float v) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, v));
        float alarm = Ease(.1f, .8f, t) * (1 - Ease(1, 2, escape));
        float hush = Ease(1.35f, 2.3f, t) * (1 - Ease(.62f, 1.55f, escape));
        float recoil = shift.Fired ? 1 - Ease(0, .28f, rush) : 0;
        float grab = Ease(2.62f, 3.44f, t) * (1 - Ease(0, .55f, escape)) * (1 - Ease(0, .3f, rush));
        float lunge = Ease(.23f, 1.08f, rush);
        float drop = Ease(1.92f, 2.95f, t) * (1 - Ease(.28f, 1.26f, escape));
        float tremor = t < 0 ? 0 : Mathf.Sin(t * 37) * Mathf.Exp(-6 * t);
        float creep = Ease(0, 3, t) * (1 - Ease(.45f, 2, escape));
        lift.DimShaft(Ease(1.95f, 2.95f, t) * (1 - Ease(.88f, 1.18f, escape)));
        view.fieldOfView = normalFov - 6 * creep;
        float control = (1 - lunge) * (1 - Ease(0, 1, escape));
        view.transform.localRotation = Quaternion.Euler(angles.x * control - 4.4f * creep + 2 * tremor - 2 * recoil,
            angles.y * control - 1.5f * creep, 4 * lunge);
        player.Pose(0, 0, recoil, recoil, leanDistance, duckDistance, default, t);
        player.Guard(0, tuning.shields);
        bot.Pose(0, 0, 0, 0, leanDistance, duckDistance, default, t);
        bot.Guard(0, tuning.shields);
        bot.Inject(0, tuning.QuickHands);
        bot.Warn(alarm, hush, Ease(.07f, .52f, rush));

        var bulb = lamps[0].bounds.center;
        var stalk = bulb + new Vector3(-.32f, 1.55f, 0) * (1 - drop);
        stalk.x += .03f * Mathf.Sin(t * 3) * (1 - grab);
        var target = view.transform.position + view.transform.forward * .57f;
        reach.position = Vector3.Lerp(stalk, target, lunge) + Vector3.left * (1.25f * Mathf.Sin(lunge * Mathf.PI));
        reach.rotation = Quaternion.Euler(-12 * lunge, -20 * lunge, -13 * (1 - drop) + 32 * lunge);
        claw.Pose(grab);
        // A swinging inspection light throws the fingers' shadow across the back wall.
        float swing = -.42f + .28f * Mathf.Cos(t * 1.45f);
        signal.transform.position = reach.position + new Vector3(swing, .32f, -1.02f);
        signal.transform.LookAt(reach.position);
        signal.color = Color.Lerp(new(.58f, .81f, 1), new(1, .038f, .012f), Ease(0, .22f, rush));
        signal.intensity = drop * (16 - 6 * grab + 6 * recoil) * (1 - .93f * lunge);
    }

    void ExitShift()
    {
        shiftDisplay.Hide();
        if (reach)
        {
            reach.gameObject.SetActive(false);
            signal.enabled = false;
        }
        view.fieldOfView = normalFov;
        shift = null;
        OnShift = false;
        ReturnFromLift();
    }
}
