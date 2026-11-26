using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using Random = UnityEngine.Random;

public enum MonitorSystem
{
    CrystalCounter,
    //Minimap,
    //EnemyLocation,
    //PlayerPosition,
    //Alarm
}

[Serializable]
public abstract class SystemError
{

}

[Serializable]
public class CrystalCounterError : SystemError
{
    public MonitorSystem errorType = MonitorSystem.CrystalCounter;

    [Header("Level")]
    [Tooltip("Determines severity of error")]
    [Range(1, 3)]
    public int severity = 1;

    [Space(14)]

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 0;
    [Tooltip("How many crystals player has consumed before error is blocked from being performede")]
    public int crystalsToBlock = 0;

    [Space(14)]

    [Header("Offset")]
    [Tooltip("Minimum offset for wrong crystal count")]
    public int minOffsetCount = 999;
    [Tooltip("Maximum offset for wrong crystal count")]
    public int maxOffsetCount = 999;
}

public class SystemState
{
    public bool isBroken { get; private set; }
    public SystemError error { get; private set; }
    public int falseValue { get; private set; }

    // Setter method that handles changing of system states to broken
    public void BreakSystem(SystemError error, int falseValue)
    {
        isBroken = true;
        this.error = error;
        this.falseValue = falseValue;
    }

    // Setter method that handles changing of system states to fixed
    public void FixSystem()
    {
        isBroken = false;
        error = null;
        falseValue = 0;
    }
}


public class MonitorErrorManager : MonoBehaviour
{
    [Header("Monitor Errors")]
    [SerializeField]
    [Range(0f, 300f)]
    private float minErrorInterval = 40f;
    [SerializeField]
    [Range(0f, 300f)]
    private float maxErrorInterval = 80f;
    [SerializeField]
    private int maxErrors = 3;

    [Space(14)]
    [Header("Crystal Counter Error Settings")]
    [SerializeField]
    private CrystalCounterError[] crystalcountErrors;

    // Singleton Instance of MonitorErrorManager that can be referenced
    public static MonitorErrorManager Instance { get; private set; }

    // References for system list, what are broken, and a dictionary that stores each system and their current state (broken or not)
    MonitorSystem[] systemsList;
    private List<MonitorSystem> brokenSystems = new List<MonitorSystem>();
    private Dictionary<MonitorSystem, SystemState> systemStates = new Dictionary<MonitorSystem, SystemState>();

    // References for time until an error occurs
    private float timeUntilNextError;
    private float currentTime;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Create a singleton manager by making sure only one instance exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;


        systemsList = (MonitorSystem[])Enum.GetValues(typeof(MonitorSystem));

        foreach (MonitorSystem system in systemsList)
        {
            systemStates[system] = new SystemState();
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeUntilNextError = Random.Range(minErrorInterval, maxErrorInterval);
    }

    // Update is called once per frame
    void Update()
    {
        currentTime += Time.deltaTime;

        if(currentTime >= timeUntilNextError)
        {
            // If there are still systems to break and not exceeding max error limit, get a random non-broken system to break
            if(systemsList.Length != brokenSystems.Count && brokenSystems.Count < maxErrors)
            {
                MonitorSystem systemToBreak = FindSystemToBreak();
                BreakSelectedSystem(systemToBreak);
            }

            timeUntilNextError = Random.Range(minErrorInterval, maxErrorInterval);
            currentTime = 0f;
        }
    }

    public SystemState GetState(MonitorSystem system)
    {
        return systemStates[system];
    }

    // Method fixes selected system from dictionary if broken (Also removes error info)
    public void FixSelectedSystem(MonitorSystem system)
    {
        if(systemStates[system].isBroken && brokenSystems.Contains(system))
        {
            systemStates[system].FixSystem();
            brokenSystems.Remove(system);

            EventManager.RaiseFixedSystemError(system, systemStates[system]); // Raise event for system fixed
        }

    }

    // Method continously finds a random system that is still not broken to break
    public MonitorSystem FindSystemToBreak()
    {
        while(true)
        {
            MonitorSystem selectedSystem = systemsList[Random.Range(0, systemsList.Length)];

            if(brokenSystems.Contains(selectedSystem))
            {
                continue;
            }
            else
            {
                return selectedSystem;
            }
        }
    }


    // Method uses a switch to call method to break depending on passed MonitorSystem value
    public void BreakSelectedSystem(MonitorSystem system)
    {
        bool hasSystemBroke = false;
        switch(system)
        {
            case MonitorSystem.CrystalCounter:
                hasSystemBroke = IncorrectCrystalValue(system); 
                break;
            //case MonitorSystem.Minimap:
                hasSystemBroke = IncorrectCrystalValue(system);
                break;
            //case MonitorSystem.EnemyLocation:
                hasSystemBroke = IncorrectCrystalValue(system);
                break;
            //case MonitorSystem.PlayerPosition:
                hasSystemBroke = IncorrectCrystalValue(system);
                break;
            //case MonitorSystem.Alarm:
                hasSystemBroke = IncorrectCrystalValue(system);
                break;
        }

        if(hasSystemBroke)
        {
            brokenSystems.Add(system);

            EventManager.RaiseEncounteredSystemError(system, systemStates[system]);
        }
    }

    // Max errors getter/setter for items like the Supercharger (0 = no new errors can appear)
    public int GetMaxErrors()
    {
        return maxErrors;
    }

    public void SetMaxErrors(int value)
    {
        maxErrors = Mathf.Max(0, value);
    }

    // Method breaks the crystal value of monitor by getting a specific error from crystalcountErrors
    private bool IncorrectCrystalValue(MonitorSystem system)
    {

        Debug.Log("ERROR");

        CrystalCounterError selectedError = null;
        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        // Loop through crystalcountErrors randomly until either an error is selected or none apply
        List<CrystalCounterError> errorList = crystalcountErrors.ToList();
        while(errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            CrystalCounterError error = errorList[randomIndex];
            
            if(currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
            {
                Debug.Log("ADD");
                selectedError = error;
                break;
            }
            else
            {
                Debug.Log("REMOVED");
                errorList.RemoveAt(randomIndex);
            }
        }

        if(selectedError == null)
        {
            return false;
        }

        systemStates[system].BreakSystem(selectedError, Random.Range(selectedError.minOffsetCount, selectedError.maxOffsetCount + 1));
        return true;
    }

}
