using UnityEngine;
using UnityEngine.UI;


public class SawGameMaster : MonoBehaviour
{
    // UI
    public Image fadeImage;
    public Image redFlash;
    public Text tapeText;

    // waking up
    public float fadeInTime = 3f;
    public string wakeUpLine = "Ugh... my head. Where am I? ...Is that a tape recorder?";

    
    public string[] tapeSubtitles =
    {
        "Hello, employee.",
        "For years you've ignored the safety manual. You've clocked in late. You've stolen from the break room fridge.",
        "Now... I want to play a game.",
        "The exit code is hidden in this warehouse. Find it and get out.",
        "Live or die. Make your choice.",
        "...Also, this does not count as overtime."
    };
    public float secondsPerLine = 4f;

    // ending
    public string escapeLine = "Game over.";

    
    public AudioSource sfxSource;
    public AudioSource ambienceSource; 
    public AudioClip tapeClickSound;
    public AudioClip escapeSound;

    private Transform cam;
    private Vector3 camStartPosition;

    // fading
    private float fadeAlpha = 1f;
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

    void Start()
    {
        cam = Camera.main.transform;
        camStartPosition = cam.localPosition;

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

       
        if (subtitleTimer > 0)
        {
            subtitleTimer -= Time.deltaTime;
            if (subtitleTimer <= 0 && !tapePlaying)
            {
                tapeText.text = "";
            }
        }
    }

  

    void UpdateFade()
    {
        // black screen slowly fades away at the start
        if (fadeAlpha > 0)
        {
            fadeAlpha -= Time.deltaTime / fadeInTime;
            if (fadeAlpha < 0) fadeAlpha = 0;
            SetAlpha(fadeImage, fadeAlpha);
        }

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


    void UpdateShake()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            
            cam.localPosition = camStartPosition + Random.insideUnitSphere * shakeAmount;

            if (shakeTimer <= 0)
            {
                cam.localPosition = camStartPosition;
            }
        }
    }

   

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
                // tape is over
                tapePlaying = false;
                tapeText.text = "";
                PlaySound(tapeClickSound);
            }
        }
    }

    

    public void WrongAnswer()
    {
        flashAlpha = 0.4f;
        shakeTimer = 0.3f;
        shakeAmount = 0.06f;
    }

    public void Escaped()
    {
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