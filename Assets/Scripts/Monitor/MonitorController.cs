using TMPro; 
using UnityEngine;
using UnityEngine.InputSystem;

public enum MonitorState
{
    Online,
    Diagnosting,
    Repairing
}


public class MonitorController : MonoBehaviour
{
    [Header("Player Actions")]
    [SerializeField]
    [Tooltip("Obtains player input to keybind specific actions with monitor")]
    private PlayerInput playerInput;

    [Space(14)]

    [Header("Panel Switching")]
    [SerializeField]
    [Tooltip("Panel that contains minimap screen UI and information")]
    private GameObject minimapPanel;
    [SerializeField]
    [Tooltip("Panel that contains repair screen UI and information")]
    private GameObject repairPanel;
    [SerializeField]
    [Tooltip("Panel that shows whenever the monitor is performing a diagnostic scan")]
    private GameObject diagnosingPanel;
    [SerializeField]
    [Tooltip("Panel that shows whenever the monitor is performing repairs")]
    private GameObject repairingPanel;

    [HideInInspector]
    public MonitorState currentState { get; private set; }

    private bool isFocused = false;

    // Input actions for monitor actions
    private InputAction switchMonitorViewAction;
    private InputAction switchFocusAction;


    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    private void Awake()
    {
        switchMonitorViewAction = playerInput.actions["ChangeMonitorView"];
        switchFocusAction = playerInput.actions["FocusMonitor"];
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeFocus(false);
        SetCurrentState(MonitorState.Online);
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        switchMonitorViewAction.performed += OnChangeMonitorView;
        switchFocusAction.performed += OnFocusMonitor;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        switchMonitorViewAction.performed -= OnChangeMonitorView;
        switchFocusAction.performed -= OnFocusMonitor;
    }

    // Method updates the current state of the monitor and what views are active or not
    public void SetCurrentState(MonitorState state)
    {
        currentState = state;

        // Show repair panel after performing diagnostic scan or repairing systems
        if((diagnosingPanel.activeInHierarchy || repairingPanel.activeInHierarchy) && currentState == MonitorState.Online)
        {
            repairPanel.SetActive(true);
        }

        diagnosingPanel.SetActive(currentState == MonitorState.Diagnosting);
        repairingPanel.SetActive(currentState == MonitorState.Repairing);

        // Disable both minimap and repair panel if status is not online
        if (currentState != MonitorState.Online)
        {
            minimapPanel.SetActive(false);
            repairPanel.SetActive(false);
        }
    }

    // Method toggles focus whenever method is called. Also changes cursor visibility and lock state depending if focused on monitor or not
    private void ChangeFocus(bool isFocus)
    {
        isFocused = isFocus;
        Cursor.visible = isFocused;
        Cursor.lockState = isFocused ? CursorLockMode.None : CursorLockMode.Locked;
        EventManager.RaiseSwitchedFocusMode(isFocused);

        Debug.Log(isFocused);
    }

    // Method performs ChangeMonitorView action by toggling minimapPanel and repairPanel
    public void OnChangeMonitorView(InputAction.CallbackContext context)
    {
        if (currentState == MonitorState.Online && switchMonitorViewAction.IsPressed())
        {
            minimapPanel.SetActive(!minimapPanel.gameObject.activeInHierarchy);
            repairPanel.SetActive(!repairPanel.gameObject.activeInHierarchy);

            EventManager.RaiseSwitchedMonitorView();
        }

    }

    // Method performs FocusMonitor action by calling ChangeFocus to toggle focus
    public void OnFocusMonitor(InputAction.CallbackContext context)
    {
        ChangeFocus(!isFocused);
    }
}
