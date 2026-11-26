using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Pickable : MonoBehaviour
{
    private Rigidbody rb;
    private Collider[] colliders;

    public bool IsHeld { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public void OnPickedUp(Transform holdPos)
    {
        IsHeld = true;
        rb.isKinematic = true;
        foreach (var c in colliders) c.enabled = false; // avoid pushing the player
        transform.SetParent(holdPos);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void OnDropped()
    {
        IsHeld = false;
        transform.SetParent(null);
        foreach (var c in colliders) c.enabled = true;
        rb.isKinematic = false;
    }
}