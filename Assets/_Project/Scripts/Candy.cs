using System.Collections;
using UnityEngine;

// A collectible candy: spins with a quaternion, bobs up and down,
// and is collected when the player touches it (trigger collision event).
// When collected it plays a short keyframe "pop" animation and a particle burst.
public class Candy : MonoBehaviour
{
    [SerializeField] int points = 10;          // score for collecting it
    [SerializeField] float spinSpeed = 180f;   // degrees per second
    [SerializeField] float bobHeight = 0.25f;  // metres up and down
    [SerializeField] float bobSpeed = 2f;      // how fast it bobs

    [Header("Collect effect")]
    [SerializeField] float popDuration = 0.3f;         // seconds
    [SerializeField] float popRise = 0.8f;             // metres it floats up while popping
    // Keyframes: time 0 -> scale 1, time 0.3 -> scale 1.6 (grow), time 1 -> scale 0 (vanish).
    // Flat tangents (the two zeros) make every key ease in and ease out.
    [SerializeField] AnimationCurve popScale = new AnimationCurve(
        new Keyframe(0f,   1f,   0f, 0f),
        new Keyframe(0.3f, 1.6f, 0f, 0f),
        new Keyframe(1f,   0f,   0f, 0f));
    [SerializeField] ParticleSystem burstPrefab;       // optional particle burst

    Vector3 startLocalPos;
    Vector3 startScale;
    float phase;                               // random offset so candies don't bob in sync
    bool collected;

    void Start()
    {
        startLocalPos = transform.localPosition;
        startScale = transform.localScale;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        // Quaternion rotation: build a small rotation for this frame
        // (angle = speed * deltaTime) and multiply it onto the current rotation.
        Quaternion step = Quaternion.AngleAxis(spinSpeed * Time.deltaTime, Vector3.up);
        transform.localRotation = step * transform.localRotation;

        if (collected) return;   // the pop animation controls position now

        // Bob: a sine wave slows down smoothly at the top and bottom.
        float y = Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
        transform.localPosition = startLocalPos + Vector3.up * y;
    }

    // Collision event: physics calls this when another collider enters our trigger.
    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;   // only the player, only once
        collected = true;
        GetComponent<Collider>().enabled = false;               // can't be collected twice

        ScoreManager.Instance.AddPoints(points);
        if (AudioManager.Instance != null)
        {
            if (points > 10) AudioManager.Instance.PlayBonus();   // hologram bonus candy
            else AudioManager.Instance.PlayPickup();
        }
        if (burstPrefab != null)
            Instantiate(burstPrefab, transform.position, Quaternion.identity);
        StartCoroutine(Pop());
    }

    // Plays the keyframed scale curve over popDuration seconds, then hides the candy.
    IEnumerator Pop()
    {
        Vector3 from = transform.localPosition;
        for (float t = 0f; t < 1f; t += Time.deltaTime / popDuration)
        {
            transform.localScale = startScale * popScale.Evaluate(t);   // sample the keyframes
            transform.localPosition = from + Vector3.up * (popRise * t);
            yield return null;                                          // wait one frame
        }
        gameObject.SetActive(false);   // hide instead of Destroy (cheaper)
    }
}