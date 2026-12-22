using UnityEngine;

namespace Halfstep;

public sealed class DuelFighter : MonoBehaviour
{
    [SerializeField] Transform eye;
    [SerializeField] internal Transform muzzle;
    [SerializeField] Transform hips, spine, shoulder, guard, elbow, pistol;
    [SerializeField] Transform[] thighs, shins, ankles;
    [SerializeField] Vector3 shieldSize = new(.56f, .655f, .035f);
    [SerializeField] Vector3 shieldOffset = new(0, -.4675f, .38f);
    BoxCollider shield;
    Transform plate, injector, dose, offElbow;
    public Transform Eye => eye;
    bool firstPerson;
    Quaternion guardRest, elbowRest, pistolRotation;
    Vector3 pistolPosition;

    void Awake()
    {
        guardRest = guard.localRotation;
        offElbow = guard.Find("Elbow");
        elbowRest = offElbow.localRotation;
    }

    public void CreateEquipment(Material metal, Material light)
    {
        var zone = new GameObject("Shield");
        zone.transform.SetParent(transform, false);
        shield = zone.AddComponent<BoxCollider>();
        shield.size = shieldSize;
        zone.AddComponent<HitZone>().part = Part.Shield;
        plate = Panel("Plate", zone.transform, metal, Vector3.zero, shieldSize);
        Panel("Guard light", plate, light, new Vector3(0, .39f, .51f), new Vector3(.65f, .035f, .1f));
        Panel("Inner rim", plate, light, new Vector3(.22f, .493f, -.51f), new Vector3(.42f, .005f, .1f));

        injector = new GameObject("Stim injector").transform;
        injector.SetParent(offElbow, false);
        injector.localPosition = new Vector3(0, -.32f, 0);
        Panel("Grip", injector, metal, Vector3.up * .027f, new Vector3(.052f, .115f, .052f));
        Panel("Collar", injector, light, Vector3.down * .03f, new Vector3(.054f, .006f, .054f));
        Panel("Plunger", injector, metal, Vector3.down * .066f, new Vector3(.024f, .06f, .024f));
        dose = Panel("Dose", injector, light, Vector3.down * .066f, new Vector3(.034f, .06f, .034f));
        Panel("Tip", injector, metal, Vector3.down * .107f, new Vector3(.043f, .028f, .043f));
        Panel("Nozzle", injector, metal, Vector3.down * .13f, new Vector3(.02f, .022f, .02f));
        injector.gameObject.SetActive(false);

        static Transform Panel(string label, Transform parent, Material material, Vector3 position, Vector3 size)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = label;
            Destroy(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().sharedMaterial = material;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = size;
            return part.transform;
        }
    }

    public void Inject(float progress)
    {
        bool active = progress is > 0 and < 1;
        injector.gameObject.SetActive(active);
        offElbow.localRotation = elbowRest;
        if (!active) return;

        float reach = Mathf.SmoothStep(0, 1, Mathf.Min(progress, 1 - progress) * 4);
        guard.localRotation = Quaternion.Slerp(guardRest, Quaternion.Euler(-54, 0, 0), reach);
        var across = Quaternion.FromToRotation(Vector3.down, new Vector3(.22f, .17f, -.09f));
        offElbow.localRotation = Quaternion.Slerp(elbowRest, Quaternion.Inverse(guard.localRotation) * across, reach);
        dose.localScale = new Vector3(.034f, .06f * (1 - progress), .034f);
        dose.localPosition = Vector3.down * (.066f + .03f * progress);
        if (firstPerson)
        {
            injector.localPosition = Vector3.Lerp(new(-.28f, -.32f, .43f), new(-.15f, -.09f, .43f), reach);
            injector.localRotation = Quaternion.Euler(-18, 0, 85 + 30 * reach);
        }
    }

