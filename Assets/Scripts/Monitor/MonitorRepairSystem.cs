using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.VirtualTexturing;

public class MonitorRepairSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    [Tooltip("Reference to MonitorController script")]
    private MonitorController controller;

    [Space(14)]

    [Header("Diagnostic Settings")]
    [SerializeField]
    [Tooltip("How long one repair lasts")]
    private float diagnosticTime = 10f;

    [Space(14)]

    [Header("Repair Settings")]
    [SerializeField]
    [Tooltip("How long one repair lasts")]
    private float repairTime = 7f;

    public List<MonitorSystem> diagnosedSystems { get; private set; } =  new List<MonitorSystem>();
    private Coroutine routine;

    // Method checks for conditions first to determine if system repair is viable
    public void StartRepair(List<MonitorSystem> selectedSystems)
    {
        if(controller.currentState == MonitorState.Online && selectedSystems.Count > 0)
        {
            routine = StartCoroutine(RepairSystemRoutine(selectedSystems));
        }

    }

    // IEnumerator that performs routine to repair each system passed in the parameter list
    private IEnumerator RepairSystemRoutine(List<MonitorSystem> selectedSystems)
    {
        controller.SetCurrentState(MonitorState.Repairing);
        MonitorErrorManager errorManager = MonitorErrorManager.Instance;

        // For each system to repair, wait for a certain duration before calling MonitorErrorManager to fix current system
        foreach (MonitorSystem system in selectedSystems)
        {
            yield return new WaitForSeconds(repairTime);

            // Fix selected system and clear from diagnosed system list since it isn't broken anymore
            errorManager.FixSelectedSystem(system);
            diagnosedSystems.Remove(system);
        }

        yield return null;
        controller.SetCurrentState(MonitorState.Online);
    }

    // Method checks for conditions first to determine if diagnostic scan is viable
    public void StartDiagnostic(List<MonitorSystem> selectedSystems)
    {
        if (controller.currentState == MonitorState.Online && selectedSystems.Count > 0)
        {
            routine = StartCoroutine(PerformDiagnosticRoutine(selectedSystems));
        }

    }

    // IEnumerator that performs routine to repair each system passed in the parameter list
    private IEnumerator PerformDiagnosticRoutine(List<MonitorSystem> selectedSystems)
    {
        controller.SetCurrentState(MonitorState.Diagnosting);
        MonitorErrorManager errorManager = MonitorErrorManager.Instance;

        yield return new WaitForSeconds(diagnosticTime);

        // Check each system for its broken, if it is, add it to the diagnosedSystems list
        diagnosedSystems.Clear(); // Remove all diganosed systems from list before checking for new ones
        foreach (MonitorSystem system in selectedSystems)
        {
            SystemState systemState = errorManager.GetState(system);

            if (systemState.isBroken)
            {
                diagnosedSystems.Add(system);
            }
        }

        yield return null;

        EventManager.RaiseDiagnosedSystems();
        controller.SetCurrentState(MonitorState.Online);
    }
}
