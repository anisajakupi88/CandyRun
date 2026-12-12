using UnityEngine;

// Generates the track texture in code (a procedural texture) and puts it on this chunk:
// pastel candy stripes, darker lines between the 3 lanes, and a border at both edges.
[RequireComponent(typeof(MeshRenderer))]
public class ProceduralTrackTexture : MonoBehaviour
{
    [Header("Pattern")]
    [SerializeField] int size = 256;                                    // size x size pixels
    [SerializeField] int stripePeriod = 64;                             // must divide size, so it tiles seamlessly
    [SerializeField] Color stripeA = new Color(1f, 0.80f, 0.88f);       // pastel pink
    [SerializeField] Color stripeB = new Color(1f, 0.97f, 0.92f);       // cream
    [SerializeField] Color lineColor = new Color(0.85f, 0.35f, 0.55f);  // lane lines and edges

    [Header("Material tiling / offset")]
    [SerializeField] Vector2 tiling = new Vector2(1f, 1f);   // how many times the image repeats
    [SerializeField] Vector2 offset = Vector2.zero;          // shifts the image

    [Header("Filtering (try changing these!)")]
    [SerializeField] FilterMode filterMode = FilterMode.Trilinear;
    [SerializeField, Range(0, 16)] int anisoLevel = 8;

    void Start()
    {
        Texture2D tex = Generate();

        // .material gives this chunk its own copy of TrackMat, so the asset itself is not changed.
        Material mat = GetComponent<MeshRenderer>().material;
        mat.SetTexture("_BaseMap", tex);                 // URP Lit's albedo slot
        mat.SetTextureScale("_BaseMap", tiling);         // = Tiling in the material Inspector
        mat.SetTextureOffset("_BaseMap", offset);        // = Offset in the material Inspector
    }

    Texture2D Generate()
    {
        // Last argument true = also create mipmaps (smaller copies used further away).
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;   // UVs above 1 repeat the image
        tex.filterMode = filterMode;             // Point / Bilinear / Trilinear
        tex.anisoLevel = anisoLevel;             // sharper at flat viewing angles

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            // Diagonal stripes: x + y is constant along a diagonal line.
            Color c = (x + y) % stripePeriod < stripePeriod / 2 ? stripeA : stripeB;

            // U = 0..1 across the track. Lane lines at 1/3 and 2/3, border at 0 and 1.
            float u = (x + 0.5f) / size;
            float d = Mathf.Min(Mathf.Abs(u - 1f / 3f), Mathf.Abs(u - 2f / 3f), u, 1f - u);
            if (d < 0.01f) c = lineColor;

            pixels[y * size + x] = c;
        }

        tex.SetPixels32(pixels);
        tex.Apply(true);   // upload to the GPU and build the mipmaps
        return tex;
    }
}