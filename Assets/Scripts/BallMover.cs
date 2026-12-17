using UnityEngine;

public class BallMover : MonoBehaviour
{
    public float speed = 1f;
    public float height = 0.3f;
    Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        // gentle floating up and down
        float y = Mathf.Sin(Time.time * speed) * height;
        transform.position = startPos + new Vector3(0, y, 0);
    }
}