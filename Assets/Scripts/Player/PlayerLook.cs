using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Look Sensitivity Settings")]
    [SerializeField]
    [Tooltip("Determines how sensitive first POV Camera controls for looking")]
    private float lookSensitivty;

    private Vector2 mouseInput;
    public float pitch { get; private set; }
    public float yaw { get; private set; }

    private bool isFocused = false;

    private void Start()
    {
        yaw = transform.eulerAngles.y;
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.SwitchedFocusMode += HandleFocusChange;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.SwitchedFocusMode -= HandleFocusChange;
    }

    // Method changes position of monitor relative to player depending on whether isFocused bool is true or not
    private void HandleFocusChange(bool isFocused)
    {
        this.isFocused = isFocused;
    }

    // Update is called once per frame
    private void Update()
    {
        if (isFocused || Time.timeScale == 0f)
        {
            return;
        }
        if (Mouse.current == null)
        {
            return;
        }

        mouseInput = Mouse.current.delta.ReadValue(); // Gets mouse's current values

        // Get the pitch (clamped) and yaw
        pitch -= mouseInput.y * lookSensitivty;
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        yaw += mouseInput.x * lookSensitivty;
    }

    // Called by InputAction when input is performed. Gets the values of the input for moving mouse
    public void OnMouseMove(InputAction.CallbackContext context)
    {
        mouseInput = context.ReadValue<Vector2>();
    }
}
