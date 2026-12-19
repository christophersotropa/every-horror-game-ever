using UnityEngine;

public class DelayedSparks : MonoBehaviour
{
    public ParticleSystem sparks;
    public float delay = 40f;

    public void BeginCountdown()
    {
        Invoke(nameof(StartSparks), delay);
    }

    void StartSparks()
    {
        sparks.Play();
    }
}