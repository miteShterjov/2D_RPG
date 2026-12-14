using System;
using Enums;

namespace SystemItems
{
 	[Serializable]
    public class InventoryEquipmentSlot
    {
	    public ItemType slotType;
		public InventoryItem equippedItemInSlot;
		
		public bool HasItemEquipped() => equippedItemInSlot != null && equippedItemInSlot.itemData != null;
    }
}