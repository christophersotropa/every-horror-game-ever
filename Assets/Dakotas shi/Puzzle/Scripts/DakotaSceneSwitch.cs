using UnityEngine;
using UnityEngine.SceneManagement;

public class DakotaSceneSwitch : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Collision Detected");
            //SceneManager.LoadScene("new swer for nelson to do whatever");
        }
    }

}


