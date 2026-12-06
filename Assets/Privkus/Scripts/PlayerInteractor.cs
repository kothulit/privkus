using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float distance = 2.0f;
    [SerializeField] private Transform holdPoint;
    [SerializeField] StageSequence stages;

    CarriableItem held;
    InputAction interact;
    Interactable current;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Player/Interact", true);
    }

    private void OnEnable()
    {
        interact.Enable();
    }

    private void OnDisable()
    {
        interact.Disable();
        SetCurrent(null);
    }
    private void Update()
    {
        UpdateHighlight();
        if (!interact.WasPressedThisFrame())
            return;

        if (held != null && !AimingAtPlacePoint())
        {
            DropHeld();
            return;
        }

        if (current != null)
            TryInteract(current);
    }

    void UpdateHighlight()
    {
        Interactable found = null;
        var ray = new Ray(cameraTransform.position, cameraTransform.forward);
        var hits = Physics.RaycastAll(ray, distance);
        var closest = float.PositiveInfinity;
        var hasHit = false;
        RaycastHit chosen = default;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform))
                continue;
            if (hit.distance >= closest)
                continue;

            closest = hit.distance;
            chosen = hit;
            hasHit = true;
        }

        if (hasHit)
            found = chosen.collider.GetComponentInParent<Interactable>();
        if (found != null && !CanFocus(found))
            found = null;
        SetCurrent(found);
    }

    void SetCurrent(Interactable next)
    {
        if (current == next)
            return;
        if (current != null)
            current.SetHighlighted(false);
        current = next;
        if (current != null)
            current.SetHighlighted(true);
    }
    void TryInteract(Interactable target)
    {
        if (!target.Available)
            return;

        var point = target.GetComponent<PlacePoint>();
        if (held != null && point != null)
        {
            if (point.CanPlace)
            {
                var appliance = point.GetComponent<Appliance>();
                if (appliance != null && !appliance.CanAccept(held))
                    return;

                var placed = held;
                point.Place(placed);
                held = null;
                if (stages != null)
                    stages.NotifyPlaced(point);
                NotifyOrderAction();
                if (point.Kind == PlaceKind.Tray)
                    NotifyTrayPlaced(placed);
                else if (appliance != null)
                {
                    appliance.Load(placed);
                    NotifyLoaded(appliance, point, placed);
                }
                ArmFillingPoint();
            }
            return;
        }

        if (held == null && point != null)
        {
            var appliance = point.GetComponent<Appliance>();
            if (appliance != null && appliance.CanTake)
            {
                var taken = appliance.Take();
                taken.PickUp(holdPoint);
                held = taken;
                if (stages != null)
                    stages.NotifyPickedUp(taken);
                NotifyOrderAction();
                ArmFillingPoint();
            }
            else if (appliance != null && appliance.CanStart)
            {
                appliance.StartCooking();
                NotifyOrderAction();
            }
            return;
        }

        var item = target.GetComponent<CarriableItem>();
        if (item != null)
        {
            if (held != null)
                return;
            item.PickUp(holdPoint);
            held = item;
            foreach (var appliance in FindObjectsByType<Appliance>(FindObjectsSortMode.None))
                appliance.NotifyTaken(item);
            if (stages != null)
                stages.NotifyPickedUp(item);
            NotifyOrderAction();
            ArmFillingPoint();
            return;
        }

        if (point != null)
            return;

        target.Interact();
    }

    void DropHeld()
    {
        var item = held;
        held = null;
        SetCurrent(null);
        item.Drop();
        ArmFillingPoint();
    }

    bool AimingAtPlacePoint()
    {
        if (current == null)
            return false;

        var point = current.GetComponent<PlacePoint>();
        return point != null && point.CanPlace;
    }

    void NotifyTrayPlaced(CarriableItem item)
    {
        var story = FindAnyObjectByType<StoryFlow>();
        if (story == null)
            return;

        if (item.name == "Bun" || item.name == "MoldyBun")
            story.CommitBunChoice();
        else if (item.name == "FrozenSausage" || item.name == "Finger")
            story.CommitFilling();
        else if (item.name == "Ketchup" || item.name == "Glue")
            story.CommitDarkSauce();
        else if (item.name == "Mustard" || item.name == "Toothpaste")
            story.CommitLightSauce();
        else if (item.name == "FrozenPotato" || item.name == "Maggots")
            story.CommitGarnish();
    }

    void NotifyLoaded(Appliance appliance, PlacePoint point, CarriableItem item)
    {
        var story = FindAnyObjectByType<StoryFlow>();
        if (story == null)
            return;

        if (story.IsOil(item.name))
            point.Release(item);
        story.NotifyLoaded(appliance.ApplianceKind, item);
    }

    void ArmFillingPoint()
    {
        var story = FindAnyObjectByType<StoryFlow>();
        if (story != null)
            story.ArmFillingPoint(held != null ? held.name : null);
    }

    void NotifyOrderAction()
    {
        var story = FindAnyObjectByType<StoryFlow>();
        if (story != null)
            story.NotifyOrderAction();
    }

    bool CanFocus(Interactable candidate)
    {
        if (!candidate.Available)
            return false;

        var point = candidate.GetComponent<PlacePoint>();
        if (point == null)
            return true;

        var appliance = candidate.GetComponent<Appliance>();
        if (held == null)
            return appliance != null && (appliance.CanStart || appliance.CanTake);
        if (!point.CanPlace)
            return false;
        if (appliance != null)
            return appliance.CanAccept(held);
        return true;
    }
}
