using UnityEngine;


public class PuzzleDoor : MonoBehaviour
{
    
    public Vector3 openOffset = new Vector3(0, 3, 0);
    public float openTime = 2.5f;

    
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
            
            transform.position = Vector3.Lerp(closedPosition, openPosition, timer / openTime);
        }
    }
}
