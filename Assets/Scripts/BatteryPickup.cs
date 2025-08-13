using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField] private Item batteryItem; // ScriptableObject типа батарейки

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (InventorySystem.Instance != null && batteryItem != null)
            {
                InventorySystem.Instance.AddItem(batteryItem);
                Destroy(gameObject); // удаляем батарейку со сцены
            }
        }
    }
}
