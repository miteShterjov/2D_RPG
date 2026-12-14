using Enums;
using UnityEngine;

namespace Data.Blueprint
{
    [CreateAssetMenu(menuName = "Data/Blueprint/ItemData", fileName = "Material data - ")]
    public class ItemData : ScriptableObject
    {
        public string itemName;
        public Sprite itemIcon;
        public ItemType itemType;
        public int maxStackSize = 1;
    }
}