using System;
using System.Collections.Generic;
using Data.Blueprint;
using UnityEngine;

namespace SystemItems
{
    public class InventoryBase : MonoBehaviour
    {
        public event Action OnInventoryChanged;
        [Header("Inventory Settings")]
        public int maxInventorySize = 10;
        public List<InventoryItem> itemList = new List<InventoryItem>();

        protected virtual void Awake()
        {
        }

        public bool CanAddItem() => itemList.Count < maxInventorySize;

        public void AddItem(InventoryItem itemToAdd)
        {
            InventoryItem itemInInventory = FindInventoryItem(itemToAdd.itemData);
            
            if (itemInInventory != null && itemInInventory.CanAddStack()) itemInInventory.AddStack();
            else itemList.Add(itemToAdd);
            
            OnInventoryChanged?.Invoke();
        }

        protected void RemoveItem(InventoryItem itemToRemove)
        {
            itemList.Remove(FindInventoryItem(itemToRemove.itemData));
            OnInventoryChanged?.Invoke();
        }

        protected InventoryItem FindInventoryItem(ItemData itemData)
        {
            return itemList.Find(item => item.itemData == itemData);
        }
    }
}