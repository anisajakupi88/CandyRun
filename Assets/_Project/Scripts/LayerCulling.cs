using UnityEngine;

// Per-layer culling distances: small decoration on the "Decor" layer is not drawn
// beyond a shorter distance than everything else. Sits on the Main Camera.
[RequireComponent(typeof(Camera))]
public class LayerCulling : MonoBehaviour
{
    [SerializeField] string decorLayer = "Decor";
    [SerializeField] float decorDistance = 80f;   // metres

    void Start()
    {
        Camera cam = GetComponent<Camera>();

        // One distance per layer (32 layers). 0 means "use the camera's Far clip plane".
        float[] distances = new float[32];
        int layer = LayerMask.NameToLayer(decorLayer);
        if (layer >= 0) distances[layer] = decorDistance;

        cam.layerCullDistances = distances;
        cam.layerCullSpherical = true;   // measure the distance as a sphere around the camera
    }
}
