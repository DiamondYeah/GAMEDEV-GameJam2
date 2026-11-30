using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementController : MonoBehaviour
{
    private PlayerController controller;
    private PlayerLook playerLook;
    private Rigidbody rb;

    private PlayerStats defaultStats;
    private PlayerStats stats;

    // x and z movement values in Vector2 for horizontal movement and current speed
    public float xMovement { get; private set; }
    public float zMovement { get; private set; }

    // Values for sprinting
    private bool isSprinting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Prevents rigidbody from rotating when moving
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<PlayerController>();
        playerLook = GetComponent<PlayerLook>();

        // Create copies of stats
        stats = controller.runtimeStats;
        defaultStats = Instantiate(stats);

        rb.freezeRotation = true;
    }

    // Add events to be observed when active
    private void OnEnable()
    {

    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Call functions that determine player speed, and whether they crouched or not
        AdjustPlayerSpeed();
        UpdateSprintStamina();
    }

    // Type of Update that is called at regular, fixed intervals for physics updates
    void FixedUpdate()
    {

        // Call function that determine horizontal movement
        MovePlayer();


    }

    // Method adds force to add horizontal directions for player movement.
    private void MovePlayer()
    {
        // Get the yaw rotation and raw player input to find the direction the player should move
        Quaternion yawRotation = Quaternion.Euler(0f, playerLook.yaw, 0f);
        Vector3 moveInput = new Vector3(xMovement, 0f, zMovement);
        Vector3 directionToMove = (yawRotation * moveInput).normalized; // Find the normalized direction of player to move

        // Add force or not if player is performing input
        if (directionToMove.magnitude > 0f)
        {
            rb.linearVelocity = new Vector3(directionToMove.x * stats.currentSpeed + stats.movementSpeedMultiplier,
                                            rb.linearVelocity.y,
                                            directionToMove.z * stats.currentSpeed + stats.movementSpeedMultiplier); // Set linear velocity directly to avoid acceleration
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f); // If no input, keep player still by setting linear velocity to 0
        }

        // Check linear velocity magnitude if it has exceeded the maxVelocity, if so, clamp it so that player doesn't continously get faster
        Vector3 rbVeloctiy = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (rbVeloctiy.magnitude >= stats.maxVelocity)
        {
            Vector3 clampedVelocty = rbVeloctiy.normalized * stats.maxVelocity;
            rb.linearVelocity = new Vector3(clampedVelocty.x, rb.linearVelocity.y, clampedVelocty.z); // Update linear velocity to clamped version
        }
    }

    // Method adds force to add horizontal directions for player movement.
    private void AdjustPlayerSpeed()
    {
        // Return sprint/crouch speed multipler if player is sprinting or crouching, else reuturn base speed
        if(isSprinting && stats.sprintSpeedStamina > 0f) // Also check current stamina
        {
            stats.currentSpeed = stats.sprintSpeedMultiplier;
        }
        else
        {
            stats.currentSpeed = stats.baseSpeedMultipler;
        }
    }

    // Method updates stamina based on whether player is sprinting or not. Also updates UI
    private void UpdateSprintStamina()
    {
        if (isSprinting)
        {
            stats.sprintSpeedStamina = Mathf.Max(0f, stats.sprintSpeedStamina - stats.sprintStaminaDrain * Time.deltaTime);
        }
        else
        {
            stats.sprintSpeedStamina = Mathf.Min(defaultStats.sprintSpeedStamina, stats.sprintSpeedStamina + stats.sprintStaminaGain * Time.deltaTime);
        }

        
    }

    // Method adds force that goes up to make the player jump. Also works when player is grounded


    // Called by InputAction when input is performed. Gets the values of the input for horizontal movement
    public void OnMove(InputValue value)
    {
        Vector2 movementVector = value.Get<Vector2>();

        xMovement = movementVector.x;
        zMovement = movementVector.y;
    }

    // Called by InputAction when input is performed. Gets the values of the input for sprinting if player is grounded
    public void OnSprint(InputValue value)
    {
        isSprinting = value.isPressed && stats.sprintSpeedStamina > 0f;
    }
}
