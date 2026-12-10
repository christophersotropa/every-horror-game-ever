using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Camera))]
public class VHSAutoFocus : MonoBehaviour
{
    [Header("References")]
    public Volume volume;                       // Volume with a Depth of Field override
    public LayerMask focusMask = ~0;            // exclude your Player layer here

    [Header("Focus Range")]
    public float minFocusDistance = 0.5f;
    public float maxFocusDistance = 50f;

    [Header("Camcorder Behavior")]
    [Tooltip("How far the focus point must move before the camera bothers to refocus.")]
    public float refocusThreshold = 0.5f;
    [Tooltip("Seconds the camera waits before it starts refocusing (the 'lag').")]
    public float refocusDelay = 0.25f;
    [Tooltip("Spring strength. Higher = faster refocus.")]
    public float stiffness = 25f;
    [Tooltip("Spring damping. Lower = more overshoot and hunting. Around 4 to 6 feels right.")]
    public float damping = 5f;

    [Header("Extra Imperfection")]
    [Tooltip("Tiny constant focus wobble, like a cheap lens motor.")]
    public float jitterAmount = 0.03f;
    public float jitterSpeed = 1.5f;

    private DepthOfField dof;
    private float lockedTarget;     // distance the camera has decided to focus on
    private float current;          // actual focus distance being applied
    private float velocity;
    private float delayTimer;

    void Start()
    {
        if (volume == null || !volume.profile.TryGet(out dof))
        {
            Debug.LogWarning("VHSAutoFocus: assign a Volume that has a Depth of Field override.");
            enabled = false;
            return;
        }

        dof.mode.Override(DepthOfFieldMode.Bokeh);

        lockedTarget = GetFocusDistance();
        current = lockedTarget;
        ApplyFocus(current);
    }

    void Update()
    {
        float rawTarget = GetFocusDistance();

        // Only refocus if the subject moved far enough AND the delay has passed
        if (Mathf.Abs(rawTarget - lockedTarget) > refocusThreshold)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= refocusDelay)
            {
                lockedTarget = rawTarget;
                delayTimer = 0f;
            }
        }
        else
        {
            delayTimer = 0f;
        }

        // Underdamped spring: overshoots, then settles (the "hunting" look)
        float dt = Mathf.Min(Time.deltaTime, 0.033f);
        float accel = (lockedTarget - current) * stiffness - velocity * damping;
        velocity += accel * dt;
        current += velocity * dt;

        float jitter = (Mathf.PerlinNoise(Time.time * jitterSpeed, 0.5f) - 0.5f) * 2f * jitterAmount;
        ApplyFocus(current + jitter);
    }

    float GetFocusDistance()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                maxFocusDistance, focusMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Clamp(hit.distance, minFocusDistance, maxFocusDistance);
        }
        return maxFocusDistance; // nothing hit: focus far away
    }

    void ApplyFocus(float distance)
    {
        dof.focusDistance.Override(Mathf.Clamp(distance, 0.1f, maxFocusDistance));
    }
}