using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// goes on the player's camera
// shoots a ray out of the middle of the screen, and if it hits a puzzle object
// it shows "[E] ..." and pressing E (or left click) uses it
public class PuzzleInteractor : MonoBehaviour
{
    public float interactDistance = 3f;
    public Text promptText;

    void Update()
    {
        promptText.text = "";

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, interactDistance))
        {
            GameObject thing = hit.collider.gameObject;

            bool pressed = false;
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                pressed = true;
            }
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                pressed = true;
            }

            // check what kind of puzzle object we're looking at
            // (GetComponentInParent checks the object AND its parents, in case the collider is on a child mesh)

            NoteClue note = thing.GetComponentInParent<NoteClue>();
            if (note != null)
            {
                promptText.text = "[E] " + note.prompt;
                if (pressed) note.Use();
                return;
            }

            SwitchPanelPuzzle fuseBox = thing.GetComponentInParent<SwitchPanelPuzzle>();
            if (fuseBox != null && !fuseBox.IsSolved())
            {
                promptText.text = "[E] " + fuseBox.prompt;
                if (pressed) fuseBox.Use();
                return;
            }

            SequenceButton button = thing.GetComponentInParent<SequenceButton>();
            if (button != null && !button.puzzle.IsSolved())
            {
                promptText.text = "[E] " + button.prompt;
                if (pressed) button.Use();
                return;
            }

            KeypadPuzzle keypad = thing.GetComponentInParent<KeypadPuzzle>();
            if (keypad != null && !keypad.IsSolved())
            {
                promptText.text = "[E] " + keypad.prompt;
                if (pressed) keypad.Use();
                return;
            }

            TapeRecorder tape = thing.GetComponentInParent<TapeRecorder>();
            if (tape != null && !tape.HasPlayed())
            {
                promptText.text = "[E] " + tape.prompt;
                if (pressed) tape.Use();
                return;
            }
        }
    }

    // clear the prompt when this script gets turned off (while a puzzle is open)
    void OnDisable()
    {
        if (promptText != null)
        {
            promptText.text = "";
        }
    }
}
