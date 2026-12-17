using UnityEngine;

public class WaterZone : MonoBehaviour
{
    public AudioSource wadeLoop;
    public AudioSource splash;

    Transform player;
    Vector3 lastPos;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        player = other.transform;
        lastPos = player.position;
        splash.Play();
    }

    void Update()
    {
        if (player == null) return;

        float speed = (player.position - lastPos).magnitude / Time.deltaTime;
        lastPos = player.position;

        if (speed > 0.5f && !wadeLoop.isPlaying) wadeLoop.Play();
        else if (speed <= 0.5f && wadeLoop.isPlaying) wadeLoop.Pause();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        player = null;
        wadeLoop.Stop();
        splash.Play();
    }
}