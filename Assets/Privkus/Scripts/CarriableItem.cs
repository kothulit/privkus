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

        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(true);
        foreach (var collider in colliders)
            collider.enabled = false;
        transform.SetParent(holdPoint, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void PlaceAt(Transform anchor, PlacePoint point)
    {
        seat = point;
        Interactable interactable = GetComponent<Interactable>();
        if (interactable != null)
            interactable.SetCarried(false);
        foreach (var collider in colliders)
            collider.enabled = true;
        transform.SetParent(anchor, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}
        