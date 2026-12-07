using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The final lock. Opens an on-screen keypad; type the code and hit ENT.
// You can click the buttons OR type with your number keys (Enter / Backspace work too).
public class KeypadPuzzle : PuzzleInteractable
{
    [Header("UI (the builder fills these in)")]
    public GameObject panel;
    public Button[] digitButtons = new Button[10]; // slot 0 = the "0" button, slot 1 = "1", etc.
    public Button clearButton;
    public Button enterButton;
    public Text displayText;

    [Header("What happens when it's right")]
    public PuzzleDoor doorToOpen;
    [Tooltip("Optional: scene to load after the door opens. Must be in Build Profiles. Leave blank to stay.")]
    public string sceneToLoad = "";
    public float sceneLoadDelay = 3f;
    public UnityEvent onSolved;

    string entered = "";
    bool solved;
    bool busy;

    static readonly Key[] numberKeys =
    {
        Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };
    static readonly Key[] numpadKeys =
    {
        Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
        Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
    };

    void Reset()
    {
        prompt = "Use keypad";
    }

    void Awake()
    {
        for (int i = 0; i < digitButtons.Length; i++)
        {
            int digit = i;
            if (digitButtons[i] != null)
                digitButtons[i].onClick.AddListener(() => PressDigit(digit));
        }
        if (clearButton != null) clearButton.onClick.AddListener(Clear);
        if (enterButton != null) enterButton.onClick.AddListener(Submit);
        if (panel != null) panel.SetActive(false);
    }

    public override bool CanInteract => !solved;

    public override void Interact()
    {
        entered = "";
        Refresh();
        PuzzleManager.Instance.OpenPanel(panel);
    }

    void Update()
    {
        // typing on the keyboard while the keypad is open
        if (panel == null || !panel.activeSelf) return;
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        for (int d = 0; d < 10; d++)
            if (kb[numberKeys[d]].wasPressedThisFrame || kb[numpadKeys[d]].wasPressedThisFrame)
                PressDigit(d);

        if (kb.backspaceKey.wasPressedThisFrame) Clear();
        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Submit();
    }

    void PressDigit(int d)
    {
        PuzzleManager.Deselect();
        if (busy || solved) return;
        if (entered.Length >= PuzzleManager.Instance.code.Length) return;

        entered += d;
        PuzzleManager.Instance.PlaySound(PuzzleManager.Instance.clickSound);
        Refresh();
    }

    void Clear()
    {
        PuzzleManager.Deselect();
        if (busy || solved) return;
        entered = "";
        Refresh();
    }

    void Submit()
    {
        PuzzleManager.Deselect();
        if (busy || solved) return;
        PuzzleManager pm = PuzzleManager.Instance;

        if (pm.IsCodeCorrect(entered))
        {
            solved = true;
            if (displayText != null) displayText.text = "OPEN";
            StartCoroutine(Success());
        }
        else
        {
            pm.PlaySound(pm.wrongSound);
            StartCoroutine(Wrong());
        }
    }

    // shows "3 7 _" style
    void Refresh()
    {
        if (displayText == null) return;
        int length = PuzzleManager.Instance.code.Length;
        string s = "";
        for (int i = 0; i < length; i++)
            s += (i < entered.Length ? entered[i].ToString() : "_") + " ";
        displayText.text = s.Trim();
    }

    IEnumerator Wrong()
    {
        busy = true;
        if (displayText != null) displayText.text = "WRONG";
        yield return new WaitForSeconds(1f);
        entered = "";
        busy = false;
        Refresh();
    }

    IEnumerator Success()
    {
        yield return new WaitForSeconds(1f);
        PuzzleManager.Instance.ClosePanel();

        if (doorToOpen != null) doorToOpen.Open();
        onSolved.Invoke();

        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            yield return new WaitForSeconds(sceneLoadDelay);
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
