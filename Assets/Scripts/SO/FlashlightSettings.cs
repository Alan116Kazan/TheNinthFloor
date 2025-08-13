using UnityEngine;

[CreateAssetMenu(menuName = "Settings/FlashlightSettings")]
public class FlashlightSettings : ScriptableObject
{
    public float maxBattery = 100f;
    public float drainRate = 5f;            // единиц в секунду
    public float lowBatteryThreshold = 20f;
    public float pickupRechargeAmount = 30f;
}
