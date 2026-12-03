
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInput inputActions;

    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody rb;

    private void Awake()
    {
        inputActions = new PlayerInput();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Movement.performed += OnMove;
        inputActions.Player.Movement.canceled += OnMove;
    }

    private void OnDisable()
    {
        inputActions.Player.Movement.performed -= OnMove;
        inputActions.Player.Movement.canceled -= OnMove;

        inputActions.Player.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    // private void Update()
    // {
    //     Vector3 movement = new Vector3(
    //         moveInput.x,
    //         0f,
    //         moveInput.y
    //     );

    //     transform.position += movement.normalized
    //                         * moveSpeed
    //                         * Time.deltaTime;
    // }

    void FixedUpdate()
    {
        Vector3 movement = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f);
        Vector3 desiredVelocity = movement * moveSpeed;
        rb.linearVelocity = new Vector3(
            desiredVelocity.x,
            rb.linearVelocity.y,
            desiredVelocity.z
        );
        // rb.MovePosition(rb.position + movement * moveSpeed * Time.deltaTime);
    }
}
