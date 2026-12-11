using UnityEngine;

// A big gumball that starts rolling toward the player when the player gets close.
// The rolling itself is real physics: we only give it a push, and friction with
// the track makes the sphere spin as it moves.
[RequireComponent(typeof(Rigidbody))]
public class Gumball : MonoBehaviour
{
    [SerializeField] float rollSpeed = 5f;          // metres per second toward the player
    [SerializeField] float triggerDistance = 35f;   // start rolling when the player is this close

    Rigidbody rb;
    Transform player;
    bool rolling;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate()
    {
        if (rolling || player == null) return;

        // Distance along the track between the gumball and the player.
        if (transform.position.z - player.position.z < triggerDistance)
        {
            rb.linearVelocity = Vector3.back * rollSpeed;   // push it toward the player (-Z)
            rolling = true;
        }
    }
}
