using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class ExitDoor : MonoBehaviour
{
    [Header("References")]
    public ValvePuzzleManager puzzle;       // drag your PuzzleManager here (auto-found if empty)
    public Renderer[] renderers;            // door parts that should glow (auto-found if empty)
    public Light glowLight;                 // optional point light near the door

    [Header("Scene")]
    public string nextSceneName = "Level2"; // must match a scene in Build Profiles > Scene List
    public float loadDelay = 0.5f;          // lets the open sound play before loading

    [Header("Interaction")]
    public float reach = 3.5f;

    [Header("Glow")]
    public Color lockedColor = new Color(0.8f, 0.15f, 0.15f);
    public Color unlockedColor = new Color(0.2f, 1f, 0.35f);
    public float glowStrength = 2f;
    public bool glowWhileLocked = false;    // dim red glow before it unlocks

    [Header("Sounds")]
    public AudioClip unlockClip;
    public AudioClip openClip;
    public AudioClip lockedClip;            // clicking while locked

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP
    static readonly int ColorId = Shader.PropertyToID("_Color");     // Built-in
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    bool unlocked;
    bool loading;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (puzzle == null) puzzle = FindFirstObjectByType<ValvePuzzleManager>();
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>();

        if (puzzle != null) puzzle.onPuzzleSolved.AddListener(Unlock);
        else Debug.LogWarning("ExitDoor: no ValvePuzzleManager found.", this);

        SetGlow(glowWhileLocked ? lockedColor : Color.black, glowWhileLocked ? 0.8f : 0f);
    }

    void OnDestroy()
    {
        if (puzzle != null) puzzle.onPuzzleSolved.RemoveListener(Unlock);
    }

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;

        SetGlow(unlockedColor, glowStrength);
        if (unlockClip) AudioSource.PlayClipAtPoint(unlockClip, transform.position);
    }

    void Update()
    {
        if (loading || cam == null || !ClickPressed()) return;

        // Ray from the center of the screen (first person)
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Ignore)) return;
        if (!hit.collider.transform.IsChildOf(transform)) return;

        if (!unlocked)
        {
            if (lockedClip) AudioSource.PlayClipAtPoint(lockedClip, transform.position);
            return;
        }

        loading = true;
        if (openClip) AudioSource.PlayClipAtPoint(openClip, transform.position);
        Invoke(nameof(LoadNext), loadDelay);
    }

    void LoadNext()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    // Works with the old Input Manager, the new Input System, or both
    bool ClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Mouse.current != null &&
            UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetMouseButtonDown(0)) return true;
#endif
        return false;
    }

    void SetGlow(Color c, float strength)
    {
        foreach (var r in renderers)
        {
            if (r == null) continue;
            Material m = r.material; // instance, so other objects aren't affected
            m.EnableKeyword("_EMISSION");
            m.SetColor(EmissionId, c * strength);
            if (strength > 0f)
            {
                if (m.HasProperty(BaseColorId)) m.SetColor(BaseColorId, c);
                if (m.HasProperty(ColorId)) m.SetColor(ColorId, c);
            }
        }

        if (glowLight)
        {
            glowLight.color = c;
            glowLight.enabled = strength > 0f;
        }
    }
}