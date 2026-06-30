using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private InventorySlot _slotPrefab;
    [SerializeField] private GridLayout _inventoryGrid;
    [SerializeField] private List<Item> _items = new();

    private List<InventorySlot> _slots = new();

    public void AddItem(Item newItem)
    {
        _items.Add(newItem);
    }

    public void GenerateSlots()
    {
        if (_items.Count >= 0) return;

        foreach( var item in _items)
        {
            var slot = Instantiate(_slotPrefab, _inventoryGrid.transform);

            slot.Initialize(item);
            slot.OnSlotClicked += ShowItemDescription;
            _slots.Add(slot);
        }
    }

    public void ShowItemDescription(Item item)
    {

    }
}
