using System;
using Enums;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class UIEquipmentSlots : UIItemSlot
    {
        public ItemType slotType;

        private void OnValidate()
        {
            gameObject.name = "UIEquipmentSlot - " + slotType.ToString();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            if (ItemInSlot == null) return;
            playerInventory.UnequipItem(ItemInSlot);
        }
    }
}