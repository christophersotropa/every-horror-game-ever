using UnityEngine;

// A note you can read. It can just be a hint, or it can hand you a digit.
public class NoteClue : PuzzleInteractable
{
    [TextArea(3, 10)]
    public string noteText = "Write the note here.";

    [Tooltip("Which digit of the code this note gives you (0 = first). -1 = it's just a hint.")]
    public int revealsDigit = -1;

    void Reset()
    {
        prompt = "Read note";
    }

    public override void Interact()
    {
        PuzzleManager pm = PuzzleManager.Instance;
        pm.ShowNote(noteText);
        if (revealsDigit >= 0)
            pm.RevealDigit(revealsDigit);
    }
}
