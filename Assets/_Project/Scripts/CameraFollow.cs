using UnityEngine;

// Smoothly follows the player. LateUpdate runs after all movement for the frame,
// so the camera always sees where the player ended up this frame.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;                          // the Player
    [SerializeField] Vector3 offset = new Vector3(0f, 4f, -7f); // behind and above
    [SerializeField] float smoothing = 8f;                      // higher = snappier
    [SerializeField] float lookAhead = 6f;                      // aim a bit in front

    void LateUpdate()
    {
        Vector3 desired = target.position + offset;

        // Frame-rate independent smoothing: same feel at 30 fps and 144 fps.
        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        Vector3 pos = Vector3.Lerp(transform.position, desired, t);
        pos.z = desired.z;   // don't smooth forward motion, or the camera falls behind

        transform.position = pos;
        transform.LookAt(target.position + Vector3.forward * lookAhead);
    }
}