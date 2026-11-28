using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

/// <summary>
/// Item that fixes one random broken monitor system by calling MonitorErrorManager.
/// Put it on the item (the one with Pickable). While held, right click uses it.
/// You can also call Use() from your own item/inventory code.
/// </summary>
public class Quickfix : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Optional. Lets the item clear the red 'diagnosed' text in the repair panel.")]
    [SerializeField] private MonitorRepairSystem repairSystem;

    [Header("Use")]
    [Tooltip("Use the item with right click while it is being held.")]
    [SerializeField] private bool useOnRightClickWhenHeld = true;
    [SerializeField] private bool destroyAfterUse = true;
    [Tooltip("If true, the item is only used up when it actually fixed something.")]
   

    private Pickable pickable;

    private void Awake()
    {
        TryGetComponent(out pickable);
    }

    private void Update()
    {
        if (!useOnRightClickWhenHeld || pickable == null || !pickable.IsHeld) return;

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            Use();
    }

    public void Use()
    {
        MonitorErrorManager manager = MonitorErrorManager.Instance;
        if (manager == null)
        {
            Debug.LogWarning("FixErrorItem: no MonitorErrorManager in the scene.", this);
            return;
        }

        // Collect every system that is currently broken
        List<MonitorSystem> brokenSystems = new List<MonitorSystem>();
        foreach (MonitorSystem system in Enum.GetValues(typeof(MonitorSystem)))
        {
            if (manager.GetState(system).isBroken)
                brokenSystems.Add(system);
        }

        bool fixedSomething = brokenSystems.Count > 0;
        MonitorSystem fixedSystem = default;

        if (fixedSomething)
        {
            // Pick one at random and let the manager fix it
            fixedSystem = brokenSystems[Random.Range(0, brokenSystems.Count)];
            manager.FixSelectedSystem(fixedSystem);
            Debug.Log($"FixErrorItem: fixed {fixedSystem}");
        }
        else
        {
            Debug.Log("FixErrorItem: nothing is broken");
        }

        // Stops the repair panel still showing it red until the next scan.
        if (fixedSomething && repairSystem != null)
            repairSystem.diagnosedSystems.Remove(fixedSystem);

        if (destroyAfterUse)
        {
            EventManager.RaiseUsedPickableItem();
            Destroy(gameObject);
        }

    }
}
