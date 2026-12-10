using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class NelsonSceneChange : MonoBehaviour
{
    public Image fadeImage;
    public string sceneName = "YourSceneName";
    public float delay = 3f;
    public float fadeTime = 2f;

    bool started = false;

    void Update()
    {
        if (started) return;

        if (FindAnyObjectByType<CoinPickup>() == null)
        {
            started = true;
            Debug.Log("Fade started");
            StartCoroutine(Fade());
        }
    }

    IEnumerator Fade()
    {
        yield return new WaitForSeconds(delay);

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            fadeImage.color = new Color(0f, 0f, 0f, t / fadeTime);
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }
}