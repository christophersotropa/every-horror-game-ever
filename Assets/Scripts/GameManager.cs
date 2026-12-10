using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Death sequence")]
    public float delayBeforeFade = 0.6f;
    public float fadeTime = 1f;
    public float holdBlackTime = 0.5f;
    public AudioClip deathClip;                  // optional jumpscare/death sound

    [Header("References")]
    public CanvasGroup fadeGroup;                // full-screen black Image with a CanvasGroup
    public MonoBehaviour[] disableOnDeath;       // player movement/look scripts

    bool isDead;

    void Awake()
    {
        Instance = this;
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
        }
    }

    public void PlayerDied()
    {
        if (isDead) return;
        isDead = true;
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // Take control away from the player
        foreach (var b in disableOnDeath)
            if (b != null) b.enabled = false;

        // Stop every monster where it stands
        foreach (var m in FindObjectsByType<MonsterAI>(FindObjectsSortMode.None))
            m.Freeze();

        if (deathClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(deathClip, Camera.main.transform.position);

        yield return new WaitForSeconds(delayBeforeFade);

        // Fade to black
        if (fadeGroup != null)
        {
            fadeGroup.blocksRaycasts = true;
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                fadeGroup.alpha = t / fadeTime;
                yield return null;
            }
            fadeGroup.alpha = 1f;
        }

        yield return new WaitForSecondsRealtime(holdBlackTime);

        RestartLevel();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
