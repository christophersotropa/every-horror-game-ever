using UnityEngine;

// a door that slides up (like a warehouse roll-up door) when the keypad opens it
public class PuzzleDoor : MonoBehaviour
{
    // how far it moves when it opens. (0, 3, 0) = 3 units straight up
    public Vector3 openOffset = new Vector3(0, 3, 0);
    public float openTime = 2.5f;

    // optional sound
    public AudioSource audioSource;
    public AudioClip openSound;

    private bool opening = false;
    private float timer = 0f;
    private Vector3 closedPosition;
    private Vector3 openPosition;

    public void Open()
    {
        if (opening)
        {
            return;
        }

        opening = true;
        closedPosition = transform.position;
        openPosition = closedPosition + openOffset;

        if (audioSource != null && openSound != null)
        {
            audioSource.PlayOneShot(openSound);
        }
    }

    void Update()
    {
        if (opening && timer < openTime)
        {
            timer += Time.deltaTime;
            // slide a little further each frame until it's all the way open
            transform.position = Vector3.Lerp(closedPosition, openPosition, timer / openTime);
        }
    }
}
