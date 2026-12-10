using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonControllerDakota : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Look")]
    public float mouseSensitivity = 0.1f;
    public float maxLookAngle = 85f;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float crouchSpeed = 2.5f;
    public float jumpHeight = 1.2f;
    public float gravity = 20f; // enter as a positive number

    [Header("Crouch")]
    public float crouchHeight = 1f;       // capsule height while crouched
    public float crouchTransitionSpeed = 10f;
    public LayerMask obstructionMask = ~0; // what counts as a ceiling

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;

    // Crouch state
    private float standHeight;
    private Vector3 standCenter;
    private float currentHeight;
    private float currentCamOffset;   // how far the camera has dropped so far
    private bool isCrouching;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        standHeight = controller.height;
        standCenter = controller.center;
        currentHeight = standHeight;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        HandleCrouch(keyboard);
        HandleLook(mouse);
        HandleMovement(keyboard);

        // Escape frees the cursor while testing
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleCrouch(Keyboard keyboard)
    {
        bool wantsCrouch = keyboard.cKey.isPressed || keyboard.leftCtrlKey.isPressed;

        if (wantsCrouch)
        {
            isCrouching = true;
        }
        else if (isCrouching && CanStandUp())
        {
            isCrouching = false;
        }

        float targetHeight = isCrouching ? crouchHeight : standHeight;
        float newHeight = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);

        // Snap when close so it doesn't creep forever
        if (Mathf.Abs(newHeight - targetHeight) < 0.001f) newHeight = targetHeight;

        // Resize the capsule, keeping the feet in the same spot
        controller.height = newHeight;
        controller.center = new Vector3(
            standCenter.x,
            standCenter.y - (standHeight - newHeight) * 0.5f,
            standCenter.z);

        // Move the camera by the CHANGE in height only (additive), so it
        // doesn't fight CameraShake / HeadBob, which also offset the camera.
        float newCamOffset = standHeight - newHeight;
        float camDelta = newCamOffset - currentCamOffset;
        if (cameraTransform != null && camDelta != 0f)
        {
            cameraTransform.localPosition += Vector3.down * camDelta;
        }

        currentHeight = newHeight;
        currentCamOffset = newCamOffset;
    }

    // Checks for a ceiling between the current head and standing height
    bool CanStandUp()
    {
        float radius = controller.radius * 0.95f;
        Vector3 bottom = transform.position + standCenter + Vector3.down * (standHeight * 0.5f);

        Vector3 origin = bottom + Vector3.up * (currentHeight - radius);
        float distance = (standHeight - currentHeight) + 0.05f;

        return !Physics.SphereCast(origin, radius, Vector3.up, out _, distance,
            obstructionMask, QueryTriggerInteraction.Ignore);
    }

    void HandleLook(Mouse mouse)
    {
        Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;

        // Yaw: rotate the player body
        transform.Rotate(Vector3.up * delta.x);

        // Pitch: tilt only the camera
        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void HandleMovement(Keyboard keyboard)
    {
        // Horizontal input
        float x = 0f;
        float z = 0f;
        if (keyboard.dKey.isPressed) x += 1f;
        if (keyboard.aKey.isPressed) x -= 1f;
        if (keyboard.wKey.isPressed) z += 1f;
        if (keyboard.sKey.isPressed) z -= 1f;

        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f);

        // Crouch overrides sprint
        float speed = walkSpeed;
        if (isCrouching) speed = crouchSpeed;
        else if (keyboard.leftShiftKey.isPressed) speed = sprintSpeed;

        // Gravity and jumping
        float g = -Mathf.Abs(gravity); // always pulls down

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (keyboard.spaceKey.wasPressedThisFrame && controller.isGrounded && !isCrouching)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * g);

        verticalVelocity += g * Time.deltaTime;

        // One Move call for horizontal and vertical together
        Vector3 finalMove = move * speed + Vector3.up * verticalVelocity;
        controller.Move(finalMove * Time.deltaTime);
    }
}