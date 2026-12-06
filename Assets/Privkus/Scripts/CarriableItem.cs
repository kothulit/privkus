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
    Vector3 restScale;
    bool scaleStored;

    public ItemVariant Variant => variant;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>();
        RememberScale();
    }

    public void PickUp(Transform holdPoint)
    {
        if (seat != null)
        {
            seat.Release(this);
            seat = null;
        }

        RememberScale();
        ReleaseBody();
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(true);
        foreach (var collider in ActiveColliders())
            collider.enabled = false;
        Attach(holdPoint);
    }

    public void Drop()
    {
        seat = null;
        RememberScale();
        var worldPosition = transform.position;
        var worldRotation = transform.rotation;
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(false);

        foreach (var collider in ActiveColliders())
            collider.enabled = true;

        ReleaseBody();
        transform.SetParent(null, false);
        transform.SetPositionAndRotation(worldPosition, worldRotation);
        transform.localScale = restScale;

        var body = gameObject.AddComponent<Rigidbody>();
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
        RememberScale();
        ReleaseBody();
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(false);
        foreach (var collider in ActiveColliders())
            collider.enabled = true;
        Attach(anchor);
    }

    void Attach(Transform parent)
    {
        transform.SetParent(parent, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = restScale;
    }

    public void SetColliders(bool enabled)
    {
        foreach (var collider in ActiveColliders())
            collider.enabled = enabled;
    }

    void RememberScale()
    {
        if (scaleStored)
            return;

        restScale = transform.localScale;
        scaleStored = true;
    }

    void ReleaseBody()
    {
        var body = GetComponent<Rigidbody>();
        if (body == null)
            return;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        DestroyImmediate(body);
    }

    Collider[] ActiveColliders()
    {
        if (colliders == null)
            colliders = GetComponentsInChildren<Collider>();
        return colliders;
    }
}
        