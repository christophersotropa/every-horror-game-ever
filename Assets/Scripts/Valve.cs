using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(AudioSource))]
public class Valve : MonoBehaviour
{
    [Header("Indicator (optional, can be children or separate objects)")]
    public Renderer indicatorRenderer;   // the green light mesh
    public Light indicatorLight;         // optional point light

    [Header("Settings")]
    public int clicksRequired = 3;
    public float degreesPerClick = 120f;
    public float turnTime = 0.4f;
    public Vector3 turnAxis = Vector3.up; // local axis; change if it spins the wrong way

    [Header("Colors")]
    public Color offColor = new Color(0.8f, 0.15f, 0.15f);
    public Color onColor = new Color(0.2f, 1f, 0.35f);

    [Header("Sounds")]
    public AudioClip clickClip;
    public AudioClip completeClip;

    public bool IsComplete { get; private set; }
    public event Action<Valve> Completed;

    AudioSource audioSource;
    int clicks;
    bool turning;
    Quaternion startRotation;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        startRotation = transform.localRotation;
        SetIndicator(false);
    }

    void OnMouseDown()
    {
        if (IsComplete || turning) return;
        StartCoroutine(TurnOnce());
    }

    IEnumerator TurnOnce()
    {
        turning = true;
        clicks++;

        // Pitch rises slightly each click for feedback
        audioSource.pitch = 0.9f + clicks * 0.1f;
        if (clickClip) audioSource.PlayOneShot(clickClip);

        float from = (clicks - 1) * degreesPerClick;
        float to = clicks * degreesPerClick;
        float t = 0f;

        while (t < turnTime)
        {
            t += Time.deltaTime;
            float eased = Mathf.SmoothStep(0f, 1f, t / turnTime);
            float angle = Mathf.Lerp(from, to, eased);
            transform.localRotation = startRotation * Quaternion.AngleAxis(angle, turnAxis);
            yield return null;
        }

        transform.localRotation = startRotation * Quaternion.AngleAxis(to, turnAxis);

        if (clicks >= clicksRequired)
        {
            IsComplete = true;
            SetIndicator(true);
            audioSource.pitch = 1f;
            if (completeClip) audioSource.PlayOneShot(completeClip);
            Completed?.Invoke(this);
        }

        turning = false;
    }

    void SetIndicator(bool on)
    {
        Color c = on ? onColor : offColor;

        if (indicatorRenderer)
        {
            Material m = indicatorRenderer.material; // instance, so valves don't share color
            m.color = c;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", on ? c * 2f : Color.black);
        }

        if (indicatorLight)
        {
            indicatorLight.color = c;
            indicatorLight.enabled = on;
        }
    }

    public void ResetValve()
    {
        StopAllCoroutines();
        clicks = 0;
        turning = false;
        IsComplete = false;
        transform.localRotation = startRotation;
        SetIndicator(false);
    }
}