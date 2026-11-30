using TMPro;
using UnityEngine;

public class CrystalUIDisplay : MonoBehaviour
{
    [SerializeField]
    [Tooltip("TMPro Text for displaying current crystal counter in map")]
    private TMP_Text crystalUIText;

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.UpdatedCrystalCount += UpdateCrystalCountUI;
        EventManager.EncounteredSystemError += HandleSystemChange;
        EventManager.FixedSystemError += HandleSystemChange;

        UpdateCrystalCountUI(CrystalManager.crystalCount); // Update text whenever its activated again
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.UpdatedCrystalCount -= UpdateCrystalCountUI;
        EventManager.EncounteredSystemError -= HandleSystemChange;
        EventManager.FixedSystemError -= HandleSystemChange;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Method checks for any system changes and calls corresponding methods to update
    private void HandleSystemChange(MonitorSystem system, SystemState state)
    {
        if(system == MonitorSystem.CrystalCounter)
        {
            UpdateCrystalCountUI(CrystalManager.crystalCount);
        }

    }

    // Method updates crystal count by updating text by whatever count is passed in the parameter
    private void UpdateCrystalCountUI(int count)
    {
        // CHeck whether current system state within MonitorErrorManager is broken. If so, show a broken version and show correct version if not
        SystemState state = MonitorErrorManager.Instance != null ? MonitorErrorManager.Instance.GetState(MonitorSystem.CrystalCounter) : null;
        crystalUIText.text = (state != null && state.isBroken) ? (count + state.falseValue).ToString() : count.ToString();
    }
}
