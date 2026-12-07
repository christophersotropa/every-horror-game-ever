using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Goes on the player's camera.
// Shoots a ray from the middle of the screen. If it hits a PuzzleInteractable,
// it shows the prompt ("[E] Read note") and pressing E (or left click) uses it.
public class PuzzleInteractor : MonoBehaviour
{
    public float interactDistance = 3f;
    public Key interactKey = Key.E;
    public bool leftClickAlsoWorks = true;
    public Text promptText;

    Transform cam;

    void Start()
    {
        cam = transform;
        if (GetComponent<Camera>() == null && Camera.main != null)
            cam = Camera.main.transform;
    }

    void Update()
    {
        PuzzleInteractable target = FindTarget();

        if (promptText != null)
            promptText.text = target != null ? "[" + interactKey + "] " + target.prompt : "";

        if (target == null) return;

        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;
        bool pressed = (kb != null && kb[interactKey].wasPressedThisFrame) ||
                       (leftClickAlsoWorks && mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (pressed)
            target.Interact();
    }

    PuzzleInteractable FindTarget()
    {
        Ray ray = new Ray(cam.position, cam.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            PuzzleInteractable p = hit.collider.GetComponentInParent<PuzzleInteractable>();
            if (p != null && p.enabled && p.CanInteract)
                return p;
        }
        return null;
    }

    // Clear the prompt while a puzzle panel is open (this script gets disabled then)
    void OnDisable()
    {
        if (promptText != null) promptText.text = "";
    }
}
