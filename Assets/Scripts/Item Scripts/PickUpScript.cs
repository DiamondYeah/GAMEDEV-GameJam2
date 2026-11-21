using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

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

    private Pickable heldObj;

    // Update is called once per frame
    void Update()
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

    private void OnEnable()
    {
        pickUpAction.action?.Enable();
        dropAction.action?.Enable();
    }

    private void OnDisable()
    {
        pickUpAction.action?.Disable();
        dropAction.action?.Disable();
    }

    private void TryPickUp()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickUpRange, raycastMask, QueryTriggerInteraction.Ignore)
            && hit.collider.TryGetComponent(out Pickable pickable))
        {
            heldObj = pickable;
            heldObj.OnPickedUp(holdPos);
        }
    }

    private void Drop()
    {
        heldObj.OnDropped();
        heldObj = null;
    }

}
