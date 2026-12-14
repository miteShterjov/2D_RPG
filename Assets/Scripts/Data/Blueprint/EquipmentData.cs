using System;
using Enums;
using UnityEngine;

namespace Data.Blueprint
{
    [CreateAssetMenu(menuName = "Data/Blueprint/EquipmentData", fileName = "Equipment data - ")]
    public class EquipmentData : ItemData
    {
        [Header("Item Modifiers")]
        public ItemModifier[]  itemModifiers;
    }

    [Serializable]
    public class ItemModifier
    {
        public StatType statType;
        public float value;
    }
}