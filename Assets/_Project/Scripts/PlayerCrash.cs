using UnityEngine;

// Detects a solid collision with an obstacle and ends the run.
// Sits on the Player root, next to the Rigidbody and PlayerController.
public class PlayerCrash : MonoBehaviour
{
    [SerializeField] PlayerController controller;   // turned off when we crash
    [SerializeField] Animator animator;             // optional: plays the "Die" animation

    // Collision event: physics calls this when our collider hits a solid (non-trigger) collider.
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Obstacle")) return;   // ignore the track etc.
        if (!controller.enabled) return;                           // already crashed

        Debug.Log("Game Over! Hit " + collision.collider.name);
        controller.enabled = false;                                // stop running and steering
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;   // stop sliding
        if (animator != null) animator.SetTrigger("Die");          // fall-over animation
        // Part 9 replaces the log with the Game Over screen.
    }
}
