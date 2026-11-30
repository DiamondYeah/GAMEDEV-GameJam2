using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField]
    private PlayerStats playerStats;

    // Store components
    private Rigidbody rb;

    // Store boolean for enabled or disabled movement
    private bool isMovementEnabled;

    // Copy of player stats for adjusting values at runtime
    [HideInInspector]
    public PlayerStats runtimeStats { get; private set; }

    // Get Movement Script to only be enabled when in player view
    private PlayerMovementController movementScript;

    // Awake is called when loading an instance of a script component. Mainly used for initializing and instantiating objects
    void Awake()
    {
        // Create a copy of player stats that will be edited on runtime and be referenced against
        runtimeStats = Instantiate(playerStats); 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        movementScript = GetComponent<PlayerMovementController>();
        isMovementEnabled = true;
        movementScript.enabled = isMovementEnabled;
    }

    // Add events to be observed when active
    private void OnEnable()
    {

  
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {

    }

    // Method enables and disables movement script when called
    public void ToggleMovement()
    {
        isMovementEnabled = !isMovementEnabled;
        movementScript.enabled = isMovementEnabled;

        if (!movementScript.enabled)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }
    }
}
