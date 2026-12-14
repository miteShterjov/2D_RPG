using Data.Blueprint;
using SystemItems;
using UnityEngine;

namespace InteractiveObjects
{
    public class ObjectItemPickUp : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ItemData itemData;
        
        private SpriteRenderer spriteRenderer;
        private InventoryItem itemToPickUp;
        private InventoryBase playerInventory;

        private void Awake()
        {
            itemToPickUp = new InventoryItem(itemData);
        }

        private void OnValidate()
        {
            if (itemData == null) return;
            
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = itemData.itemIcon;
            gameObject.name = "ObjectItemPickUp - "  + itemData.itemName;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            playerInventory = collision.GetComponentInChildren<InventoryBase>();
            if (playerInventory == null ) return;
            if (!playerInventory.CanAddItem()) return;
            
            playerInventory.AddItem(itemToPickUp);
            Debug.Log("Player picked up item - " + itemData.itemName);
            Destroy(gameObject);
        }
    }
}