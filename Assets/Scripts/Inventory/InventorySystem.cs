using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    [Header("Inventory UI")]
    public GameObject inventoryPanel;
    public Transform slotsParent; // Grid Layout Group
    public GameObject slotPrefab;

    private List<InventorySlot> slots = new List<InventorySlot>();
    private List<Item> items = new List<Item>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        inventoryPanel.SetActive(false);
    }

    public void ToggleInventory()
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    public void AddItem(Item item)
    {
        items.Add(item);
        GameObject slotObj = Instantiate(slotPrefab, slotsParent);
        InventorySlot slot = slotObj.GetComponent<InventorySlot>();
        if (slot != null) // добавляем проверку
        {
            slot.Setup(item);
            slots.Add(slot);
        }
        else
        {
            Debug.LogError("InventorySlot компонент не найден на slotPrefab!");
        }
    }

    public void UseItem(Item item)
    {
        if (item.itemType == ItemType.Battery)
        {
            FlashlightBatteryController batteryController = FindObjectOfType<FlashlightBatteryController>();
            if (batteryController != null)
            {
                batteryController.RechargeBattery();
                RemoveItem(item);
            }
        }
    }

    private void RemoveItem(Item item)
    {
        int index = items.IndexOf(item);
        if (index >= 0)
        {
            Destroy(slots[index].gameObject);
            slots.RemoveAt(index);
            items.RemoveAt(index);
        }
    }
}
