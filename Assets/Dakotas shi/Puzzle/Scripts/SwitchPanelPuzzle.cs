using UnityEngine;
using UnityEngine.UI;


public class SwitchPanelPuzzle : MonoBehaviour
{
    public string prompt = "Open fuse box";

    
    public int revealsDigit = 1;

    
    public bool[] solution = { true, false, true, true };

    // UI
    public GameObject panel;
    public Button[] switchButtons;
    public Text statusText;

    public Color onColor = new Color(0.3f, 0.8f, 0.3f);
    public Color offColor = new Color(0.35f, 0.1f, 0.1f);

    private bool[] switchIsOn = new bool[4];
    private bool solved = false;
    private PuzzleManager puzzleManager;

    void Start()
    {
        puzzleManager = FindAnyObjectByType<PuzzleManager>();

        switchButtons[0].onClick.AddListener(Switch1);
        switchButtons[1].onClick.AddListener(Switch2);
        switchButtons[2].onClick.AddListener(Switch3);
        switchButtons[3].onClick.AddListener(Switch4);

        panel.SetActive(false);
        UpdateSwitches();
    }

    public bool IsSolved()
    {
        return solved;
    }

    public void Use()
    {
        puzzleManager.OpenPanel(panel);
    }

    void Switch1() { FlipSwitch(0); }
    void Switch2() { FlipSwitch(1); }
    void Switch3() { FlipSwitch(2); }
    void Switch4() { FlipSwitch(3); }

    void FlipSwitch(int number)
    {
        puzzleManager.ClearButtonSelection();
        if (solved)
        {
            return;
        }

        switchIsOn[number] = !switchIsOn[number];
        puzzleManager.PlaySound(puzzleManager.clickSound);
        UpdateSwitches();
        CheckSolution();
    }

    
    void UpdateSwitches()
    {
        for (int i = 0; i < 4; i++)
        {
            Text label = switchButtons[i].GetComponentInChildren<Text>();

            if (switchIsOn[i])
            {
                label.text = (i + 1) + "\nON";
                switchButtons[i].image.color = onColor;
            }
            else
            {
                label.text = (i + 1) + "\nOFF";
                switchButtons[i].image.color = offColor;
            }
        }
    }

    void CheckSolution()
    {
        for (int i = 0; i < 4; i++)
        {
            if (switchIsOn[i] != solution[i])
            {
                return; 
            }
        }

        solved = true;
        statusText.text = "POWER RESTORED";
        Invoke("Finish", 1f);
    }

    void Finish()
    {
        puzzleManager.ClosePanel();
        puzzleManager.RevealDigit(revealsDigit);
    }
}
