using UnityEngine;
using UnityEngine.InputSystem;

public class PickUpScript : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionProperty pickUpAction;

    [Header("References")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPos;

    [Header("Item Pickup")]
    [SerializeField] private float pickUpRange = 3f;
    [SerializeField] private LayerMask raycastMask = ~0;

    [Header("Debug")]
    [SerializeField] private bool debugLogs = true;

    private Pickable heldObj;

    private void OnEnable()
    {
        pickUpAction.action?.Enable();

        if (debugLogs)
        {
            if (pickUpAction.action == null) Debug.LogWarning("PickUpScript: Pick Up Action is not assigned.", this);
            if (playerCamera == null) Debug.LogWarning("PickUpScript: Player Camera is not assigned.", this);
            if (holdPos == null) Debug.LogWarning("PickUpScript: Hold Pos is not assigned.", this);
        }
    }

    private void OnDisable()
    {
        pickUpAction.action?.Disable();
    }

    private void Update()
    {
        if (heldObj == null)
        {
            if (pickUpAction.action != null && pickUpAction.action.WasPressedThisFrame())
                TryPickUp();
        }
    }

    private void TryPickUp()
    {
        if (playerCamera == null || holdPos == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * pickUpRange, Color.green, 1f);

        if (!Physics.Raycast(ray, out RaycastHit hit, pickUpRange, raycastMask, QueryTriggerInteraction.Ignore))
        {
            if (debugLogs) Debug.Log($"PickUp: ray hit nothing within {pickUpRange}m (check range, layer mask, and that the item has a non-trigger collider).");
            return;
        }

        // GetComponentInParent also finds Pickable when the collider is on a child object.
        Pickable pickable = hit.collider.GetComponentInParent<Pickable>();

        if (pickable == null)
        {
            if (debugLogs) Debug.Log($"PickUp: ray hit '{hit.collider.name}' but no Pickable on it or its parents.");
            return;
        }

        if (debugLogs) Debug.Log($"PickUp: picked up '{pickable.name}'.");
        inventory.AddItemToInventory(pickable);
    }
}