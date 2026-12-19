using UnityEngine;

public class ExitZone : MonoBehaviour
{
    public EscapeTimer timer;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) timer.Win();
    }
}
