using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float distance = 2.0f;

    InputAction interact;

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
    }

    private void Update()
    {
        if (!interact.WasPressedThisFrame())
        {
            return;
        }

        var ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (!Physics.Raycast(ray, out var hit, distance))
        {
            return;
        }

        var interactable = hit.collider.GetComponentInParent<Interactable>();
        if (interactable != null)
        {
            interactable.Interact();
        }
    }
}
