using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    // Determins how much items the player can hold
    public static int s_maxHeldItems {get; private set;} = 2;

    [Header("Player Actions")]
    [SerializeField]
    [Tooltip("Obtains player input to keybind specific actions with inventory")]
    private PlayerInput playerInput;

    [Header("Held Location")]
    [SerializeField]
    [Tooltip("Amount of items player can hold")]
    private Transform heldItemTransform;
    
    // Information regarding held items and what active item is currently held
    private Pickable[] heldItems = new Pickable[s_maxHeldItems];
    private int activeItemIndex;

    // Input actions for monitor actions
    private InputAction swap1Action;
    private InputAction swap2Action;
    private InputAction dropItemAction;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        swap1Action = playerInput.actions["Swap1"];
        swap2Action = playerInput.actions["Swap2"];
        dropItemAction = playerInput.actions["DropItem"];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeItemIndex = 0;
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.ConsumedItem += RemoveItemFromInventory;

        swap1Action.performed += PerformSwap1;
        swap2Action.performed += PerformSwap2;
        dropItemAction.performed += PerformDropItem;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.ConsumedItem -= RemoveItemFromInventory;
 
        swap1Action.performed -= PerformSwap1;
        swap2Action.performed -= PerformSwap2;
        dropItemAction.performed -= PerformDropItem;
    }

    // Method returns heldItems
    public Pickable[] GetHeldItems()
    {
        return heldItems;
    }

    // Method returns heldItems
    public int GetActiveItemIndex()
    {
        return activeItemIndex;
    }

    // Method adds item to inventory by checking for either empty slots or overwriting active item held. Also equips newly added item
    public void AddItemToInventory(Pickable item)
    {
        int targetIndex = heldItems[activeItemIndex] == null ? activeItemIndex : Array.FindIndex(heldItems , item => item == null);

        // If no empty slot was found, overwrite the active item currently held by dropping active item
        if(targetIndex == -1)
        {
            if(activeItemIndex < 0)
            {
                activeItemIndex = 0;
            }

            RemoveItemFromInventory();
            targetIndex = activeItemIndex;
        }

        // Equip item
        activeItemIndex = targetIndex;
        heldItems[targetIndex] = item;
        item.OnPickedUp(heldItemTransform);

        // Raise event for audio and call method to show equipped item
        EventManager.RaisePickedUpItem();
        EquipItem();
    }

    private void RemoveItemFromInventory()
    {
        Pickable item = heldItems[activeItemIndex];
        if (heldItems[activeItemIndex] == null)
        {
            return;
        }

        // Drop item
        item.OnDropped();
        heldItems[activeItemIndex] = null;

        // Call function to show equipped item
        EquipItem();
    }


    // Equip active item shown in inventory
    private void SwapTo(int index)
    {
        if(activeItemIndex == index)
        {
            return;
        }

        activeItemIndex = index;
        EquipItem();

    }

    // Method equips active item shown in inventory when called by checking activeItemIndex
    private void EquipItem()
    {
        // Iterate through pickable array, and only enable item if index is equal to activeItemIndex. Disable the other one.
        for(int i = 0; i < s_maxHeldItems; i++)
        {
            if (heldItems[i] != null)
            {
                heldItems[i].SetEquipped(i == activeItemIndex);
            }
        }

        EventManager.RaiseUpdatedPlayerInventory();
    }

    // Method equips active item held by player by calling setEquipped and passing false for the argument
    private void UnequipItem()
    {
        // Iterate through pickable array, and disable all items by passing false to SetEquipped
        for (int i = 0; i < s_maxHeldItems; i++)
        {
            if (heldItems[i] != null)
            {
                heldItems[i].SetEquipped(false);
            }
        }

        activeItemIndex = -1; // Set to -1 to remove item from being active
        EventManager.RaiseUpdatedPlayerInventory();
    }

    public void PerformSwap1(InputAction.CallbackContext context)
    {
        if(0 == activeItemIndex)
        {
            UnequipItem();
            return;
        }
        
        SwapTo(0);
    }

    public void PerformSwap2(InputAction.CallbackContext context)
    {
        if (1 == activeItemIndex)
        {
            UnequipItem();
            return;
        }

         SwapTo(1);
    }

    public void PerformDropItem(InputAction.CallbackContext context)
    {
        RemoveItemFromInventory();
    }
}
