using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CameraFlash : MonoBehaviour
{
    [Header("Screen Flash")]
    public Color flashColor = Color.white;
    [Range(0f, 1f)] public float peakAlpha = 0.9f;   // how bright the screen flash gets
    public float fadeInTime = 0.03f;                 // near-instant pop
    public float fadeOutTime = 0.35f;                // how long the screen flash takes to fade
    public float cooldown = 0.5f;                    // seconds before you can flash again

    [Header("Light (optional)")]
    public Light flashLight;
    public float flashLightIntensity = 5f;
    [Tooltip("Seconds the light stays at full brightness.")]
    public float lightHoldTime = 0.5f;
    [Tooltip("Seconds the light takes to fade out after the hold.")]
    public float lightFadeTime = 1f;

    [Header("Sound (optional)")]
    public AudioClip flashSound;
    [Range(0f, 1f)] public float soundVolume = 1f;

    private CanvasGroup group;
    private AudioSource audioSource;
    private float lastFlashTime = -999f;
    private float timer = 0f;
    private bool flashing = false;

    void Awake()
    {
        // Canvas
        GameObject canvasObj = new GameObject("FlashCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // below the center dot (1000), above everything else

        group = canvasObj.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        // Full-screen image
        GameObject imgObj = new GameObject("Flash");
        imgObj.transform.SetParent(canvasObj.transform, false);
        Image img = imgObj.AddComponent<Image>();
        img.color = flashColor;
        img.raycastTarget = false;

        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Audio
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        if (flashLight != null) flashLight.enabled = false;
    }

    void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame &&
            Time.time - lastFlashTime >= cooldown)
        {
            TriggerFlash();
        }

        if (flashing) UpdateFlash();
    }

    void TriggerFlash()
    {
        lastFlashTime = Time.time;
        timer = 0f;
        flashing = true;

        if (flashSound != null)
            audioSource.PlayOneShot(flashSound, soundVolume);

        if (flashLight != null)
        {
            flashLight.intensity = flashLightIntensity;
            flashLight.enabled = true;
        }
    }

    void UpdateFlash()
    {
        timer += Time.deltaTime;

        // Screen flash: quick ramp up, then fade out
        float screenTotal = fadeInTime + fadeOutTime;
        float screenT = 0f;
        if (timer < fadeInTime)
            screenT = timer / Mathf.Max(fadeInTime, 0.0001f);
        else if (timer < screenTotal)
            screenT = 1f - (timer - fadeInTime) / Mathf.Max(fadeOutTime, 0.0001f);

        group.alpha = Mathf.Clamp01(screenT) * peakAlpha;

        // Light: hold at full, then fade out (independent of the screen flash)
        float lightTotal = lightHoldTime + lightFadeTime;
        if (flashLight != null)
        {
            float lightT = 0f;
            if (timer < lightHoldTime)
                lightT = 1f;
            else if (timer < lightTotal)
                lightT = 1f - (timer - lightHoldTime) / Mathf.Max(lightFadeTime, 0.0001f);

            flashLight.intensity = Mathf.Clamp01(lightT) * flashLightIntensity;
        }

        // Finish once both the screen flash and the light are done
        float endTime = flashLight != null ? Mathf.Max(screenTotal, lightTotal) : screenTotal;
        if (timer >= endTime)
        {
            flashing = false;
            group.alpha = 0f;
            if (flashLight != null) flashLight.enabled = false;
        }
    }
}