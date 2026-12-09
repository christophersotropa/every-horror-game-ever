using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightEnabler : MonoBehaviour
{
    public Light flashlight;

    void Update()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}
