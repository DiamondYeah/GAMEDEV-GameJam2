using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // Crystal Events
    public static Action CollectedCrystal;
    public static Action<int> UpdatedCrystalCount;
    public static Action CollectedAllCrystals;

    // Enemy Events
    public static Action FoundPlayerLocation;
    public static Action LostPlayerLocation;
    public static Action StunnedEnemy;
    public static Action CaughtPlayer;

    // Error Events
    public static Action<MonitorSystem, SystemState> EncounteredSystemError;
    public static Action<MonitorSystem, SystemState> FixedSystemError;
    public static Action AlarmActivated;
    public static Action FixedAlarmError;

    // Monitor Events
    public static Action SwitchedMonitorView;
    public static Action<bool> SwitchedFocusMode;
    public static Action DiagnosedSystems;

    // Item and Inventory Events
    public static Action<AudioStats> UsedPickableItem;
    public static Action ConsumedItem;
    public static Action PickedUpItem;
    public static Action UpdatedPlayerInventory;

    // Game Events
    public static Action GameWasPaused;
    public static Action GameWasUnpaused;


    // Crystal Events Functions
    public static void RaiseCollectedCrystal() => CollectedCrystal?.Invoke();
    public static void RaiseUpdatedCrystalCount(int count) => UpdatedCrystalCount?.Invoke(count);
    public static void RaiseCollectedAllCrystals() => CollectedAllCrystals?.Invoke();

    // Enemy Events Functions
    public static void RaiseFoundPlayerLocation() => FoundPlayerLocation?.Invoke();
    public static void RaiseLostPlayerLocation() => LostPlayerLocation?.Invoke();
    public static void RaiseStunnedEnemy() => StunnedEnemy?.Invoke();
    public static void RaiseCaughtPlayer() => CaughtPlayer?.Invoke();

    // Error Events Functions
    public static void RaiseEncounteredSystemError(MonitorSystem system, SystemState state) => EncounteredSystemError?.Invoke(system, state);
    public static void RaiseFixedSystemError(MonitorSystem system, SystemState state) => FixedSystemError?.Invoke(system, state);
    public static void RaiseAlarmActivated() => AlarmActivated?.Invoke();
    public static void RaiseFixedAlarmError() => FixedAlarmError?.Invoke(); 

    // Monitor Events Functions
    public static void RaiseSwitchedMonitorView() => SwitchedMonitorView?.Invoke();
    public static void RaiseSwitchedFocusMode(bool isFocused) => SwitchedFocusMode?.Invoke(isFocused);
    public static void RaiseDiagnosedSystems() => DiagnosedSystems?.Invoke();

    // Inventory Events Functions
    public static void RaiseUsedPickableItem(AudioStats stats = null) => UsedPickableItem?.Invoke(stats);
    public static void RaiseConsumedItem() => ConsumedItem?.Invoke();
    public static void RaisePickedUpItem() => PickedUpItem?.Invoke();
    public static void RaiseUpdatedPlayerInventory() => UpdatedPlayerInventory?.Invoke();

    // Game Events Functions
    public static void RaiseGameWasPaused() => GameWasPaused?.Invoke();
    public static void RaiseGameWasUnpaused() => GameWasUnpaused?.Invoke();

}
