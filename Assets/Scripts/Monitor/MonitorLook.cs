using UnityEngine;

public class MonitorLook : MonoBehaviour
{
    [Header("Monitor Positions")]
    [SerializeField]
    [Tooltip("Contains transform of monitor when not focused")]
    private Transform monitorNonFocusTransform;
    [SerializeField]
    [Tooltip("Contains transform of monitor when focused")]
    private Transform monitorFocusTransform;

    [Space(14)]

    [Header("Monitor Look Settings")]
    [SerializeField]
    [Tooltip("Determines how fast monitor moves towards monitorPos")]
    private float posSpeed = 20f;
    [Tooltip("Determines how fast monitor moves towards monitorPos")]
    private float rotSpeed = 20f;

    // Stores where the monitor transform should be relative to player
    private Transform monitorTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HandleFocusChange(false); // Start at non-focused position
    }

    // Add events to be observed when active
    private void OnEnable()
    {
        EventManager.SwitchedFocusMode += HandleFocusChange;
    }

    // Disable events when disabled or destroyed as common pracitce for events
    private void OnDisable()
    {
        EventManager.SwitchedFocusMode += HandleFocusChange;
    }

    // Method changes position of monitor relative to player depending on whether isFocused bool is true or not
    private void HandleFocusChange(bool isFocused)
    {
        monitorTransform = isFocused ? monitorFocusTransform : monitorNonFocusTransform;
    }

    // Type of Update that is called after Update(), used for monitor movement
    private void LateUpdate()
    {
        // Use Lerp and Slerp to smoothly transition position and rotation towards monitorTransform
        transform.position = Vector3.Lerp(transform.position, monitorTransform.position, posSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Slerp(transform.rotation, monitorTransform.rotation, rotSpeed * Time.deltaTime); 
    }
}
