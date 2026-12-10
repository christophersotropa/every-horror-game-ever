using UnityEngine;
using UnityEngine.Events;

public class ValvePuzzleManager : MonoBehaviour
{
    public Valve[] valves;

    [Header("Final indicator")]
    public Renderer finalRenderer;
    public Light finalLight;

    [Header("Success")]
    public AudioSource audioSource;
    public AudioClip successClip;
    public Color offColor = new Color(0.8f, 0.15f, 0.15f);
    public Color onColor = new Color(0.2f, 1f, 0.35f);

    public UnityEvent onPuzzleSolved; // hook up doors, etc. in the Inspector

    int completedCount;

    void Start()
    {
        SetFinalLight(false);
        foreach (var v in valves)
            v.Completed += OnValveCompleted;
    }

    void OnDestroy()
    {
        foreach (var v in valves)
            if (v != null) v.Completed -= OnValveCompleted;
    }

    void OnValveCompleted(Valve v)
    {
        completedCount++;
        Debug.Log($"Valve done: {completedCount}/{valves.Length}", this);
        if (completedCount >= valves.Length)
        {
            SetFinalLight(true);
            if (successClip) audioSource.PlayOneShot(successClip);
            onPuzzleSolved?.Invoke();
        }
    }

    void SetFinalLight(bool on)
    {
        Color c = on ? onColor : offColor;

        if (finalRenderer)
        {
            Material m = finalRenderer.material;
            m.color = c;
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", on ? c * 2f : Color.black);
        }

        if (finalLight)
        {
            finalLight.color = c;
            finalLight.enabled = on;
        }
    }

    public void ResetPuzzle()
    {
        completedCount = 0;
        foreach (var v in valves) v.ResetValve();
        SetFinalLight(false);
    }
}