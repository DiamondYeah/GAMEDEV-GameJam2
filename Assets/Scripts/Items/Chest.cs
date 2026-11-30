using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

/// <summary>
/// Chest: look at it and press E (within range) to open it. It rolls one item using the
/// chances you set and spawns it above the chest, where the player can pick it up normally.
/// Needs a non-trigger Collider on the chest (or one of its children).
/// </summary>
public class Chest : MonoBehaviour
{
    [Serializable]
    public class ChestItem
    {
        [Tooltip("Just a label for the Inspector, e.g. Flashlight")]
        public string name;

        [Tooltip("The item prefab (needs Pickable + Rigidbody)")]
        public GameObject prefab;

        [Tooltip("Higher = more likely. These don't have to add up to 100; " +
                 "an item's odds = its chance / the sum of all chances.")]
        [Min(0f)] public float chance = 20f;
    }

    [Header("Items")]
    [Tooltip("Flashlight, Quickfix, Supercharger, Scrying Eye, Energy Drink")]
    [SerializeField] private ChestItem[] items;

    [Header("Opening")]
    [SerializeField] private Key interactKey = Key.E;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private Camera playerCamera;
    [Tooltip("Where the item appears. Leave empty to spawn just above the chest.")]
    [SerializeField] private Transform spawnPoint;
    [Tooltip("If true the chest can only be opened once.")]
    [SerializeField] private bool oneTimeOnly = true;

    private bool isOpened;

    private void Awake()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (oneTimeOnly && isOpened) return;
        if (Keyboard.current == null || !Keyboard.current[interactKey].wasPressedThisFrame) return;
        if (!IsPlayerLookingAtChest()) return;

        Open();
    }

    private bool IsPlayerLookingAtChest()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null) return false;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Ignore))
            return hit.collider.transform.IsChildOf(transform); // works with colliders on child objects

        return false;
    }

    // Right-click the component header in Play mode to test it.
    [ContextMenu("Open Chest")]
    public void Open()
    {
        if (oneTimeOnly && isOpened) return;

        ChestItem chosen = RollItem();
        if (chosen == null)
        {
            Debug.LogWarning("Chest: no item to give. Fill in the Items list (prefab + chance above 0).", this);
            return;
        }

        isOpened = true;

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * 1.2f;
        Instantiate(chosen.prefab, position, Quaternion.identity);

        Debug.Log($"Chest opened: {chosen.name}");
        Destroy(gameObject);
    }

    // Weighted random pick: each item's odds are its chance divided by the total of all chances
    private ChestItem RollItem()
    {
        if (items == null) return null;

        float total = 0f;
        foreach (ChestItem item in items)
        {
            if (item.prefab != null && item.chance > 0f)
                total += item.chance;
        }

        if (total <= 0f) return null;

        float roll = Random.Range(0f, total);
        float cumulative = 0f;
        ChestItem last = null;

        foreach (ChestItem item in items)
        {
            if (item.prefab == null || item.chance <= 0f) continue;

            cumulative += item.chance;
            last = item;

            if (roll <= cumulative)
                return item;
        }
         // safety net for floating point rounding

        return last; // safety net for floating point rounding
    }
}