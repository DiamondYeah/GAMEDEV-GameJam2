using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    // Crystal Events
    public static Action CollectedCrystal;
    public static Action<int> UpdatedCrystalCount;

    // Error Events
    public static Action<MonitorSystem, SystemState> EncounteredSystemError;
    public static Action<MonitorSystem, SystemState> FixedSystemError;

    // Monitor Events
    public static Action SwitchedMonitorView;
    public static Action<bool> SwitchedFocusMode;



    // Crystal Events Functions
    public static void RaiseCollectedCrystal() => CollectedCrystal?.Invoke();
    public static void RaiseUpdatedCrystalCount(int count) => UpdatedCrystalCount?.Invoke(count);

    // Error Events Functions
    public static void RaiseEncounteredSystemError(MonitorSystem system, SystemState state) => EncounteredSystemError?.Invoke(system, state);
    public static void RaiseFixedSystemError(MonitorSystem system, SystemState state) => FixedSystemError?.Invoke(system, state);

    // Monitor Events Functions
    public static void RaiseSwitchedMonitorView() => SwitchedMonitorView?.Invoke();
    public static void RaiseSwitchedFocusMode(bool isFocused) => SwitchedFocusMode?.Invoke(isFocused);


}
