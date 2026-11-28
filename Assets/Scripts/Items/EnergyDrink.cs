using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Energy drink: temporarily boosts the player's speed by editing the player's runtime stats
/// (PlayerController.runtimeStats), then puts the original values back.
/// Put it on the item (the one with Pickable). While held, right click drinks it.
/// </summary>
public class EnergyDrink : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The Player object with PlayerController. Optional: found automatically if empty.")]
    [SerializeField] private PlayerController player;

    [Header("Energy Drink")]
    [Tooltip("Multiplies walk speed, sprint speed and max velocity (1.5 = 50% faster)")]
    [SerializeField] private float speedMultiplier = 1.5f;
    [Tooltip("How many seconds the boost lasts")]
    [SerializeField] private float duration = 10f;

    [Header("Use")]
    [Tooltip("Drink with right click while the item is being held.")]
    [SerializeField] private bool useOnRightClickWhenHeld = true;
    [SerializeField] private bool destroyAfterUse = true;

    // Small helper object that runs the timer so destroying the item doesn't cancel it.
    // When it is destroyed (timer ends, scene reloads, or Play mode stops) it restores the stats.
    private class Runner : MonoBehaviour
    {
        public Action OnEnd;

        private void OnDestroy()
        {
            OnEnd?.Invoke();
            OnEnd = null;
        }
    }

    // Unity-null once the runner is destroyed
    private static GameObject activeRunner;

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
        if (player == null)
            player = FindAnyObjectByType<PlayerController>();

        if (player == null || player.runtimeStats == null)
        {
            Debug.LogWarning("EnergyDrinkItem: couldn't find the PlayerController / its runtime stats.", this);
            return;
        }

        // Already boosted: don't stack, and don't use up the item
        if (activeRunner != null)
        {
            Debug.Log("EnergyDrinkItem: boost already active");
            return;
        }

        // The player's movement reads this runtime copy, not the PlayerStats asset
        PlayerStats stats = player.runtimeStats;

        // Remember the real values so they can be put back exactly
        float originalBaseSpeed = stats.baseSpeedMultipler;
        float originalSprintSpeed = stats.sprintSpeedMultiplier;
        float originalMaxVelocity = stats.maxVelocity;

        stats.baseSpeedMultipler = originalBaseSpeed * speedMultiplier;
        stats.sprintSpeedMultiplier = originalSprintSpeed * speedMultiplier;
        stats.maxVelocity = originalMaxVelocity * speedMultiplier;

        Debug.Log($"Energy drink: speed x{speedMultiplier} for {duration}s");

        activeRunner = new GameObject("EnergyDrinkRunner");
        Runner runner = activeRunner.AddComponent<Runner>();
        runner.OnEnd = () =>
        {
            if (stats != null)
            {
                stats.baseSpeedMultipler = originalBaseSpeed;
                stats.sprintSpeedMultiplier = originalSprintSpeed;
                stats.maxVelocity = originalMaxVelocity;
            }

            activeRunner = null;
            Debug.Log("Energy drink wore off");
        };
        runner.StartCoroutine(EndAfter(activeRunner, duration));

        if (destroyAfterUse)
        {
            EventManager.RaiseUsedPickableItem();
            Destroy(gameObject);
        }

    }

    private static IEnumerator EndAfter(GameObject runnerObject, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Destroy(runnerObject); // triggers the restore in Runner.OnDestroy
    }
}