    public void Guard(float amount)
    {
        shield.enabled = amount >= 1;
        plate.gameObject.SetActive(amount > 0);
        if (amount <= 0) return;
        shield.transform.position = eye.position + transform.rotation * shieldOffset;
        guard.localRotation *= Quaternion.Euler(-20 * amount, 0, 30 * amount);
        // Keep the near-camera model below the sights. Both world colliders stay attached to the chest.
        float down = 1 - amount;
        plate.localPosition = (firstPerson ? new Vector3(-.18f, -.375f, .52f) : Vector3.zero)
            + new Vector3(-.32f, -.42f, 0) * down;
        plate.localRotation = Quaternion.Euler(0, 35 * down, 20 * down);
    }

    public void SetFirstPerson(Transform view)
    {
        firstPerson = true;
        plate.SetParent(view, false);
        injector.SetParent(view, false);
        injector.localScale = Vector3.one * .78f;
        foreach (var mesh in GetComponentsInChildren<Renderer>())
            if (!mesh.transform.IsChildOf(pistol) && !mesh.transform.IsChildOf(plate))
                mesh.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        pistol.SetParent(view, false);
        pistol.localScale = Vector3.one * .77f;
    }

    public void Pose(float lean, float duck, float raise, float recoil, float leanDistance, float duckDistance)
    {
        // Shift weight over the planted boot, then tilt the torso the rest of the way.
        float slip = lean * leanDistance;
        float weightShift = slip * .66f;
        hips.localPosition = new Vector3(weightShift, .90f - duck * duckDistance - weightShift * weightShift, 0);
        float tilt = Mathf.Asin(Mathf.Clamp((slip - weightShift) / eye.localPosition.y, -1, 1)) * Mathf.Rad2Deg;
        spine.localRotation = Quaternion.Euler(0, 0, -tilt);
        // Arms hang plumb instead of tilting with the torso, so the trailing arm
        // leaves the line the head and chest just left (P07).
        var plumb = Quaternion.Euler(0, 0, tilt);
        guard.localRotation = plumb * guardRest;

        for (int i = 0; i < ankles.Length; i++)
        {
            var ankle = ankles[i].localPosition;
            var hip = hips.localPosition + Vector3.right * (.105f * Mathf.Sign(ankle.x));
            // Bend both equal-length links forward while each boot stays planted.
            var axis = hip - ankle;
            var forward = Vector3.ProjectOnPlane(Vector3.forward, axis).normalized;
            var bend = Mathf.Sqrt(Mathf.Max(0, .41f * .41f - axis.sqrMagnitude * .25f));
            var knee = (ankle + hip) * .5f + forward * bend;
            Align(thighs[i], hip, knee);
            Align(shins[i], knee, ankle);
        }

        shoulder.localRotation = plumb * Quaternion.Euler(-96 * raise - 4 * recoil, 0, 8 - 13 * raise);
        elbow.localRotation = Quaternion.Euler(-28 * (1 - raise) - 7 * recoil, 0, 0);
        if (firstPerson)
        {
            pistolPosition = new Vector3(.135f - .062f * raise, -.129f + .031f * raise, .41f - .035f * recoil);
            pistolRotation = Quaternion.Euler(2 - 7 * raise - 14 * recoil, -12, -6 + 5 * raise);
            pistol.SetLocalPositionAndRotation(pistolPosition, pistolRotation);
        }
        else
        {
            pistol.localRotation = Quaternion.Euler(72 + 24 * raise - 6 * recoil, 0, 0);
        }
    }

    // Draw the first-person pistol as if the camera still looked along the locked shot.
    public void Hold(Quaternion shot) =>
        pistol.SetPositionAndRotation(pistol.parent.position + shot * pistolPosition, shot * pistolRotation);

    public void AimAt(System.Numerics.Vector3 direction, float raise)
    {
        if (raise <= 0 || direction.Z == 0) return;
        var shot = new Vector3(direction.X, direction.Y, direction.Z);
        pistol.rotation = Quaternion.Slerp(pistol.rotation, Quaternion.LookRotation(shot), raise);
    }

    static void Align(Transform bone, Vector3 top, Vector3 bottom)
    {
        bone.localPosition = (top + bottom) * .5f;
        bone.localRotation = Quaternion.FromToRotation(Vector3.up, top - bottom);
    }
}
