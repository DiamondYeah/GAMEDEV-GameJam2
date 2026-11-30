using UnityEngine;

public class PlayerPositionUIDisplay : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The player icon that gets displaced (Player Mask Icon)")]
    private Transform playerIcon;
    private Vector3 baseLocalPosition;
    private Renderer iconRenderer;

    private void Awake()
    {
        // Store the base local position of the enemy icon for later use
        baseLocalPosition = playerIcon.localPosition;
        iconRenderer = playerIcon.GetComponent<Renderer>();
    }

    // Method applies the false offset to the enemy icon's position if the system is broken, otherwise it resets to the base position
    private void LateUpdate()
    {
        if (MonitorErrorManager.Instance == null) return;

        SystemState state = MonitorErrorManager.Instance.GetState(MonitorSystem.PlayerPosition);
        PlayerPositionError error = state.isBroken ? state.error as PlayerPositionError : null;

        // No error: restore normal position and visibility
        if (error == null)
        {
            playerIcon.localPosition = baseLocalPosition;
            iconRenderer.enabled = true;
            return;
        }

        // Apply offset based on severity of error
        switch (error.severity)
        {
            case 1:
                ApplyOffset(state);
                iconRenderer.enabled = true;
                break;

            default:
                iconRenderer.enabled = false;
                break;
        }
    }

    // Method applies the false offset to the enemy icon's position
    private void ApplyOffset(SystemState state)
    {
        Vector3 worldOffset = new Vector3(state.falseOffset.x, 0f, state.falseOffset.y);
        playerIcon.localPosition = baseLocalPosition + playerIcon.parent.InverseTransformVector(worldOffset);
    }
}
