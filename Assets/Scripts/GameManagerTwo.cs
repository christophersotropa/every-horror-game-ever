using UnityEngine;
using TMPro;

public class GameManagerTwo : MonoBehaviour
{
    public static GameManagerTwo Instance;

    public int coinsNeeded = 5;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI timerText;

    int coins = 0;
    float elapsed = 0f;
    bool finished = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        int minutes = (int)(elapsed / 60f);
        float seconds = elapsed % 60f;
        timerText.text = minutes + ":" + seconds.ToString("00.00");
    }

    public void AddCoin()
    {
        if (finished) return;
        coins++;
        UpdateUI();

        if (coins >= coinsNeeded)
        {
            finished = true;
            coinText.text = "All coins collected! Time: " + elapsed.ToString("F1") + "s";
        }
    }

    void UpdateUI()
    {
        coinText.text = "Coins: " + coins + "/" + coinsNeeded;
    }
}