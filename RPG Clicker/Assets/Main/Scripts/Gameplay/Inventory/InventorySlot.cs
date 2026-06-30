using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public event Action<Item> OnSlotClicked;

    [SerializeField] private Image _icon;

    private Item _item;

    public void Initialize(Item item)
    {
        if (item == null) return;

        _item = item;
        _icon.sprite = item.Icon;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnSlotClicked?.Invoke(_item);
    }
}