using UnityEngine;

public class MinimapUIDisplay : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The Minimap Display object (NOT Minimap Panel)")]
    private GameObject minimapDisplay;

    [SerializeField]
    [Tooltip("'NO SIGNAL' display object shown while broken")]
    private GameObject brokenOverlay;

    private void Awake()
    {
        // Ensure that the minimap display is active and the broken overlay is inactive at the start
        if (minimapDisplay != null) minimapDisplay.SetActive(true);
        if (brokenOverlay != null) brokenOverlay.SetActive(false);
    }

    private void OnEnable()
    {
        EventManager.EncounteredSystemError += HandleSystemChange;
        EventManager.FixedSystemError += HandleSystemChange;
        Refresh();
    }

    private void OnDisable()
    {
        EventManager.EncounteredSystemError -= HandleSystemChange;
        EventManager.FixedSystemError -= HandleSystemChange;
    }

    // Method handles the system change events and refreshes the minimap display accordingly
    private void HandleSystemChange(MonitorSystem system, SystemState state)
    {
        if (system == MonitorSystem.Minimap) Refresh();
    }

    // Method refreshes the minimap display based on the current state of the minimap system
    private void Refresh()
    {
        if (MonitorErrorManager.Instance == null) return;

        bool broken = MonitorErrorManager.Instance.GetState(MonitorSystem.Minimap).isBroken;
        minimapDisplay.SetActive(!broken);
        if (brokenOverlay != null) brokenOverlay.SetActive(broken);
    }
}
