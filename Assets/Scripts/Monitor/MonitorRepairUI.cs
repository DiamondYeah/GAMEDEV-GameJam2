using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MonitorRepairUI : MonoBehaviour
{
    [Serializable]
    public class RepairableSystem
    {
        [Header("General Settings")]
        [Tooltip("UI Toggle of system")]
        public Toggle toggle;
        [Tooltip("UI Toggle Text of system")]
        public TextMeshProUGUI toggleText;
        [Tooltip("Monitor System associated with toggle")]
        public MonitorSystem system;

    }

    [Header("References")]
    [SerializeField]
    [Tooltip("Button UI associated with diagnostic scan")]
    private MonitorRepairSystem repairSystem;
    [SerializeField]
    [Tooltip("Button UI associated with diagnostic scan")]
    private Button diagnosticButton;
    [SerializeField]
    [Tooltip("Button UI associated with repair system")]
    private Button repairButton;

    [Space(14)]

    [Header("UI Settings")]
    [SerializeField]
    [Tooltip("Color to be displayed towards toggle text normally")]
    private Color normalColor;
    [SerializeField]
    [Tooltip("Color to be displayed towards toggle text if diagnostic scan determines said system has error")]
    private Color diagnosticErrorColor;

    [Space(14)]

    [Header("Repariable Systems UI")]
    [SerializeField]
    [Tooltip("List of Repariable Systems with each element containing a toggle and what system it fixes")]
    private RepairableSystem[] repairableSystems;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        // Add Listeners to Button to perform certain actions if pressed
        diagnosticButton.onClick.AddListener(() => GetSelectedSystemsToDiagnose());
        repairButton.onClick.AddListener(() => GetSelectedSystemsToRepair());

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Set all toggles to disabled and their colors to the normalColor
        foreach (RepairableSystem repairableSystem in repairableSystems)
        {
            repairableSystem.toggle.isOn = false;
            repairableSystem.toggleText.color = normalColor;
        }
    }

    // Add events/methods to be observed when active
    private void OnEnable()
    {
        RefreshRepairableSystemStates();
    }

    // Method refreshes Toggle States and checks whether a diagnostic scan occurred (which makes text turn red) and removes toggle checks
    private void RefreshRepairableSystemStates()
    {
        foreach (RepairableSystem repairableSystem in repairableSystems)
        {
            bool hasError = repairSystem.diagnosedSystems.Contains(repairableSystem.system);
            repairableSystem.toggleText.color = hasError ? diagnosticErrorColor : normalColor;

            repairableSystem.toggle.isOn = false;
        }
    }
    
    // Method gets all monitor systems from repairableSystems and calls Monitor Repair System to perform diagnostic scan
    private void GetSelectedSystemsToDiagnose()
    {
        HashSet<MonitorSystem> selectedSystems = new HashSet<MonitorSystem>(); // Use HashSet to avoid duplicates

        foreach(RepairableSystem repairableSystem in repairableSystems)
        {
            selectedSystems.Add(repairableSystem.system); 
        }

        if (selectedSystems.Count > 0)
        {
            repairSystem.StartDiagnostic(selectedSystems.ToList());
        }
    }

    // Method gets monitor systems with enabled toggles from repairableSystems and calls Monitor Repair System to perform repair 
    private void GetSelectedSystemsToRepair()
    {
        HashSet<MonitorSystem> selectedSystems = new HashSet<MonitorSystem>(); // Use HashSet to avoid duplicates

        foreach (RepairableSystem repairableSystem in repairableSystems)
        {
            if (repairableSystem.toggle.isOn)
            {
                selectedSystems.Add(repairableSystem.system);
            }
        }

        if (selectedSystems.Count > 0)
        {
            repairSystem.StartRepair(selectedSystems.ToList());
        }
    }
}
