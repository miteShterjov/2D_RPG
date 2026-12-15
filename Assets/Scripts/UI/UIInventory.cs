using System.Collections.Generic;
using Enums;
using SystemItems;
using UnityEngine;

namespace UI
{
    public class UIInventory : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private Transform uiItemSlotParent;
        [SerializeField] private Transform uiEquipSlotParent;

        private UIItemSlot[] itemSlots;
        private UIEquipmentSlots[] equipSlots;
        private InventoryPlayer inventory;

        private void Awake()
        {
            itemSlots = uiItemSlotParent.GetComponentsInChildren<UIItemSlot>();
            equipSlots = uiEquipSlotParent.GetComponentsInChildren<UIEquipmentSlots>();

            inventory = FindAnyObjectByType<InventoryPlayer>();
            if (inventory == null)
            {
                Debug.LogError($"No InventoryBase found for {gameObject.name}", this);
                return;
            }

            inventory.OnInventoryChanged += UpdateUI;

            UpdateUI();
        }

        private void UpdateUI()
        {
            UpdateInventorySlots();
            UpdateEquipmentSlots();
        }

        private void OnDestroy()
        {
            if (inventory != null)
                inventory.OnInventoryChanged -= UpdateUI;
        }
        
        private void UpdateInventorySlots()
        {
            List<InventoryItem> itemList = inventory.itemList;
            
            for (int i = 0; i < itemSlots.Length; i++)
            {
                itemSlots[i].UpdateSlot(i < itemList.Count ? itemList[i] : null);
            }
        }

        private void UpdateEquipmentSlots()
        {
            List<InventoryEquipmentSlot> playerEquipList = inventory.equippedSlotsList;
            Dictionary<ItemType, int> slotIndicesByType = new Dictionary<ItemType, int>();

            foreach (UIEquipmentSlots equipSlot in equipSlots)
            {
                slotIndicesByType.TryGetValue(equipSlot.slotType, out int slotIndex);
                slotIndicesByType[equipSlot.slotType] = slotIndex + 1;

                InventoryEquipmentSlot playerEquipSlot = null;
                int matchingSlotIndex = 0;
                foreach (InventoryEquipmentSlot slot in playerEquipList)
                {
                    if (slot == null || slot.slotType != equipSlot.slotType)
                        continue;

                    if (matchingSlotIndex == slotIndex)
                    {
                        playerEquipSlot = slot;
                        break;
                    }

                    matchingSlotIndex++;
                }

                if (playerEquipSlot == null)
                {
                    Debug.LogWarning(
                        $"No player equipment slot is configured for UI slot {equipSlot.slotType} at index {slotIndex}.",
                        equipSlot);
                    equipSlot.UpdateSlot(null);
                    continue;
                }

                equipSlot.UpdateSlot(!playerEquipSlot.HasItemEquipped()
                    ? null
                    : playerEquipSlot.equippedItemInSlot);
            }
        }
    }
}