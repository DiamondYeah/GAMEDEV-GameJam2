using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Pickable))]
public class Flashlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light spotLight;
    [SerializeField] private Camera playerCamera;

    [Header("Stun")]
    [SerializeField] private float stunDuration = 3f;
    [SerializeField] private float stunRange = 15f;
    [SerializeField] private LayerMask raycastMask = ~0;

    private Pickable pickable;

    private void Awake()
    {
        pickable = GetComponent<Pickable>();

        if (spotLight == null)
            spotLight = GetComponentInChildren<Light>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        SetLight(false); // starts off
    }

    private void Update()
    {
        // Only works while the player is holding it.
        if (!pickable.IsHeld)
        {
            SetLight(false);
            return;
        }

        if (Mouse.current == null) return;

        // Light is on only while left click is held; the stun fires on the initial click.
        SetLight(Mouse.current.rightButton.isPressed);

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            TryStun();
            EventManager.RaiseUsedPickableItem();
            Destroy(gameObject);
        }
    }

    private void SetLight(bool on)
    {
        if (spotLight != null && spotLight.enabled != on)
            spotLight.enabled = on;
    }

    private void TryStun()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            Debug.LogWarning("Flashlight: no Player Camera assigned (or tag your camera MainCamera).", this);
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * stunRange, Color.yellow, 1f);

        if (Physics.Raycast(ray, out RaycastHit hit, stunRange, raycastMask, QueryTriggerInteraction.Ignore))
        {
            // Works even if the collider is on a child of the enemy.
            Stunnable target = hit.collider.GetComponentInParent<Stunnable>();
            if (target != null)
                target.Stun(stunDuration);
        }
    }
}