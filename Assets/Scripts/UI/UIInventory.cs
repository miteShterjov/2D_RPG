using System.Collections.Generic;
using SystemItems;
using UnityEngine;

namespace UI
{
    public class UIInventory : MonoBehaviour
    {
        private UIItemSlot[] itemSlots;
        private InventoryBase inventory;

        private void Awake()
        {
            itemSlots = GetComponentsInChildren<UIItemSlot>(true);
            inventory = FindAnyObjectByType<InventoryBase>();

            if (inventory == null)
            {
                Debug.LogError($"No InventoryBase found for {gameObject.name}", this);
                return;
            }

            inventory.OnInventoryChanged += UpdateInventorySlot;
            UpdateInventorySlot(); // sync initial state
        }

        private void OnDestroy()
        {
            if (inventory != null)
                inventory.OnInventoryChanged -= UpdateInventorySlot;
        }
        
        private void UpdateInventorySlot()
        {
            List<InventoryItem> itemList = inventory.itemList;
            
            for (int i = 0; i < itemSlots.Length; i++)
            {
                itemSlots[i].UpdateSlot(i < itemList.Count ? itemList[i] : null);
            }
        }
    }
}