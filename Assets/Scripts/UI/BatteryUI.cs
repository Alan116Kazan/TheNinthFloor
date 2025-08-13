using UnityEngine;
using UnityEngine.UI;

public class BatteryUI : MonoBehaviour
{
    [SerializeField] private Image batteryFillImage;
    [SerializeField] private FlashlightBatteryController flashlightBattery;

    private void OnEnable()
    {
        if (flashlightBattery != null)
        {
            flashlightBattery.OnBatteryChanged += UpdateBatteryUI;
            UpdateBatteryUI(flashlightBattery.GetBatteryLevelNormalized());
        }
    }

    private void OnDisable()
    {
        if (flashlightBattery != null)
            flashlightBattery.OnBatteryChanged -= UpdateBatteryUI;
    }

    private void UpdateBatteryUI(float normalizedValue)
    {
        batteryFillImage.fillAmount = normalizedValue;
    }
}
