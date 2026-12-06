using UnityEngine;

public enum ItemVariant
{
    Standard,
    Alternative
}

public class CarriableItem : MonoBehaviour
{
    [SerializeField] ItemVariant variant;

    Collider[] colliders;
    PlacePoint seat;

    public ItemVariant Variant => variant;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>();
    }

    public void PickUp(Transform holdPoint)
    {
        if (seat != null)
        {
            seat.Release(this);
            seat = null;
        }

        Settle();
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(true);
        foreach (var collider in ActiveColliders())
            collider.enabled = false;
        transform.SetParent(holdPoint, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        seat = null;
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(false);

        foreach (var collider in ActiveColliders())
            collider.enabled = true;

        transform.SetParent(null, true);
        var body = GetComponent<Rigidbody>();
        if (body == null)
            body = gameObject.AddComponent<Rigidbody>();

        body.isKinematic = false;
        body.useGravity = true;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
    }

    public void PlaceAt(Transform anchor, PlacePoint point)
    {
        seat = point;
        Settle();
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(false);
        foreach (var collider in ActiveColliders())
            collider.enabled = true;
        transform.SetParent(anchor, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    void Settle()
    {
        var body = GetComponent<Rigidbody>();
        if (body == null)
            return;

        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            body.isKinematic = true;
        }

        body.useGravity = false;
    }

    Collider[] ActiveColliders()
    {
        if (colliders == null)
            colliders = GetComponentsInChildren<Collider>();
        return colliders;
    }
}
        