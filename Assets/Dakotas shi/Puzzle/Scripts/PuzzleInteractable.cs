using UnityEngine;

// Base class for anything you can look at and press E on.
// Notes, the fuse box, the buttons and the keypad all build on this.
public abstract class PuzzleInteractable : MonoBehaviour
{
    [Tooltip("What shows on screen when you look at it, like \"Read note\"")]
    public string prompt = "Interact";

    // Puzzles turn this off once they're solved so the prompt goes away
    public virtual bool CanInteract => true;

    public abstract void Interact();
}
