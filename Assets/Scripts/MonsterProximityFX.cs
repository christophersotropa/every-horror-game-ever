using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MonsterProximityFX : MonoBehaviour
{
    [Header("References (auto-found if empty)")]
    public Volume volume;
    public Transform player;

    [Header("Distance")]
    public float farDistance = 25f;     // no effect beyond this
    public float nearDistance = 4f;     // full effect at this distance or closer
    public float smoothTime = 0.4f;     // how quickly the effect eases in and out
    public AnimationCurve response = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("At full intensity")]
    public float exposureChange = -2.5f;   // added to the volume's Post Exposure
    public float vignetteTarget = 0.45f;   // skipped if the profile has no Vignette
    public float chromaticTarget = 0.6f;   // skipped if the profile has no Chromatic Aberration

    ColorAdjustments colorAdj;
    Vignette vignette;
    ChromaticAberration chromatic;

    float baseExposure, baseVignette, baseChromatic;
    float intensity, intensityVel;
    MonsterAI[] monsters;

    void Start()
    {
        if (volume == null) volume = FindFirstObjectByType<Volume>();
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (volume == null || player == null)
        {
            Debug.LogError("MonsterProximityFX: needs a Volume and a Player (tag 'Player').", this);
            enabled = false;
            return;
        }

        monsters = FindObjectsByType<MonsterAI>(FindObjectsSortMode.None);

        // .profile gives a runtime copy, so your saved profile asset is never changed
        VolumeProfile profile = volume.profile;

        if (profile.TryGet(out colorAdj))
        {
            baseExposure = colorAdj.postExposure.value;
            colorAdj.postExposure.overrideState = true;
        }
        else Debug.LogWarning("MonsterProximityFX: add a Color Adjustments override to the profile for the exposure effect.", this);

        if (profile.TryGet(out vignette))
        {
            baseVignette = vignette.intensity.value;
            vignette.intensity.overrideState = true;
        }

        if (profile.TryGet(out chromatic))
        {
            baseChromatic = chromatic.intensity.value;
            chromatic.intensity.overrideState = true;
        }
    }

    void Update()
    {
        float nearest = float.MaxValue;
        foreach (var m in monsters)
        {
            if (m == null) continue;
            float d = Vector3.Distance(m.transform.position, player.position);
            if (d < nearest) nearest = d;
        }

        // 0 when far, 1 when near
        float target = response.Evaluate(Mathf.InverseLerp(farDistance, nearDistance, nearest));
        intensity = Mathf.SmoothDamp(intensity, target, ref intensityVel, smoothTime);

        if (colorAdj != null)
            colorAdj.postExposure.value = baseExposure + exposureChange * intensity;

        if (vignette != null)
            vignette.intensity.value = Mathf.Lerp(baseVignette, vignetteTarget, intensity);

        if (chromatic != null)
            chromatic.intensity.value = Mathf.Lerp(baseChromatic, chromaticTarget, intensity);
    }

    void OnDisable()
    {
        if (colorAdj != null) colorAdj.postExposure.value = baseExposure;
        if (vignette != null) vignette.intensity.value = baseVignette;
        if (chromatic != null) chromatic.intensity.value = baseChromatic;
    }
}