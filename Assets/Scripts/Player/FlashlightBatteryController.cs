using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class FlashlightBatteryController : MonoBehaviour
{
    [Header("Settings")]
    public FlashlightSettings settings;

    [Header("References")]
    public Light flashlight;

    private float currentBattery;
    private bool isOn = false;

    public event Action<float> OnBatteryChanged; // для UI (0..1)
    public event Action OnBatteryEmpty;

    private void Start()
    {
        currentBattery = settings.maxBattery;
        flashlight.enabled = false;
    }

    private void Update()
    {
        if (isOn && currentBattery > 0)
        {
            currentBattery -= settings.drainRate * Time.deltaTime;
            currentBattery = Mathf.Max(currentBattery, 0);
            OnBatteryChanged?.Invoke(currentBattery / settings.maxBattery);

            if (currentBattery <= 0)
            {
                TurnOff();
                OnBatteryEmpty?.Invoke();
            }
        }
    }

    public void OnToggleFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (currentBattery > 0)
            {
                if (isOn) TurnOff();
                else TurnOn();
            }
        }
    }

    private void TurnOn()
    {
        isOn = true;
        flashlight.enabled = true;
    }

    private void TurnOff()
    {
        isOn = false;
        flashlight.enabled = false;
    }

    public void RechargeBattery()
    {
        currentBattery += settings.pickupRechargeAmount;
        currentBattery = Mathf.Min(currentBattery, settings.maxBattery);
        OnBatteryChanged?.Invoke(currentBattery / settings.maxBattery);
    }

    public float GetBatteryLevelNormalized() => currentBattery / settings.maxBattery;
}
