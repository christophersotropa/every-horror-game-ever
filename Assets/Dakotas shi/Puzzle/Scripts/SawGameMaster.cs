using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// runs the "Saw" parts of the scene:
// fade in when you wake up, the tape subtitles, the countdown timer,
// red flash + camera shake when you mess up, and the two endings
public class SawGameMaster : MonoBehaviour
{
    // UI
    public Image fadeImage;
    public Image redFlash;
    public Text timerText;
    public Text tapeText;

    // waking up
    public float fadeInTime = 3f;
    public string wakeUpLine = "Ugh... my head. Where am I? ...Is that a tape recorder?";

    // the tape (each line stays on screen for secondsPerLine)
    public string[] tapeSubtitles =
    {
        "Hello, employee.",
        "For years you've ignored the safety manual. You've clocked in late. You've stolen from the break room fridge.",
        "Now... I want to play a game.",
        "The exit code is hidden in this warehouse. Find it before the timer runs out.",
        "Live or die. Make your choice.",
        "...Also, this does not count as overtime."
    };
    public float secondsPerLine = 4f;

    // countdown
    public bool useTimer = true;
    public float timeLimit = 180f;
    public float warningTime = 30f; // under this the timer turns red and ticks

    // endings
    public string escapeLine = "Game over.";
    public string timeUpLine = "Time's up. ...Corporate is going to hear about this.";

    // sounds (all optional)
    public AudioSource sfxSource;
    public AudioSource ambienceSource; // put a looping hum or drone in this one's clip slot
    public AudioClip tapeClickSound;
    public AudioClip tickSound;
    public AudioClip timeUpSound;
    public AudioClip escapeSound;

    private PuzzleManager puzzleManager;
    private Transform cam;
    private Vector3 camStartPosition;

    // fading
    private float fadeAlpha = 1f;
    private bool fadingIn = true;
    private bool fadingOut = false;
    private float flashAlpha = 0f;

    // shaking
    private float shakeTimer = 0f;
    private float shakeAmount = 0f;

    // tape
    private bool tapeStarted = false;
    private bool tapePlaying = false;
    private int currentLine = 0;
    private float lineTimer = 0f;
    private float subtitleTimer = 0f;

    // timer
    private bool timerRunning = false;
    private float timeLeft;
    private int lastSecond = -1;
    private bool gameOver = false;

    void Start()
    {
        puzzleManager = FindAnyObjectByType<PuzzleManager>();
        cam = Camera.main.transform;
        camStartPosition = cam.localPosition;

        timerText.text = "";
        tapeText.text = "";

        // start on a black screen
        SetAlpha(fadeImage, 1f);
        SetAlpha(redFlash, 0f);

        Invoke("ShowWakeUpLine", fadeInTime);
    }

    void Update()
    {
        UpdateFade();
        UpdateShake();
        UpdateTape();
        UpdateTimer();

        // hide one-off subtitles (wake up line, endings) when their time is up
        if (subtitleTimer > 0)
        {
            subtitleTimer -= Time.deltaTime;
            if (subtitleTimer <= 0 && !tapePlaying)
            {
                tapeText.text = "";
            }
        }
    }

    // ---------- fade + red flash ----------

    void UpdateFade()
    {
        if (fadingIn)
        {
            fadeAlpha -= Time.deltaTime / fadeInTime;
            if (fadeAlpha <= 0)
            {
                fadeAlpha = 0;
                fadingIn = false;
            }
        }
        if (fadingOut)
        {
            fadeAlpha += Time.deltaTime / 1.5f;
            if (fadeAlpha >= 1)
            {
                fadeAlpha = 1;
                fadingOut = false;
            }
        }
        SetAlpha(fadeImage, fadeAlpha);

        // red flash slowly disappears
        if (flashAlpha > 0)
        {
            flashAlpha -= Time.deltaTime;
            if (flashAlpha < 0) flashAlpha = 0;
            SetAlpha(redFlash, flashAlpha);
        }
    }

    void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    // ---------- camera shake ----------

    void Shake(float seconds, float amount)
    {
        shakeTimer = seconds;
        shakeAmount = amount;
    }

    void UpdateShake()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            // move the camera to a random spot near where it should be
            cam.localPosition = camStartPosition + Random.insideUnitSphere * shakeAmount;

            if (shakeTimer <= 0)
            {
                cam.localPosition = camStartPosition;
            }
        }
    }

    // ---------- subtitles + tape ----------

    void ShowWakeUpLine()
    {
        if (!tapePlaying)
        {
            ShowSubtitle(wakeUpLine, 4f);
        }
    }

    void ShowSubtitle(string text, float seconds)
    {
        tapeText.text = text;
        subtitleTimer = seconds;
    }

    // the tape recorder calls this
    public void PlayTape()
    {
        PlaySound(tapeClickSound);
        tapeStarted = true;
        tapePlaying = true;
        currentLine = 0;
        tapeText.text = tapeSubtitles[0];
        lineTimer = secondsPerLine;
    }

    // the TV checks these
    public bool HasTapeStarted()
    {
        return tapeStarted;
    }

    public bool IsTapePlaying()
    {
        return tapePlaying;
    }

    void UpdateTape()
    {
        if (!tapePlaying)
        {
            return;
        }

        lineTimer -= Time.deltaTime;
        if (lineTimer <= 0)
        {
            currentLine++;

            if (currentLine < tapeSubtitles.Length)
            {
                // next line
                tapeText.text = tapeSubtitles[currentLine];
                lineTimer = secondsPerLine;
            }
            else
            {
                // tape is over, start the countdown
                tapePlaying = false;
                tapeText.text = "";
                PlaySound(tapeClickSound);

                if (useTimer && !gameOver)
                {
                    timeLeft = timeLimit;
                    timerRunning = true;
                }
            }
        }
    }

    // ---------- countdown ----------

    void UpdateTimer()
    {
        if (!timerRunning)
        {
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            timeLeft = 0;
            TimeUp();
        }

        // show it like 2:05
        int seconds = Mathf.CeilToInt(timeLeft);
        int minutes = seconds / 60;
        int leftover = seconds % 60;
        timerText.text = minutes + ":" + leftover.ToString("00");

        // last 30 seconds: red + tick every second
        if (timeLeft <= warningTime)
        {
            timerText.color = Color.red;
            if (seconds != lastSecond)
            {
                PlaySound(tickSound);
            }
        }
        lastSecond = seconds;
    }

    void TimeUp()
    {
        timerRunning = false;
        gameOver = true;
        puzzleManager.ClosePanel();

        PlaySound(timeUpSound);
        flashAlpha = 0.7f;
        Shake(1.2f, 0.15f);
        ShowSubtitle(timeUpLine, 4f);

        Invoke("StartFadeOut", 2f);
        Invoke("RestartScene", 4f);
    }

    void StartFadeOut()
    {
        fadingOut = true;
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ---------- called by PuzzleManager ----------

    public void WrongAnswer()
    {
        flashAlpha = 0.4f;
        Shake(0.3f, 0.06f);
    }

    public void Escaped()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        timerRunning = false;
        PlaySound(escapeSound);
        ShowSubtitle(escapeLine, 4f);
    }

    void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
