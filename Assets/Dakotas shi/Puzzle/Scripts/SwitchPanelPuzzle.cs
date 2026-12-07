using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// The fuse box: opens an on-screen panel with switches you click ON/OFF.
// Match the solution pattern and you get a digit.
public class SwitchPanelPuzzle : PuzzleInteractable
{
    [Tooltip("Which digit of the code this gives you (0 = first)")]
    public int revealsDigit = 1;

    [Tooltip("The right pattern. Checked = ON. Needs one entry per switch.")]
    public bool[] solution = { true, false, true, true };

    [Header("UI (the builder fills these in)")]
    public GameObject panel;
    public Button[] switchButtons;
    public Text statusText;

    [Header("Look")]
    public Color onColor = new Color(0.3f, 0.8f, 0.3f);
    public Color offColor = new Color(0.35f, 0.1f, 0.1f);

    [Header("Extra stuff to happen when solved (lights on, door, sound...)")]
    public UnityEvent onSolved;

    bool[] state;
    bool solved;

    void Reset()
    {
        prompt = "Open fuse box";
    }

    void Awake()
    {
        if (switchButtons == null) switchButtons = new Button[0];
        state = new bool[switchButtons.Length];
        for (int i = 0; i < switchButtons.Length; i++)
        {
            int index = i; // copy needed so each button remembers its own number
            switchButtons[i].onClick.AddListener(() => Flip(index));
        }
        if (panel != null) panel.SetActive(false);
        Refresh();
    }

    public override bool CanInteract => !solved;

    public override void Interact()
    {
        PuzzleManager.Instance.OpenPanel(panel);
    }

    void Flip(int i)
    {
        PuzzleManager.Deselect();
        if (solved) return;
        state[i] = !state[i];
        PuzzleManager.Instance.PlaySound(PuzzleManager.Instance.clickSound);
        Refresh();
        Check();
    }

    void Refresh()
    {
        for (int i = 0; i < switchButtons.Length; i++)
        {
            Text label = switchButtons[i].GetComponentInChildren<Text>();
            if (label != null) label.text = (i + 1) + "\n" + (state[i] ? "ON" : "OFF");
            switchButtons[i].image.color = state[i] ? onColor : offColor;
        }
    }

    void Check()
    {
        int count = Mathf.Min(state.Length, solution.Length);
        for (int i = 0; i < count; i++)
            if (state[i] != solution[i]) return;

        solved = true;
        if (statusText != null) statusText.text = "POWER RESTORED";
        StartCoroutine(Finish());
    }

    IEnumerator Finish()
    {
        yield return new WaitForSeconds(1f);
        PuzzleManager.Instance.ClosePanel();
        PuzzleManager.Instance.RevealDigit(revealsDigit);
        onSolved.Invoke();
    }
}
