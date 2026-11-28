using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] float moveSpeed = 3f;
    [SerializeField] float lookSensitivity = 0.1f;

    CharacterController body;
    InputAction move;
    InputAction look;
    float pitch;
    float verticalVelocity;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        var actions = InputSystem.actions;
        move = actions.FindAction("Player/Move", true);
        look = actions.FindAction("Player/Look", true);
    }

    void OnEnable()
    {
        move.Enable();
        look.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        look.Disable();
    }

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        var delta = look.ReadValue<Vector2>() * lookSensitivity;
        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        var input = move.ReadValue<Vector2>();
        if (input.sqrMagnitude > 1f)
            input.Normalize();
        var horizontal = (transform.right * input.x + transform.forward * input.y) * moveSpeed;
        if (body.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += -9.81f * Time.deltaTime;
        horizontal.y = verticalVelocity;
        body.Move(horizontal * Time.deltaTime);
    }
}
