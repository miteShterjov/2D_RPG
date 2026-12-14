using System;
using Data.Blueprint;
using SystemStats;
using UnityEngine;

namespace SystemItems
{
    [Serializable]
    public class InventoryItem
    {
        [Header("References")]
        public ItemData itemData;
        public int stackSize = 1;
        public ItemModifier[] itemModifiers; 

        public InventoryItem(ItemData itemData)
        {
            this.itemData = itemData;
            itemModifiers = EquipmentData()?.itemModifiers;
        }
        
        // potential issue here, AddModifier() duration is set to infinity by default if not 
        // given, so the potential issue can be when gear is swaped. will see as we go along
        public void AddModifiers(GeneralStats playerStats)
        {
            foreach (ItemModifier itemModifier in itemModifiers)
            {
                Stat statForModification = playerStats.GetStatByType(itemModifier.statType);
                statForModification.AddModifier(itemData.itemName, itemModifier.value);
            }
        }

        public void RemoveModifiers(GeneralStats playerStats)
        {
            foreach (ItemModifier itemModifier in itemModifiers)
            {
                Stat statForModification = playerStats.GetStatByType(itemModifier.statType);
                statForModification.RemoveModifier(itemData.itemName);
            }
        }
        
        public bool CanAddStack() => stackSize < itemData.maxStackSize;
        
        public void AddStack() => stackSize++;
        
        public void RemoveStack() => stackSize--;
        
        private EquipmentData EquipmentData()
        {
            if (itemData is EquipmentData equipmentData) return equipmentData;
            else return null;
        }
    }
}
