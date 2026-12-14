using UnityEngine;

// Feeds the player's movement into the Animator on the girl model:
//  - sideways speed  -> "Side" float   (drives the run Blend Tree: left strafe / run / right strafe)
//  - on the ground?  -> "Grounded" bool (switches between running and jumping)
// Sits on the Player root, next to PlayerController.
[RequireComponent(typeof(Rigidbody))]
public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;            // the Animator on the girl model
    [SerializeField] PlayerController controller;  // used for the ground check
    [SerializeField] float maxSideSpeed = 15f;     // same value as in PlayerController
    [SerializeField] float sideDamping = 0.1f;     // seconds; smooths the blend

    // Hashing the parameter names once is faster than using strings every frame.
    readonly int sideHash = Animator.StringToHash("Side");
    readonly int groundedHash = Animator.StringToHash("Grounded");

    Rigidbody rb;

    void Awake() => rb = GetComponent<Rigidbody>();

    void Update()
    {
        // -1 = moving left at full speed, 0 = straight, +1 = moving right at full speed.
        float side = Mathf.Clamp(rb.linearVelocity.x / maxSideSpeed, -1f, 1f);

        // The damped version eases the parameter toward the new value over sideDamping seconds.
        animator.SetFloat(sideHash, side, sideDamping, Time.deltaTime);
        animator.SetBool(groundedHash, controller.IsGrounded());
    }
}
