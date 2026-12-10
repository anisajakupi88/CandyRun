using UnityEngine;

// Builds one flat piece of track from code: vertices, triangles, normals and UVs.
// The same mesh is used for drawing (MeshFilter) and for physics (MeshCollider).
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class TrackChunk : MonoBehaviour
{
    [SerializeField] float width = 7.5f;       // 3 lanes x 2.5 m
    [SerializeField] float length = 50f;       // along +Z
    [SerializeField] int widthSegments = 3;    // one column of quads per lane
    [SerializeField] int lengthSegments = 20;  // rows of quads along the track
    [SerializeField] float uvTileLength = 5f;  // texture repeats every 5 m along Z

    public float Length => length;             // the track manager will need this

    void Awake() => Build();

    void Build()
    {
        int cols = widthSegments + 1;          // vertices across
        int rows = lengthSegments + 1;         // vertices along
        var vertices = new Vector3[cols * rows];
        var normals  = new Vector3[vertices.Length];
        var uvs      = new Vector2[vertices.Length];

        // 1) VERTICES: a grid in the XZ plane, centred on X, starting at Z = 0.
        for (int z = 0; z < rows; z++)
        for (int x = 0; x < cols; x++)
        {
            int i = z * cols + x;                                  // 2D grid -> 1D index
            float px = -width / 2f + width * x / widthSegments;
            float pz = length * z / lengthSegments;
            vertices[i] = new Vector3(px, 0f, pz);
            normals[i]  = Vector3.up;                              // flat surface faces up
            uvs[i]      = new Vector2((float)x / widthSegments,    // U: 0..1 across the track
                                      pz / uvTileLength);          // V: in metres / tile size
        }

        // 2) TRIANGLES: two per grid cell, listed CLOCKWISE seen from above.
        //    Unity draws only the clockwise (front) side of a triangle.
        var triangles = new int[widthSegments * lengthSegments * 6];
        int t = 0;
        for (int z = 0; z < lengthSegments; z++)
        for (int x = 0; x < widthSegments; x++)
        {
            int a = z * cols + x;   // bottom-left
            int b = a + cols;       // top-left
            int c = b + 1;          // top-right
            int d = a + 1;          // bottom-right
            triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
            triangles[t++] = a; triangles[t++] = c; triangles[t++] = d;
        }

        // 3) Put it all into a Mesh.
        var mesh = new Mesh { name = "TrackChunk" };
        mesh.vertices  = vertices;
        mesh.triangles = triangles;
        mesh.normals   = normals;
        mesh.uv        = uvs;
        mesh.RecalculateTangents();  // needed later for normal mapping (Part 5)
        mesh.RecalculateBounds();    // the camera uses bounds for frustum culling

        GetComponent<MeshFilter>().sharedMesh   = mesh;  // for drawing
        GetComponent<MeshCollider>().sharedMesh = mesh;  // for physics
    }
}