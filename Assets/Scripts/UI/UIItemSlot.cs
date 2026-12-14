using System;
using SystemItems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class UIItemSlot : MonoBehaviour, IPointerDownHandler
    {
        [Header("Setup")]
        [SerializeField] private Image itemIcon;
        [SerializeField] private TextMeshProUGUI itemStackSize;
        
        private InventoryItem ItemInSlot { get; set; }
        private InventoryPlayer playerInventory;

        private void Awake()
        {
            playerInventory = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<InventoryPlayer>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (ItemInSlot == null) return;
            playerInventory.TryToEquipItem(ItemInSlot);
        }
        
        public void UpdateSlot(InventoryItem inventoryItem)
        {
            ItemInSlot = inventoryItem;
            if (ItemInSlot == null)
            {
                itemStackSize.text = "";
                itemIcon.color = Color.clear;
                return;
            }
            
            Color color = Color.white;
            color.a = 0.9f;
            
            itemIcon.color = color;
            itemIcon.sprite = ItemInSlot.itemData.itemIcon;
            itemStackSize.text = ItemInSlot.stackSize.ToString();
        }
    }
}