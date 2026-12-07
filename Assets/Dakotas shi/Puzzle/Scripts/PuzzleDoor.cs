using System.Collections;
using UnityEngine;

// A door that slides open (up by default, like a warehouse roll-up door).
// The keypad calls Open() when you get the code right.
public class PuzzleDoor : MonoBehaviour
{
    [Tooltip("How far it moves when it opens. (0, 3, 0) = 3 units straight up.")]
    public Vector3 openOffset = new Vector3(0f, 3f, 0f);
    public float openTime = 2.5f;

    [Header("Optional")]
    public AudioSource audioSource;
    public AudioClip openSound;

    bool isOpen;

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        if (audioSource != null && openSound != null) audioSource.PlayOneShot(openSound);
        StartCoroutine(Slide());
    }

    IEnumerator Slide()
    {
        Vector3 start = transform.position;
        Vector3 end = start + openOffset;
        float t = 0f;

        while (t < openTime)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t / openTime));
            yield return null;
        }
        transform.position = end;
    }
}
