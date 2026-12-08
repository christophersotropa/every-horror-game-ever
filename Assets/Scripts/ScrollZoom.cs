using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class ScrollZoom : MonoBehaviour
{
    [Header("Zoom (FOV for perspective, size for orthographic)")]
    public float zoomStep = 5f;       // change per scroll event
    public float smoothing = 8f;

    [Tooltip("Smallest FOV/size (most zoomed in).")]
    public float zoomInLimit = 20f;

    [Tooltip("Largest FOV/size (most zoomed out). The camera starts here.")]
    public float zoomOutLimit = 60f;

    [Header("Sound")]
    public AudioClip zoomClip;
    [Range(0f, 1f)] public float volume = 0.5f;
    public Vector2 pitchRange = new Vector2(0.95f, 1.05f);

    [Tooltip("On: the clip loops while the camera is moving. Off: it plays once, but still cuts off when the zoom stops.")]
    public bool loopWhileZooming = true;

    [Tooltip("How fast the sound fades out after the zoom stops (volume per second).")]
    public float fadeOutSpeed = 6f;

    [Tooltip("Zoom difference below which the camera counts as 'stopped'.")]
    public float settleThreshold = 0.05f;

    private Camera cam;
    private AudioSource audioSource;
    private float targetZoom;
    private float lowLimit;
    private float highLimit;

    void Awake()
    {
        cam = GetComponent<Camera>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.clip = zoomClip;
        audioSource.loop = loopWhileZooming;

        lowLimit = Mathf.Min(zoomInLimit, zoomOutLimit);
        highLimit = Mathf.Max(zoomInLimit, zoomOutLimit);

        // Start fully zoomed out
        targetZoom = highLimit;
        SetZoom(targetZoom);
    }

    void Update()
    {
        if (Mouse.current == null) return;

        bool zoomChanged = false;
        float raw = Mouse.current.scroll.ReadValue().y;

        if (!Mathf.Approximately(raw, 0f))
        {
            float direction = Mathf.Sign(raw); // +1 scroll up (zoom in), -1 scroll down (zoom out)
            float previousTarget = targetZoom;
            targetZoom = Mathf.Clamp(targetZoom - direction * zoomStep, lowLimit, highLimit);
            zoomChanged = !Mathf.Approximately(previousTarget, targetZoom);
        }

        float current = cam.orthographic ? cam.orthographicSize : cam.fieldOfView;
        float next = Mathf.Lerp(current, targetZoom, Time.deltaTime * smoothing);
        SetZoom(Mathf.Clamp(next, lowLimit, highLimit));

        bool moving = Mathf.Abs(next - targetZoom) > settleThreshold;
        UpdateSound(zoomChanged, moving);
    }

    void UpdateSound(bool zoomChanged, bool moving)
    {
        if (zoomClip == null) return;

        // Start the sound when a scroll actually changes the zoom
        if (zoomChanged && !audioSource.isPlaying)
        {
            audioSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
            audioSource.volume = volume;
            audioSource.Play();
        }

        if (!audioSource.isPlaying) return;

        // Hold volume while moving, fade out once the camera settles
        float targetVolume = moving ? volume : 0f;
        audioSource.volume = Mathf.MoveTowards(audioSource.volume, targetVolume, fadeOutSpeed * Time.deltaTime);

        if (!moving && audioSource.volume <= 0.001f)
            audioSource.Stop();
    }

    void SetZoom(float value)
    {
        if (cam.orthographic) cam.orthographicSize = value;
        else cam.fieldOfView = value;
    }
}