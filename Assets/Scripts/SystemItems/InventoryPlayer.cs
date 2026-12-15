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

            if (!itemList.Contains(item))
            {
                Debug.LogWarning($"Item {item.itemData.itemName} is no longer in the inventory.", this);
                return;
            }

            if (equippedSlotsList == null || equippedSlotsList.Count == 0)
            {
                Debug.LogWarning("No equipment slots are configured.", this);
                return;
            }

            InventoryEquipmentSlot availableSlot = equippedSlotsList.Find(
                slot => slot != null
                        && slot.slotType == item.itemData.itemType
                        && !slot.HasItemEquipped());

            if (availableSlot == null)
            {
                availableSlot = equippedSlotsList.Find(slot =>
                    slot != null
                    && slot.slotType == item.itemData.itemType
                    && slot.HasItemEquipped());
            }

            if (availableSlot == null)
            {
                Debug.LogWarning($"No equipment slot is configured for {item.itemData.itemType}.", this);
                return;
            }

            EquipItem(item, availableSlot);
        }

        public void UnequipItem(InventoryItem itemToUnequip)
        {
            if (itemToUnequip == null || itemToUnequip.itemData == null)
            {
                Debug.LogWarning("Cannot unequip an item without item data.", this);
                return;
            }

            if (equippedSlotsList == null)
            {
                Debug.LogWarning("No equipment slots are configured.", this);
                return;
            }

            InventoryEquipmentSlot equippedSlot = equippedSlotsList.Find(slot =>
                slot != null && slot.equippedItemInSlot == itemToUnequip);
            if (equippedSlot == null)
            {
                Debug.LogWarning($"Item {itemToUnequip.itemData.itemName} is not equipped.", this);
                return;
            }

            if (!CanAddItem())
            {
                Debug.LogWarning("No inventory space available to unequip this item.", this);
                return;
            }

            equippedSlot.equippedItemInSlot.RemoveModifiers(playerStats);
            equippedSlot.equippedItemInSlot = null;
            AddItem(itemToUnequip);
        }

        private void EquipItem(InventoryItem itemToEquip, InventoryEquipmentSlot slot)
        {
            InventoryItem itemToReturn = slot.HasItemEquipped() ? slot.equippedItemInSlot : null;
            if (itemToReturn != null)
                itemToReturn.RemoveModifiers(playerStats);

            slot.equippedItemInSlot = itemToEquip;
            slot.equippedItemInSlot.AddModifiers(playerStats);
            RemoveItem(itemToEquip);

            if (itemToReturn != null)
                AddItem(itemToReturn);
        }
        
    }
}