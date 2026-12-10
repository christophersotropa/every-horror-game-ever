using UnityEngine;
using UnityEngine.SceneManagement;

public class DakotaSceneSwitch : MonoBehaviour
{
    // must match the scene file name exactly
    public string sceneName = "new swer for nelson to do whatever";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Collision");
            SceneManager.LoadScene(sceneName);
        }
    }
}