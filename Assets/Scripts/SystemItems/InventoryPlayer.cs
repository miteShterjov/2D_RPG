using System.Collections.Generic;
using SystemStats;
using UnityEngine;
using UnityEngine.Serialization;

namespace SystemItems
{
    public class InventoryPlayer : InventoryBase
    {
        [FormerlySerializedAs("equippedSlots")]
        public List<InventoryEquipmentSlot> equippedSlotsList = new List<InventoryEquipmentSlot>();

        private GeneralStats playerStats;

        protected override void Awake()
        {
            base.Awake();
            playerStats = GetComponentInParent<GeneralStats>();
            if (playerStats == null) Debug.Log("PlayerStats not found");
        }

        public void TryToEquipItem(InventoryItem item)
        {
            if (item == null || item.itemData == null)
            {
                Debug.LogWarning("Cannot equip an item without item data.", this);
                return;
            }

            InventoryItem inventoryItem = FindInventoryItem(item.itemData);
            if (inventoryItem == null)
            {
                Debug.LogWarning($"Item {item.itemData.itemName} is no longer in the inventory.", this);
                return;
            }

            if (equippedSlotsList == null || equippedSlotsList.Count == 0)
            {
                Debug.LogWarning("No equipment slots are configured.", this);
                return;
            }

            InventoryEquipmentSlot availableSlot = equippedSlotsList.Find(slot =>
                slot != null && slot.slotType == item.itemData.itemType && !slot.HasItemEquipped());
            if (availableSlot == null)
            {
                Debug.LogWarning($"No empty equipment slot is configured for {item.itemData.itemType}.", this);
                return;
            }

            EquipItem(inventoryItem, availableSlot);
        }

        private void EquipItem(InventoryItem itemToEquip, InventoryEquipmentSlot slot)
        {
            slot.equippedItemInSlot = itemToEquip;
            slot.equippedItemInSlot.AddModifiers(playerStats);
            RemoveItem(itemToEquip);
        }
        
    }
}