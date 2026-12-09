using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;   // drag First Person Player here

    [Header("Bob Settings")]
    public float bobFrequency = 1.8f;   // steps per second-ish
    public float bobAmountY = 0.05f;    // up/down
    public float bobAmountX = 0.03f;    // side to side
    public float sprintMultiplier = 1.4f;
    public float smoothing = 10f;

    private float timer;
    private float strength;          // fades in/out smoothly
    private Vector3 lastOffset;

    private void LateUpdate()
    {
        // Remove last frame's offset
        transform.localPosition -= lastOffset;

        Vector3 flat = controller.velocity;
        flat.y = 0f;
        float speed = flat.magnitude;

        bool moving = controller.isGrounded && speed > 0.1f;
        strength = Mathf.Lerp(strength, moving ? 1f : 0f, smoothing * Time.deltaTime);

        if (moving)
        {
            // Faster movement = faster steps
            timer += Time.deltaTime * bobFrequency * speed;
        }

        Vector3 offset = new Vector3(
            Mathf.Cos(timer) * bobAmountX,
            Mathf.Sin(timer * 2f) * bobAmountY,
            0f) * strength;

        transform.localPosition += offset;
        lastOffset = offset;
    }
}