using UnityEngine;
using UnityEngine.Events;

// Press the buttons in the world in the right order to get a digit.
// Wrong button = everything resets.
public class SequencePuzzle : MonoBehaviour
{
    [Tooltip("Which digit of the code this gives you (0 = first)")]
    public int revealsDigit = 2;

    [Tooltip("Drag the buttons in here in the CORRECT order")]
    public SequenceButton[] correctOrder;

    public UnityEvent onSolved;

    int progress;
    bool solved;

    public bool Solved => solved;

    public void Press(SequenceButton button)
    {
        if (solved || correctOrder.Length == 0) return;
        PuzzleManager pm = PuzzleManager.Instance;

        if (button == correctOrder[progress])
        {
            progress++;
            button.Flash(Color.white);
            pm.PlaySound(pm.clickSound);

            if (progress >= correctOrder.Length)
            {
                solved = true;
                foreach (SequenceButton b in correctOrder) b.SetColor(Color.green);
                pm.RevealDigit(revealsDigit);
                onSolved.Invoke();
            }
        }
        else
        {
            progress = 0;
            foreach (SequenceButton b in correctOrder) b.Flash(Color.red);
            pm.PlaySound(pm.wrongSound);
            pm.ShowMessage("Wrong order. Start over.", 2f);
        }
    }
}
