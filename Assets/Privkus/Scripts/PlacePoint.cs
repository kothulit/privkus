using UnityEditor;
using UnityEngine;

public enum PlaceKind
{
    Tray,
    Microwave,
    Fryer,
    Table,
    Socket
}

public class PlacePoint : MonoBehaviour
{
    [SerializeField] Transform slot;
    [SerializeField] PlaceKind kind;
    [SerializeField] bool allowed;

    CarriableItem occupant;

    public PlaceKind Kind => kind;
    public bool CanPlace => allowed && occupant == null;

    public void SetAllowed(bool value)
    {
        allowed = value;
    }

    public void Place(CarriableItem item)
    {
        occupant = item;
        var anchor = slot != null ? slot : transform;
        item.PlaceAt(anchor, this);
    }

    public void Release(CarriableItem item)
    {
        if (occupant == item) occupant = null;
    }
}
