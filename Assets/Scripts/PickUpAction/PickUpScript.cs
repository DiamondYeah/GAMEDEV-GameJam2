using UnityEngine;
using UnityEngine.InputSystem;

public class PickUpScript : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionProperty pickUpAction;
    [SerializeField] private InputActionProperty dropAction;

    [Header("References")]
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
        dropAction.action?.Enable();

        if (debugLogs)
        {
            if (pickUpAction.action == null) Debug.LogWarning("PickUpScript: Pick Up Action is not assigned.", this);
            if (dropAction.action == null) Debug.LogWarning("PickUpScript: Drop Action is not assigned.", this);
            if (playerCamera == null) Debug.LogWarning("PickUpScript: Player Camera is not assigned.", this);
            if (holdPos == null) Debug.LogWarning("PickUpScript: Hold Pos is not assigned.", this);
        }
    }

    private void OnDisable()
    {
        pickUpAction.action?.Disable();
        dropAction.action?.Disable();
    }

    private void Update()
    {
        if (heldObj == null)
        {
            if (pickUpAction.action != null && pickUpAction.action.WasPressedThisFrame())
                TryPickUp();
        }
        else if (dropAction.action != null && dropAction.action.WasPressedThisFrame())
        {
            Drop();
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
        heldObj = pickable;
        heldObj.OnPickedUp(holdPos);
    }

    private void Drop()
    {
        if (debugLogs) Debug.Log($"PickUp: dropped '{heldObj.name}'.");
        heldObj.OnDropped();
        heldObj = null;
    }
}