using UnityEngine;

// Detects a solid collision with an obstacle and ends the run.
// Sits on the Player root, next to the Rigidbody and PlayerController.
public class PlayerCrash : MonoBehaviour
{
    [SerializeField] PlayerController controller;   // turned off when we crash

    // Collision event: physics calls this when our collider hits a solid (non-trigger) collider.
    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Obstacle")) return;   // ignore the track etc.

        Debug.Log("Game Over! Hit " + collision.collider.name);
        controller.enabled = false;                                // stop running and steering
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;   // stop sliding
        // Part 9 replaces this with the Game Over screen.
    }
}
