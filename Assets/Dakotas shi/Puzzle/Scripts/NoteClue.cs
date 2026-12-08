using UnityEngine;

// a note you can read. it can just be a hint, or it can give you a number
public class NoteClue : MonoBehaviour
{
    public string prompt = "Read note";

    [TextArea(3, 10)]
    public string noteText = "Write the note here.";

    // which number of the code this note gives you (0 = first number). -1 = just a hint
    public int revealsDigit = -1;

    private PuzzleManager puzzleManager;

    void Start()
    {
        puzzleManager = FindAnyObjectByType<PuzzleManager>();
    }

    public void Use()
    {
        puzzleManager.ShowNote(noteText);

        if (revealsDigit >= 0)
        {
            puzzleManager.RevealDigit(revealsDigit);
        }
    }
}
