using UnityEngine;

// A flowing chocolate river: makes its own wavy chocolate texture in code (procedural texture)
// and scrolls the texture coordinates over time (animated UVs).
// Sits on the river plane inside the TrackChunk prefab.
[RequireComponent(typeof(MeshRenderer))]
public class ChocolateRiver : MonoBehaviour
{
    [Header("Texture")]
    [SerializeField] int size = 256;
    [SerializeField] Color darkChocolate = new Color(0.22f, 0.10f, 0.05f);
    [SerializeField] Color milkChocolate = new Color(0.50f, 0.28f, 0.14f);
    [SerializeField] Vector2 tiling = new Vector2(1f, 5f);   // Y must be a whole number for seamless chunks

    [Header("Flow (animated UVs)")]
    [SerializeField] float flowSpeed = 0.15f;   // UV units per second (use a negative value to reverse)
    [SerializeField] float wobble = 0.03f;      // small sideways sway

    Material mat;

    void Start()
    {
        mat = GetComponent<MeshRenderer>().material;   // this river's own copy of the material
        mat.SetTexture("_BaseMap", Generate());
        mat.SetTextureScale("_BaseMap", tiling);
    }

    void Update()
    {
        // Animated UVs: the texture offset changes every frame, so the waves slide along the river.
        // It is based on Time.time (not a running total), so every chunk gets the SAME offset
        // and the waves line up where two chunks meet.
        Vector2 offset = new Vector2(Mathf.Sin(Time.time * 0.7f) * wobble, Time.time * flowSpeed);
        mat.SetTextureOffset("_BaseMap", offset);
    }

    // Wavy bands of dark and milk chocolate. All waves repeat a whole number of times
    // across the texture, so it tiles without seams.
    Texture2D Generate()
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 4;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = (float)x / size;
            float v = (float)y / size;
            // 4 bands along the river, bent sideways by a second sine wave.
            float wave = Mathf.Sin((v * 4f + 0.15f * Mathf.Sin(u * Mathf.PI * 4f)) * Mathf.PI * 2f);
            float t = wave * 0.5f + 0.5f;                 // -1..1 -> 0..1
            pixels[y * size + x] = Color.Lerp(darkChocolate, milkChocolate, t * t);
        }
        tex.SetPixels32(pixels);
        tex.Apply(true);   // upload and build mipmaps
        return tex;
    }
}
