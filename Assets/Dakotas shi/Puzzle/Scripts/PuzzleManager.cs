using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The "brain" of the puzzle room.
// - Holds the escape code and remembers which digits you've found
// - Shows the code on screen (top-left), plus short messages
// - Opens/closes on-screen puzzle panels and freezes the player while one is open
public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [Header("The escape code (one number per puzzle, in order)")]
    public int[] code = { 3, 7, 1 };

    [Header("UI (the builder fills these in)")]
    public Text codeHudText;
    public Text messageText;
    public GameObject notePanel;
    public Text noteText;

    [Header("Player scripts to pause while a puzzle is open")]
    [Tooltip("Leave empty and it auto-finds FirstPersonController, MouseLook and PuzzleInteractor")]
    public Behaviour[] disableWhileOpen;

    [Header("Sounds (all optional)")]
    public AudioSource audioSource;
    public AudioClip digitFoundSound;
    public AudioClip wrongSound;
    public AudioClip clickSound;

    bool[] found;
    bool[] wasEnabled;
    GameObject openPanel;
    bool frozen;
    Coroutine messageRoutine;

    public bool IsPanelOpen => openPanel != null;

    void Awake()
    {
        Instance = this;
        found = new bool[code.Length];
    }

    void Start()
    {
        if (disableWhileOpen == null || disableWhileOpen.Length == 0)
            AutoFindPlayerScripts();

        if (notePanel != null) notePanel.SetActive(false);
        if (messageText != null) messageText.text = "";
        UpdateHud();
    }

    void Update()
    {
        // Escape (or Tab) closes whatever puzzle is open
        Keyboard kb = Keyboard.current;
        if (kb != null && IsPanelOpen &&
            (kb.escapeKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame))
        {
            ClosePanel();
        }
    }

    // Finds the player's movement/look scripts by name, so this works
    // no matter which player controller the group ends up using
    void AutoFindPlayerScripts()
    {
        var list = new List<Behaviour>();
        foreach (MonoBehaviour b in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            string n = b.GetType().Name;
            if (n == "FirstPersonController" || n == "MouseLook" || n == "PuzzleInteractor")
                list.Add(b);
        }
        disableWhileOpen = list.ToArray();
    }

    // ---------- Panels ----------

    public void OpenPanel(GameObject panel)
    {
        if (panel == null) return;
        if (IsPanelOpen) ClosePanel();

        panel.SetActive(true);
        openPanel = panel;

        // Freeze the player, but remember what was on so we only turn those back on
        if (!frozen)
        {
            wasEnabled = new bool[disableWhileOpen.Length];
            for (int i = 0; i < disableWhileOpen.Length; i++)
            {
                if (disableWhileOpen[i] == null) continue;
                wasEnabled[i] = disableWhileOpen[i].enabled;
                disableWhileOpen[i].enabled = false;
            }
            frozen = true;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ClosePanel()
    {
        if (!IsPanelOpen) return;

        openPanel.SetActive(false);
        openPanel = null;

        // Wait one frame before un-freezing the player. Otherwise the same Esc press
        // that closed the panel also reaches the player script and unlocks the mouse again.
        StartCoroutine(UnfreezeNextFrame(wasEnabled));
    }

    IEnumerator UnfreezeNextFrame(bool[] states)
    {
        yield return null;
        if (IsPanelOpen) yield break; // another panel opened right away, stay frozen
        frozen = false;

        for (int i = 0; i < disableWhileOpen.Length; i++)
        {
            if (disableWhileOpen[i] != null && states != null && states[i])
                disableWhileOpen[i].enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowNote(string text)
    {
        if (noteText != null) noteText.text = text;
        OpenPanel(notePanel);
    }

    // ---------- The code ----------

    public void RevealDigit(int index)
    {
        if (index < 0 || index >= code.Length || found[index]) return;

        found[index] = true;
        UpdateHud();
        PlaySound(digitFoundSound);
        ShowMessage("You found a number: " + code[index], 3f);
    }

    public bool IsCodeCorrect(string entered)
    {
        string real = "";
        foreach (int d in code) real += d;
        return entered == real;
    }

    void UpdateHud()
    {
        if (codeHudText == null) return;

        string s = "CODE:  ";
        for (int i = 0; i < code.Length; i++)
            s += (found[i] ? code[i].ToString() : "_") + "  ";
        codeHudText.text = s;
    }

    // ---------- Messages + sounds ----------

    public void ShowMessage(string text, float duration = 2f)
    {
        if (messageText == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(text, duration));
    }

    IEnumerator MessageRoutine(string text, float duration)
    {
        messageText.text = text;
        yield return new WaitForSeconds(duration);
        messageText.text = "";
    }

    // After clicking an on-screen button, Unity keeps it "selected", and then Enter/Space
    // would press it again. This clears that.
    public static void Deselect()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
