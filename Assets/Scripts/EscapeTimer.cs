using UnityEngine;
using TMPro;

public class EscapeTimer : MonoBehaviour
{
    public float timeLimit = 40f;
    public TMP_Text timerText;
    public TMP_Text resultText;
    public CanvasGroup blackScreen;
    public MonoBehaviour playerController; // drag the First Person Controller script here
    public DelayedSparks sparksController;

    float timeLeft;
    bool running, finished;

    void Start()
    {
        timeLeft = timeLimit;
        timerText.text = "";
        resultText.text = "";
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !running && !finished)
{
    running = true;
    if (sparksController != null) sparksController.BeginCountdown();
}
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;
        timerText.text = Mathf.Ceil(timeLeft).ToString();

        if (timeLeft <= 0f) Lose();
    }

    public void Win()
    {
        if (finished) return;
        finished = true;
        running = false;
        timerText.text = "";
        resultText.text = "YOU ESCAPED";
    }

    void Lose()
    {
        finished = true;
        running = false;
        timerText.text = "";
        blackScreen.alpha = 1f;
        if (playerController != null) playerController.enabled = false;
    }
}