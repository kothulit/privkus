using UnityEngine;

public enum StageAction
{
    PickUp,
    Place
}

[System.Serializable]
public class Stage
{
    public StageAction action;
    public Interactable[] items;
    public PlacePoint[] points;
}

public class StageSequence : MonoBehaviour
{
    [SerializeField] Interactable[] managedItems;
    [SerializeField] PlacePoint[] managedPoints;
    [SerializeField] Stage[] stages;

    int index;

    void Start()
    {
        Apply();
    }

    public void NotifyPickedUp(CarriableItem item)
    {
        if (!IsCurrent(StageAction.PickUp))
            return;

        var interactable = item.GetComponent<Interactable>();
        if (!Listed(stages[index].items, interactable))
            return;

        Advance();
    }

    public void NotifyPlaced(PlacePoint point)
    {
        if (!IsCurrent(StageAction.Place))
            return;

        if (!Listed(stages[index].points, point))
            return;

        Advance();
    }

    bool IsCurrent(StageAction action)
    {
        return index < stages.Length && stages[index].action == action;
    }

    static bool Listed<T>(T[] list, T value) where T : Object
    {
        if (list == null)
            return false;

        foreach (var entry in list)
        {
            if (entry == value)
                return true;
        }

        return false;
    }

    void Advance()
    {
        index++;
        Apply();
    }

    void Apply()
    {
        var current = index < stages.Length ? stages[index] : null;

        foreach (var item in managedItems)
        {
            if (item != null)
                item.SetAvailable(current != null && Listed(current.items, item));
        }

        foreach (var point in managedPoints)
        {
            if (point != null)
                point.SetAllowed(current != null && Listed(current.points, point));
        }
    }
}
