using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// the final lock: a keypad on screen. type the code and press ENT
// you can click the buttons or type with your number keys
public class KeypadPuzzle : MonoBehaviour
{
    public string prompt = "Use keypad";

    // UI
    public GameObject panel;
    public Button[] digitButtons; // slot 0 = the "0" button, slot 1 = "1", and so on
    public Button clearButton;
    public Button enterButton;
    public Text displayText;

    // what happens when the code is right
    public PuzzleDoor doorToOpen;
    public string sceneToLoad = ""; // leave empty to stay in this scene
    public float sceneLoadDelay = 3f;

    private string typedCode = "";
    private bool solved = false;
    private bool showingWrong = false;
    private PuzzleManager puzzleManager;

    void Start()
    {
        puzzleManager = FindAnyObjectByType<PuzzleManager>();

        digitButtons[0].onClick.AddListener(Press0);
        digitButtons[1].onClick.AddListener(Press1);
        digitButtons[2].onClick.AddListener(Press2);
        digitButtons[3].onClick.AddListener(Press3);
        digitButtons[4].onClick.AddListener(Press4);
        digitButtons[5].onClick.AddListener(Press5);
        digitButtons[6].onClick.AddListener(Press6);
        digitButtons[7].onClick.AddListener(Press7);
        digitButtons[8].onClick.AddListener(Press8);
        digitButtons[9].onClick.AddListener(Press9);
        clearButton.onClick.AddListener(ClearCode);
        enterButton.onClick.AddListener(SubmitCode);

        panel.SetActive(false);
    }

    void Update()
    {
        // typing with the keyboard, only while the keypad is open
        if (!panel.activeSelf || Keyboard.current == null)
        {
            return;
        }

        Keyboard kb = Keyboard.current;
        if (kb.digit0Key.wasPressedThisFrame) PressDigit(0);
        if (kb.digit1Key.wasPressedThisFrame) PressDigit(1);
        if (kb.digit2Key.wasPressedThisFrame) PressDigit(2);
        if (kb.digit3Key.wasPressedThisFrame) PressDigit(3);
        if (kb.digit4Key.wasPressedThisFrame) PressDigit(4);
        if (kb.digit5Key.wasPressedThisFrame) PressDigit(5);
        if (kb.digit6Key.wasPressedThisFrame) PressDigit(6);
        if (kb.digit7Key.wasPressedThisFrame) PressDigit(7);
        if (kb.digit8Key.wasPressedThisFrame) PressDigit(8);
        if (kb.digit9Key.wasPressedThisFrame) PressDigit(9);
        if (kb.backspaceKey.wasPressedThisFrame) ClearCode();
        if (kb.enterKey.wasPressedThisFrame) SubmitCode();
    }

    public bool IsSolved()
    {
        return solved;
    }

    public void Use()
    {
        typedCode = "";
        UpdateDisplay();
        puzzleManager.OpenPanel(panel);
    }

    void Press0() { PressDigit(0); }
    void Press1() { PressDigit(1); }
    void Press2() { PressDigit(2); }
    void Press3() { PressDigit(3); }
    void Press4() { PressDigit(4); }
    void Press5() { PressDigit(5); }
    void Press6() { PressDigit(6); }
    void Press7() { PressDigit(7); }
    void Press8() { PressDigit(8); }
    void Press9() { PressDigit(9); }

    void PressDigit(int number)
    {
        puzzleManager.ClearButtonSelection();
        if (solved || showingWrong)
        {
            return;
        }
        if (typedCode.Length >= puzzleManager.code.Length)
        {
            return; // already typed enough numbers
        }

        typedCode = typedCode + number;
        puzzleManager.PlaySound(puzzleManager.clickSound);
        UpdateDisplay();
    }

    void ClearCode()
    {
        puzzleManager.ClearButtonSelection();
        if (solved || showingWrong)
        {
            return;
        }

        typedCode = "";
        UpdateDisplay();
    }

    void SubmitCode()
    {
        puzzleManager.ClearButtonSelection();
        if (solved || showingWrong)
        {
            return;
        }

        if (puzzleManager.CheckCode(typedCode))
        {
            solved = true;
            displayText.text = "OPEN";
            Invoke("OpenDoor", 1f);
        }
        else
        {
            showingWrong = true;
            displayText.text = "WRONG";
            puzzleManager.WrongAnswer();
            Invoke("ResetAfterWrong", 1f);
        }
    }

    void ResetAfterWrong()
    {
        showingWrong = false;
        typedCode = "";
        UpdateDisplay();
    }

    // shows what you typed, like "3 7 _"
    void UpdateDisplay()
    {
        string text = "";
        for (int i = 0; i < puzzleManager.code.Length; i++)
        {
            if (i < typedCode.Length)
            {
                text = text + typedCode[i] + " ";
            }
            else
            {
                text = text + "_ ";
            }
        }
        displayText.text = text;
    }

    void OpenDoor()
    {
        puzzleManager.ClosePanel();

        if (doorToOpen != null)
        {
            doorToOpen.Open();
        }
        puzzleManager.Escaped();

        if (sceneToLoad != "")
        {
            Invoke("LoadNextScene", sceneLoadDelay);
        }
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
