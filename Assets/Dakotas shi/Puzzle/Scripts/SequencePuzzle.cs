using UnityEngine;


public class SequencePuzzle : MonoBehaviour
{
    
    public int revealsDigit = 2;

    
    public SequenceButton[] correctOrder;

    private int nextButton = 0; 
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

   
    public void ButtonPressed(SequenceButton button)
    {
        if (solved)
        {
            return;
        }

        if (button == correctOrder[nextButton])
        {
            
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
