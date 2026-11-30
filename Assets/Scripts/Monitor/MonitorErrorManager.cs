using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public enum MonitorSystem
{
    CrystalCounter,
    Minimap,
    EnemyLocation,
    PlayerPosition,
    Alarm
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

    [Space(10)]

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 0;
    [Tooltip("How many crystals player has consumed before error is blocked from being performede")]
    public int crystalsToBlock = 0;


    [Header("Offset")]
    [Tooltip("Minimum offset for wrong crystal count")]
    public int minOffsetCount = 999;
    [Tooltip("Maximum offset for wrong crystal count")]
    public int maxOffsetCount = 999;
}

[Serializable]
public class EnemyLocationError : SystemError
{
    public MonitorSystem errorType = MonitorSystem.EnemyLocation;

    [Header("Level")]
    [Tooltip("Determines severity of error")]
    [Range(1, 2)]
    public int severity = 1;

    [Space(10)]

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 1;
    [Tooltip("How many crystals player has consumed before error is blocked from being performed")]
    public int crystalsToBlock = 999;


    [Header("Offset")]
    [Tooltip("Minimum offset for wrong enemy position")]
    public float minOffsetDistance = 1;
    [Tooltip("Maximum offset for wrong enemy position")]
    public float maxOffsetDistance = 3;
}

[Serializable]
public class PlayerPositionError : SystemError
{
    public MonitorSystem errorType = MonitorSystem.PlayerPosition;

    [Header("Level")]
    [Tooltip("Determines severity of error")]
    [Range(1, 2)]
    public int severity = 1;

    [Space(10)]

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 1;
    [Tooltip("How many crystals player has consumed before error is blocked from being performed")]
    public int crystalsToBlock = 999;


    [Header("Offset")]
    [Tooltip("Minimum offset for wrong player position")]
    public float minOffsetDistance = 1;
    [Tooltip("Maximum offset for wrong player position")]
    public float maxOffsetDistance = 3;
}

[Serializable]
public class MinimapError : SystemError
{
    public MonitorSystem errorType = MonitorSystem.Minimap;

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 6;
    [Tooltip("How many crystals player has consumed before error is blocked from being performede")]
    public int crystalsToBlock = 999;
}

[Serializable]
public class AlarmError : SystemError
{
    public MonitorSystem errorType = MonitorSystem.Alarm;

    [Header("Availability")]
    [Tooltip("How many crystals player has consumed before error can occur")]
    public int crystalsToUnlock = 0;
    [Tooltip("How many crystals player has consumed before error is blocked from being performed")]
    public int crystalsToBlock = 999;
}

public class SystemState
{
    // Properties to determine whether system is broken, what error it has, and what false value it has
    public bool isBroken { get; private set; }
    public SystemError error { get; private set; }
    public int falseValue { get; private set; }
    public Vector2 falseOffset { get; private set; }

    // Setter method that handles changing of system states to broken
    public void BreakSystem(SystemError error)
    {
        isBroken = true;
        this.error = error;
    }

    // Overload: Setter method that handles changing of system states to broken for crystal counter
    public void BreakSystem(SystemError error, int falseValue)
    {
        isBroken = true;
        this.error = error;
        this.falseValue = falseValue;
    }

    // Overload: Setter method that handles changing of system states to broken for enemy/player location
    public void BreakSystem(SystemError error, Vector2 falseOffset)
    {
        isBroken = true;
        this.error = error;
        this.falseOffset = falseOffset;
    }

