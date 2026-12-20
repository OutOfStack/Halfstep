using UnityEngine;

namespace Halfstep;

public sealed class DuelFighter : MonoBehaviour
{
    [SerializeField] Transform eye;
    [SerializeField] internal Transform muzzle;
    [SerializeField] Transform hips, spine, shoulder, guard, elbow, pistol;
    [SerializeField] Transform[] thighs, shins, ankles;
    public Transform Eye => eye;
    bool firstPerson;
    Quaternion guardRest, pistolRotation;
    Vector3 pistolPosition;

    void Awake() => guardRest = guard.localRotation;

    public void SetFirstPerson(Transform view)
    {
        firstPerson = true;
        foreach (var mesh in GetComponentsInChildren<Renderer>())
            if (!mesh.transform.IsChildOf(pistol))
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

    static void Align(Transform bone, Vector3 top, Vector3 bottom)
    {
        bone.localPosition = (top + bottom) * .5f;
        bone.localRotation = Quaternion.FromToRotation(Vector3.up, top - bottom);
    }
}
