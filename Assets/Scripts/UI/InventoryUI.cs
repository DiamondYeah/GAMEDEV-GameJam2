using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Serializable]
    public class InventoryItemUI
    {
        [Header("UI Settings")]
        [Tooltip("Image frame where the display of held item will be displayed")]
        public Image itemFrame;
        [Tooltip("Image where item's sprite will be visible")]
        public Image itemImage;
        [Tooltip("Text where item's text will be shown")]
        public TextMeshProUGUI itemText;
    }

    [Header("References")]
    [SerializeField]
    [Tooltip("Script for player inventory behavior")]
    private PlayerInventory inventory;

    [Space(14)]

    [Header("Inventory Items UI")]
    [SerializeField]
    [Tooltip("Image of Inventory when nothing is held")]
    private Sprite emptyImage;
    [SerializeField]
    [Tooltip("Color of inventory frame when item is currently held by player")]
    private Color activeHeldItemHighlight;
    [SerializeField]
    [Tooltip("Color of inventory frame when item is not currently held by player")]
    private Color defaultHeldItemHighlight;


    [Space(14)]

    [Header("Inventory Items UI")]
    [SerializeField]
    [Tooltip("Contains inventory UI where each element contains both the image and text of one held item in inventory")]
    private InventoryItemUI[] inventoryItemsUI = new InventoryItemUI[PlayerInventory.s_maxHeldItems];


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RefreshInventoryUI();
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.UpdatedPlayerInventory += RefreshInventoryUI;

    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.UpdatedPlayerInventory -= RefreshInventoryUI;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void RefreshInventoryUI()
    {
        Pickable[] heldItems = inventory.GetHeldItems();
        int activeItemIndex = inventory.GetActiveItemIndex();

        for (int i = 0; i < heldItems.Length; i++)
        {
            Pickable item = heldItems[i];
            bool hasHeldItem = item != null;

            // Show image and name if there is an activeItem in slot
            inventoryItemsUI[i].itemImage.sprite = hasHeldItem ? item.GetItemStats().itemImage : emptyImage;
            inventoryItemsUI[i].itemText.text = hasHeldItem  ? item.GetItemStats().itemName : null;

            // Change display depending if item is selected or not
            inventoryItemsUI[i].itemFrame.color = hasHeldItem && i == activeItemIndex ? activeHeldItemHighlight : defaultHeldItemHighlight;

        }

    }
}
