using UnityEngine;

// A collectible candy: spins with a quaternion, bobs up and down,
// and is collected when the player touches it (trigger collision event).
public class Candy : MonoBehaviour
{
    [SerializeField] int points = 10;          // score for collecting it
    [SerializeField] float spinSpeed = 180f;   // degrees per second
    [SerializeField] float bobHeight = 0.25f;  // metres up and down
    [SerializeField] float bobSpeed = 2f;      // how fast it bobs

    Vector3 startLocalPos;
    float phase;                               // random offset so candies don't bob in sync

    void Start()
    {
        startLocalPos = transform.localPosition;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        // Quaternion rotation: build a small rotation for this frame
        // (angle = speed * deltaTime) and multiply it onto the current rotation.
        Quaternion step = Quaternion.AngleAxis(spinSpeed * Time.deltaTime, Vector3.up);
        transform.localRotation = step * transform.localRotation;

        // Bob: a sine wave slows down smoothly at the top and bottom.
        float y = Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
        transform.localPosition = startLocalPos + Vector3.up * y;
    }

    // Collision event: physics calls this when another collider enters our trigger.
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;   // ignore everything except the player
        ScoreManager.Instance.AddPoints(points);
        gameObject.SetActive(false);               // hide instead of Destroy (cheaper)
    }
}