    // Setter method that handles changing of system states to fixed
    public void FixSystem()
    {
        isBroken = false;
        error = null;
        falseValue = 0;
        falseOffset = Vector2.zero;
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

    // Error Settings for each system
    [Space(14)]
    [Header("Crystal Counter Error Settings")]
    [SerializeField]
    private CrystalCounterError[] crystalcountErrors;

    [Header("Enemy Location Error Settings")]
    [SerializeField]
    private EnemyLocationError[] enemyLocationErrors;

    [Header("Player Position Error Settings")]
    [SerializeField]
    private PlayerPositionError[] playerPositionErrors;

    [Header("Minimap Error Settings")]
    [SerializeField]
    private MinimapError[] minimapErrors;

    [Header("Alarm Error Settings")]
    [SerializeField]
    private AlarmError[] alarmErrors;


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

        if (currentTime >= timeUntilNextError)
        {
            // If there are still systems to break and not exceeding max error limit, get a random non-broken system to break
            if (systemsList.Length != brokenSystems.Count && brokenSystems.Count < maxErrors)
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

    // Max errors getter/setter for items like the Supercharger (0 = no new errors can appear)
    public int GetMaxErrors()
    {
        return maxErrors;
    }

    public void SetMaxErrors(int value)
    {
        maxErrors = Mathf.Max(0, value);
    }

    // Method fixes selected system from dictionary if broken (Also removes error info)
    public void FixSelectedSystem(MonitorSystem system)
    {
        if (systemStates[system].isBroken && brokenSystems.Contains(system))
        {
            systemStates[system].FixSystem();
            brokenSystems.Remove(system);

            EventManager.RaiseFixedSystemError(system, systemStates[system]); // Raise event for system fixed

            /// If system is of Alarm type, then raise that it was fixed to disable alarm sound
            if (system == MonitorSystem.Alarm)
            {
                EventManager.RaiseFixedAlarmError();
            }
        }

    }

    // Method continously finds a random system that is still not broken to break
    public MonitorSystem FindSystemToBreak()
    {
        while (true)
        {
            MonitorSystem selectedSystem = systemsList[Random.Range(0, systemsList.Length)];

            if (brokenSystems.Contains(selectedSystem))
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
        switch (system)
        {
            case MonitorSystem.CrystalCounter:
                hasSystemBroke = IncorrectCrystalValue(system);
                break;
            case MonitorSystem.Minimap:
                hasSystemBroke = MinimapBroken(system);
                break;
            case MonitorSystem.EnemyLocation:
                hasSystemBroke = IncorrectEnemyLocation(system);
                break;
            case MonitorSystem.PlayerPosition:
                hasSystemBroke = IncorrectPlayerPosition(system);
                break;
            case MonitorSystem.Alarm:
                hasSystemBroke = AlarmActivated(system);
                break;
        }

        if (hasSystemBroke)
        {
            brokenSystems.Add(system);

            EventManager.RaiseEncounteredSystemError(system, systemStates[system]);
        }
    }


    // Method breaks the crystal value of monitor by getting a specific error from crystalcountErrors
    private bool IncorrectCrystalValue(MonitorSystem system)
    {

        Debug.Log("ERROR CHECK: Incorrect Crystal Value");
        Debug.Log($"[{system}] consumed = {CrystalManager.crystalConsumed}");

        CrystalCounterError selectedError = null;
        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        // Loop through crystalcountErrors randomly until either an error is selected or none apply
        List<CrystalCounterError> errorList = crystalcountErrors.ToList();
        while (errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            CrystalCounterError error = errorList[randomIndex];

            if (currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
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

        if (selectedError == null)
        {
            return false;
        }

        systemStates[system].BreakSystem(selectedError, Random.Range(selectedError.minOffsetCount, selectedError.maxOffsetCount + 1));
        Debug.Log("SYSTEM BROKEN: Incorrect Crystal Value");
        return true;
    }

    // Method breaks the enemy location of monitor
    private bool IncorrectEnemyLocation(MonitorSystem system)
    {
        Debug.Log("ERROR CHECK: Incorrect Enemy Location");
        Debug.Log($"[{system}] consumed = {CrystalManager.crystalConsumed}");

        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        List<EnemyLocationError> errorList = enemyLocationErrors.ToList();
        EnemyLocationError selectedError = null;

        while (errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            EnemyLocationError error = errorList[randomIndex];

            if (currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
            {
                Debug.Log($"[{system}] selected element unlock={error.crystalsToUnlock}, block={error.crystalsToBlock}");
                selectedError = error;
                break;
            }
            errorList.RemoveAt(randomIndex);
        }

        if (selectedError == null) return false;

        // Random direction * random distance
        Vector2 offset = Random.insideUnitCircle.normalized *
                         Random.Range(selectedError.minOffsetDistance, selectedError.maxOffsetDistance);

        systemStates[system].BreakSystem(selectedError, offset);
        Debug.Log("SYSTEM BROKEN: Incorrect Enemy Location");

        return true;
    }

    // Method breaks the player position of monitor
    private bool IncorrectPlayerPosition(MonitorSystem system)
    {
        Debug.Log("ERROR CHECK: Incorrect Player Position");
        Debug.Log($"[{system}] consumed = {CrystalManager.crystalConsumed}");

        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        List<PlayerPositionError> errorList = playerPositionErrors.ToList();
        PlayerPositionError selectedError = null;

        // Loop through playerPositionErrors randomly until either an error is selected or none apply
        while (errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            PlayerPositionError error = errorList[randomIndex];

            if (currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
            {
                Debug.Log($"[{system}] selected element unlock={error.crystalsToUnlock}, block={error.crystalsToBlock}");
                selectedError = error;
                break;
            }
            errorList.RemoveAt(randomIndex);
        }

        if (selectedError == null) return false;

        // Random direction * random distance
        Vector2 offset = Random.insideUnitCircle.normalized *
                         Random.Range(selectedError.minOffsetDistance, selectedError.maxOffsetDistance);

        systemStates[system].BreakSystem(selectedError, offset);
        Debug.Log("SYSTEM BROKEN: Incorrect Player Position");
        return true;
    }

    // Method breaks the minimap of monitor
    private bool MinimapBroken(MonitorSystem system)
    {
        Debug.Log("ERROR CHECK: Minimap Broken");
        Debug.Log($"[{system}] consumed = {CrystalManager.crystalConsumed}");

        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        List<MinimapError> errorList = minimapErrors.ToList();
        MinimapError selectedError = null;

        while (errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            MinimapError error = errorList[randomIndex];

            if (currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
            {
                selectedError = error;
                break;
            }
            errorList.RemoveAt(randomIndex);
        }

        if (selectedError == null) return false;

        systemStates[system].BreakSystem(selectedError);
        Debug.Log("SYSTEM BROKEN: Minimap Broken");
        return true;
    }

    // Method causes activates the alarm system
    private bool AlarmActivated(MonitorSystem system)
    {
        Debug.Log("ERROR CHECK: Alarm Activated");
        Debug.Log($"[{system}] consumed = {CrystalManager.crystalConsumed}");

        int currentCrystalsConsumed = CrystalManager.crystalConsumed;

        List<AlarmError> errorList = alarmErrors.ToList();
        AlarmError selectedError = null;

        while (errorList.Count > 0)
        {
            int randomIndex = Random.Range(0, errorList.Count);
            AlarmError error = errorList[randomIndex];
            if (currentCrystalsConsumed >= error.crystalsToUnlock && error.crystalsToBlock > currentCrystalsConsumed)
            {
                selectedError = error;
                break;
            }
            errorList.RemoveAt(randomIndex);
        }

        if (selectedError == null) return false;

        systemStates[system].BreakSystem(selectedError);
        Debug.Log("SYSTEM BROKEN: Alarm Activated");
        EventManager.RaiseAlarmActivated();
        return true;
    }
}
