using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PuzzleManager : MonoBehaviour
{
    // the escape code, one number per puzzle
    public int[] code = { 3, 7, 1 };

    // which numbers the player has found so far
    private bool[] found;

    // UI
    public Text codeHudText;
    public Text messageText;
    public GameObject notePanel;
    public Text noteText;

    // the player's movement script (First Person Controller), turned off while a puzzle is open
    // if you leave it empty it finds it on the object tagged "Player"
    public MonoBehaviour playerMovement;

    // sounds
    public AudioSource audioSource;
    public AudioClip digitFoundSound;
    public AudioClip wrongSound;
    public AudioClip clickSound;

    // other scripts
    private PuzzleInteractor interactor;
    private SawGameMaster gameMaster;

    // which puzzle panel is open right now (null = none)
    private GameObject openPanel;
    private bool unfreezeNextFrame = false;

    // how long the message stays on screen
    private float messageTimer = 0f;

    void Start()
    {
        found = new bool[code.Length];

        interactor = FindAnyObjectByType<PuzzleInteractor>();
        gameMaster = FindAnyObjectByType<SawGameMaster>();

        if (playerMovement == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerMovement = player.GetComponent("FirstPersonController") as MonoBehaviour;
            }
        }

        notePanel.SetActive(false);
        messageText.text = "";
        UpdateCodeText();
    }

    void Update()
    {
        // turn the player back on one frame after closing a panel
        // (so the same Escape press doesn't also reach the player script)
        if (unfreezeNextFrame)
        {
            unfreezeNextFrame = false;
            FreezePlayer(false);
        }

        // Escape closes the open puzzle
        if (openPanel != null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ClosePanel();
        }

        // hide the message when its time runs out
        if (messageTimer > 0)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0)
            {
                messageText.text = "";
            }
        }
    }

    // ---------- opening and closing puzzles ----------

    public void OpenPanel(GameObject panel)
    {
        if (openPanel != null)
        {
            openPanel.SetActive(false);
        }

        panel.SetActive(true);
        openPanel = panel;
        unfreezeNextFrame = false;
        FreezePlayer(true);
    }

    public void ClosePanel()
    {
        if (openPanel == null)
        {
            return;
        }

        openPanel.SetActive(false);
        openPanel = null;
        unfreezeNextFrame = true;
    }

    void FreezePlayer(bool freeze)
    {
        if (playerMovement != null)
        {
            playerMovement.enabled = !freeze;
        }
        if (interactor != null)
        {
            interactor.enabled = !freeze;
        }

        if (freeze)
        {
            // show the mouse so you can click buttons
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ShowNote(string text)
    {
        noteText.text = text;
        OpenPanel(notePanel);
    }

    // ---------- the code ----------

    public void RevealDigit(int number)
    {
        if (number < 0 || number >= code.Length)
        {
            return;
        }
        if (found[number])
        {
            return;
        }

        found[number] = true;
        UpdateCodeText();
        PlaySound(digitFoundSound);
        ShowMessage("You found a number: " + code[number], 3f);
    }

    // true if what the player typed matches the code
    public bool CheckCode(string typed)
    {
        string realCode = "";
        for (int i = 0; i < code.Length; i++)
        {
            realCode = realCode + code[i];
        }
        return typed == realCode;
    }

    void UpdateCodeText()
    {
        string text = "CODE:  ";
        for (int i = 0; i < code.Length; i++)
        {
            if (found[i])
            {
                text = text + code[i] + "  ";
            }
            else
            {
                text = text + "_  ";
            }
        }
        codeHudText.text = text;
    }

    // ---------- messages, sounds, effects ----------

    public void ShowMessage(string text, float seconds)
    {
        messageText.text = text;
        messageTimer = seconds;
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // called by the keypad and buttons when the player gets it wrong
    public void WrongAnswer()
    {
        PlaySound(wrongSound);
        if (gameMaster != null)
        {
            gameMaster.WrongAnswer();
        }
    }

    // called by the keypad when the door opens
    public void Escaped()
    {
        if (gameMaster != null)
        {
            gameMaster.Escaped();
        }
    }

    // after you click a UI button Unity keeps it "selected", so pressing Enter would click it again.
    // this un-selects it
    public void ClearButtonSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
