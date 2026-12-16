using UnityEngine;

// Detects a solid collision with an obstacle and ends the run.
// Sits on the Player root, next to the Rigidbody and PlayerController.
public class PlayerCrash : MonoBehaviour
{
    [SerializeField] PlayerController controller;   // turned off when we crash
    [SerializeField] Animator animator;             // plays the "Die" animation
    [SerializeField] GameManager gameManager;       // shows the Game Over screen
    [SerializeField] float gameOverDelay = 1.5f;    // seconds, so the fall animation can play

    bool crashed;

    // Collision event: physics calls this when our collider hits a solid (non-trigger) collider.
    void OnCollisionEnter(Collision collision)
    {
        if (crashed || !collision.collider.CompareTag("Obstacle")) return;   // only once, only obstacles
        crashed = true;

        controller.enabled = false;                                // stop running and steering
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;   // stop sliding
        if (animator != null) animator.SetTrigger("Die");          // fall-over animation
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCrash();

        Invoke(nameof(ShowGameOver), gameOverDelay);               // wait, then show the screen
    }

    void ShowGameOver() => gameManager.GameOver();
}