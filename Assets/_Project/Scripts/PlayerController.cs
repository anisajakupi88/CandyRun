using UnityEngine;
using UnityEngine.InputSystem;

// Runs forward, switches between 3 lanes, and jumps.
// Sits on the Player root (Rigidbody + CapsuleCollider). The mesh is a child.
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Input (drag actions from CandyControls)")]
    [SerializeField] InputActionReference moveLeft;
    [SerializeField] InputActionReference moveRight;
    [SerializeField] InputActionReference jump;

    [Header("Running")]
    [SerializeField] float runSpeed = 10f;             // units per second along +Z

    [Header("Lanes")]
    [SerializeField] float laneWidth = 2.5f;           // distance between lane centres
    [SerializeField] float laneSnap = 15f;             // how strongly we pull toward the lane
    [SerializeField] float maxSideSpeed = 15f;         // caps sideways speed

    [Header("Jump")]
    [SerializeField] float jumpHeight = 2f;            // peak height in world units
    [SerializeField] LayerMask groundMask;             // set to "Ground" only
    [SerializeField] float groundCheckDistance = 1.1f; // capsule half-height (1) + margin

    Rigidbody rb;
    int lane = 1;          // 0 = left, 1 = middle, 2 = right
    bool jumpRequested;    // set by input (frame time), used by physics (fixed time)

    void Awake() => rb = GetComponent<Rigidbody>();

    void OnEnable()
    {
        moveLeft.action.performed  += OnLeft;
        moveRight.action.performed += OnRight;
        jump.action.performed      += OnJump;
        moveLeft.action.Enable();      // actions do nothing until enabled
        moveRight.action.Enable();
        jump.action.Enable();
    }

    void OnDisable()
    {
        moveLeft.action.performed  -= OnLeft;   // always unsubscribe
        moveRight.action.performed -= OnRight;
        jump.action.performed      -= OnJump;
    }

    void OnLeft(InputAction.CallbackContext _)  => lane = Mathf.Max(lane - 1, 0);
    void OnRight(InputAction.CallbackContext _) => lane = Mathf.Min(lane + 1, 2);
    void OnJump(InputAction.CallbackContext _)  => jumpRequested = true;

    void FixedUpdate()
    {
        Vector3 v = rb.linearVelocity;

        // Forward: constant speed. Physics does position += v * fixedDeltaTime.
        v.z = runSpeed;

        // Sideways: speed proportional to the distance from the target lane,
        // so the player slows down smoothly as it arrives.
        float targetX = (lane - 1) * laneWidth;
        v.x = Mathf.Clamp((targetX - rb.position.x) * laneSnap, -maxSideSpeed, maxSideSpeed);

        // Jump: from energy, ½mv² = mgh  ->  v = √(2gh) reaches exactly jumpHeight.
        if (jumpRequested && v.y <= 0.1f && IsGrounded())
        {
            v.y = Mathf.Sqrt(2f * -Physics.gravity.y * jumpHeight);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
        }
        jumpRequested = false;

        rb.linearVelocity = v;
    }

    // Short ray straight down. Only the Ground layer counts.
    public bool IsGrounded() =>
        Physics.Raycast(rb.position, Vector3.down, groundCheckDistance, groundMask);

    void OnDrawGizmosSelected()   // draws the ground ray in the Scene view
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}