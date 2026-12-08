using UnityEngine;

// press the buttons on the wall in the right order to get a number
// wrong button = start over
public class SequencePuzzle : MonoBehaviour
{
    // which number of the code this gives you (0 = first number)
    public int revealsDigit = 2;

    // drag the buttons in here in the RIGHT order
    public SequenceButton[] correctOrder;

    private int nextButton = 0; // which button in the order we're waiting for
    private bool solved = false;
    private PuzzleManager puzzleManager;

    void Start()
    {
        puzzleManager = FindAnyObjectByType<PuzzleManager>();
    }

    public bool IsSolved()
    {
        return solved;
    }

    // the buttons call this when they get pressed
    public void ButtonPressed(SequenceButton button)
    {
        if (solved)
        {
            return;
        }

        if (button == correctOrder[nextButton])
        {
            // right button
            nextButton++;
            button.Flash(Color.white);
            puzzleManager.PlaySound(puzzleManager.clickSound);

            if (nextButton == correctOrder.Length)
            {
                solved = true;
                for (int i = 0; i < correctOrder.Length; i++)
                {
                    correctOrder[i].SetColor(Color.green);
                }
                puzzleManager.RevealDigit(revealsDigit);
            }
        }
        else
        {
            // wrong button, start over
            nextButton = 0;
            for (int i = 0; i < correctOrder.Length; i++)
            {
                correctOrder[i].Flash(Color.red);
            }
            puzzleManager.WrongAnswer();
            puzzleManager.ShowMessage("Wrong order. Start over.", 2f);
        }
    }
}
