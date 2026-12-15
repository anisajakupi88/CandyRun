using UnityEngine;

// Makes a cotton-candy cloud drift slowly sideways across the sky and bob gently.
// When it has drifted too far, it wraps around to the other side.
public class CloudDrift : MonoBehaviour
{
    [SerializeField] float driftSpeed = 1.5f;   // metres per second, sideways
    [SerializeField] float driftRange = 40f;    // wraps between -range and +range
    [SerializeField] float bobHeight = 0.5f;    // metres up and down
    [SerializeField] float bobSpeed = 0.5f;

    Vector3 start;     // starting local position
    float drifted;     // how far it has drifted so far
    float phase;       // random, so clouds don't bob in sync

    void Start()
    {
        start = transform.localPosition;
        phase = Random.value * 10f;
        driftSpeed *= Random.Range(0.6f, 1.4f);   // each cloud a slightly different speed
    }

    void Update()
    {
        // Move with deltaTime: distance = speed * time since the last frame,
        // so the cloud moves at the same speed at any frame rate.
        drifted += driftSpeed * Time.deltaTime;

        // Mathf.Repeat wraps the value into 0..2*range, then we shift it to -range..+range.
        float x = Mathf.Repeat(start.x + driftRange + drifted, driftRange * 2f) - driftRange;
        float y = start.y + Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
        transform.localPosition = new Vector3(x, y, start.z);
    }
}
