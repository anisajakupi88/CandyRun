using UnityEngine;
using UnityEngine.InputSystem;

// Switches the camera between perspective and orthographic projection (key C).
// During the switch it blends smoothly between the two PROJECTION MATRICES.
// Sits on the Main Camera.
[RequireComponent(typeof(Camera))]
public class CameraModeSwitch : MonoBehaviour
{
    [SerializeField] InputActionReference switchAction;   // Player/SwitchCamera (C)
    [SerializeField] float orthoSize = 7f;                 // half of the visible height in orthographic mode
    [SerializeField] float blendTime = 0.6f;               // seconds for the transition

    Camera cam;
    bool toOrtho;    // which mode we are heading to
    float blend;     // 0 = perspective, 1 = orthographic

    void Awake()
    {
        cam = GetComponent<Camera>();
        toOrtho = cam.orthographic;
        blend = toOrtho ? 1f : 0f;
    }

    void OnEnable()
    {
        switchAction.action.performed += OnSwitch;
        switchAction.action.Enable();
    }

    void OnDisable() => switchAction.action.performed -= OnSwitch;

    void OnSwitch(InputAction.CallbackContext _) => toOrtho = !toOrtho;

    void LateUpdate()
    {
        float target = toOrtho ? 1f : 0f;
        if (Mathf.Approximately(blend, target)) return;   // already there

        // unscaledDeltaTime keeps the blend working even while the game is paused.
        blend = Mathf.MoveTowards(blend, target, Time.unscaledDeltaTime / blendTime);

        // At the ends, hand control back to Unity's normal camera modes.
        if (blend <= 0f)
        {
            cam.orthographic = false;
            cam.ResetProjectionMatrix();
            return;
        }
        if (blend >= 1f)
        {
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.ResetProjectionMatrix();
            return;
        }

        // In between: build both projection matrices and mix them.
        float t = Mathf.SmoothStep(0f, 1f, blend);   // ease in and out
        float aspect = cam.aspect;
        float near = cam.nearClipPlane, far = cam.farClipPlane;

        // Perspective: things further away get smaller (divide by depth).
        Matrix4x4 persp = Matrix4x4.Perspective(cam.fieldOfView, aspect, near, far);
        // Orthographic: a box; size does not change with distance.
        Matrix4x4 ortho = Matrix4x4.Ortho(-orthoSize * aspect, orthoSize * aspect,
                                          -orthoSize, orthoSize, near, far);

        cam.projectionMatrix = Lerp(persp, ortho, t);
    }

    // Mixes two matrices number by number.
    static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
    {
        Matrix4x4 m = new Matrix4x4();
        for (int i = 0; i < 16; i++) m[i] = Mathf.Lerp(a[i], b[i], t);
        return m;
    }
}
