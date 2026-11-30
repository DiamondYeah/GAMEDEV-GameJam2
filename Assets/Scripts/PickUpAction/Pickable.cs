using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pickable : MonoBehaviour
{
    [Header("Pickable Item Stats")]
    [SerializeField]
    [Tooltip("Item stats of pickable object")]
    private ItemStats itemStats;


    [Header("Pickable Transform")]
    [SerializeField]
    [Tooltip("Position offset when held by player")]
    private Vector3 positionOffset;
    [SerializeField]
    [Tooltip("Rotation offset when held by player")]
    private Vector3 rotationOffset;

    private Rigidbody rb;
    private Collider[] colliders;

    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public ItemStats GetItemStats()
    {
        return itemStats;
    }

    // Method equips/unequips item when called by making gameObject active/disabled based on passed boolean
    public void SetEquipped(bool isEquipped)
    {
        IsHeld = isEquipped;
        gameObject.SetActive(isEquipped);
    }

    public void OnPickedUp(Transform holdPos)
    {

        rb.isKinematic = true;
        foreach (var c in colliders) c.enabled = false; // avoid pushing the player
        transform.SetParent(holdPos);
        transform.localPosition = positionOffset;
        transform.localRotation = Quaternion.Euler(rotationOffset);
    }

    public void OnDropped()
    {


        IsHeld = false;
        gameObject.SetActive(true);

        transform.SetParent(null);
        foreach (var c in colliders) c.enabled = true;
        rb.isKinematic = false;
    }

    public void UseItem()
    {
        // Call event manager to play audio before removing
        EventManager.RaiseUsedPickableItem(itemStats.audioClip);

        EventManager.RaiseConsumedItem();
        Destroy(gameObject);
    }
}