using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Supercharger: temporarily removes all monitor errors, then brings them back.
/// Put it on the item (the one with Pickable). While held, right click uses it.
/// Uses MonitorErrorManager's public methods only (plus Get/SetMaxErrors).
/// </summary>
public class SuperchargerItem : MonoBehaviour
{
    [Header("Supercharger")]
    [Tooltip("How many seconds the monitor stays error-free")]
    [SerializeField] private float duration = 15f;

    [Header("References")]
    [Tooltip("Lets the supercharger clear the red 'diagnosed' text in the repair panel.")]
    [SerializeField] private MonitorRepairSystem repairSystem;

    [Header("Use")]
    [Tooltip("Use the item with right click while it is being held.")]
    [SerializeField] private bool useOnRightClickWhenHeld = true;
    [SerializeField] private bool destroyAfterUse = true;

    // Which manager is currently supercharged (becomes Unity-null if that manager is destroyed)
    private static MonitorErrorManager activeManager;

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
            Debug.LogWarning("SuperchargerItem: no MonitorErrorManager in the scene.", this);
            return;
        }

        // Already running: don't stack, and don't use up the item
        if (activeManager != null && activeManager == manager)
        {
            Debug.Log("SuperchargerItem: supercharge already active");
            return;
        }

        activeManager = manager;

        // Runs on the manager, not on this item, so destroying the item doesn't stop the timer
        manager.StartCoroutine(SuperchargeRoutine(manager, repairSystem, duration));

        if (destroyAfterUse)
        {
            EventManager.RaiseUsedPickableItem();
            Destroy(gameObject);
        }

    }

    private static IEnumerator SuperchargeRoutine(MonitorErrorManager manager, MonitorRepairSystem repairSystem, float duration)
    {
        // 1. Save which systems are broken right now
        List<MonitorSystem> savedSystems = new List<MonitorSystem>();
        foreach (MonitorSystem system in Enum.GetValues(typeof(MonitorSystem)))
        {
            if (manager.GetState(system).isBroken)
                savedSystems.Add(system);
        }

        // 2. Block new errors, then fix everything that is broken
        int originalMaxErrors = manager.GetMaxErrors();
        manager.SetMaxErrors(0);

        // Systems the player had already diagnosed (red text); remembered so the red can come back
        List<MonitorSystem> savedDiagnosed = new List<MonitorSystem>();

        foreach (MonitorSystem system in savedSystems)
        {
            manager.FixSelectedSystem(system);

            // Clears the red text for this system
            if (repairSystem != null && repairSystem.diagnosedSystems.Remove(system))
                savedDiagnosed.Add(system);
        }

        Debug.Log($"Supercharger ON for {duration}s ({savedSystems.Count} errors saved)");

        yield return new WaitForSeconds(duration);

        // 3. Allow errors again and bring the saved ones back
        manager.SetMaxErrors(originalMaxErrors);

        foreach (MonitorSystem system in savedSystems)
        {
            manager.BreakSelectedSystem(system);

            // Bring the red back for systems that were already diagnosed and are broken again
            if (savedDiagnosed.Contains(system)
                && manager.GetState(system).isBroken
                && !repairSystem.diagnosedSystems.Contains(system))
            {
                repairSystem.diagnosedSystems.Add(system);
            }
        }

        Debug.Log($"Supercharger OFF ({savedSystems.Count} errors restored)");

        activeManager = null;
    }
}