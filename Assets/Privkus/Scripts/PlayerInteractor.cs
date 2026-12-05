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
        if (interact.WasPressedThisFrame() && current != null)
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

        var item = target.GetComponent<CarriableItem>();
        if (item != null)
        {
            if (held != null)
                return;
            item.PickUp(holdPoint);
            held = item;
            if (stages != null)
                stages.NotifyPickedUp(item);
            NotifyOrderAction();
            return;
        }
        var point = target.GetComponent<PlacePoint>();
        if (point != null)
        {
            if (held != null && point.CanPlace)
            {
                point.Place(held);
                held = null;
                if (stages != null)
                    stages.NotifyPlaced(point);
                NotifyOrderAction();
            }
            return;
        }
        target.Interact();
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
        return held != null && point.CanPlace;
    }
}
