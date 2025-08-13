using UnityEngine;
using UnityEngine.InputSystem;

public class FlashlightController : MonoBehaviour
{
    public Light flashlight;

    private void Awake()
    {
        if (flashlight != null) flashlight.enabled = false;
    }

    public void OnToggleFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed && flashlight != null)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}
