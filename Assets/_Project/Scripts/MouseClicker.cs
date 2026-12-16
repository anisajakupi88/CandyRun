using UnityEngine;
using UnityEngine.InputSystem;

// Click on a rolling gumball to pop it.
// Shoots a ray from the camera through the mouse position (Physics.Raycast).
// Sits on the Main Camera.
[RequireComponent(typeof(Camera))]
public class MouseClicker : MonoBehaviour
{
    [SerializeField] float maxDistance = 100f;        // how far the ray reaches
    [SerializeField] LayerMask clickMask = ~0;        // which layers can be clicked (set: not Player)
    [SerializeField] ParticleSystem popEffect;        // burst shown where the gumball pops

    Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void Update()
    {
        // New Input System: was the left mouse button pressed this frame?
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        // Screen pixel -> ray in the world. This "un-projects" the point:
        // the inverse of the projection and view matrices.
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.yellow, 1f); // visible in Scene view

        // Ignore trigger colliders (candies), so only solid objects are hit.
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, clickMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.TryGetComponent(out Gumball gumball))
            {
                if (popEffect != null)
                    Instantiate(popEffect, hit.point, Quaternion.identity);
                gumball.gameObject.SetActive(false);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayPop();
                Debug.Log("Popped a gumball at " + hit.point);
            }
        }
    }
}
