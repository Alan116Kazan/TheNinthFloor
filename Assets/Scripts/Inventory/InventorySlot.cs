using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image iconImage;
    private Item item;

    public void Setup(Item newItem)
    {
        item = newItem;
        iconImage.sprite = item.icon;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        InventorySystem.Instance.UseItem(item);
    }
}
