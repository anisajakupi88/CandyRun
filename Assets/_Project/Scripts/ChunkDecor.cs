using UnityEngine;

// Decorates one track chunk: a row of pastel marshmallows along both edges,
// random candy scenery on the ground beside the track, and cotton-candy clouds in the sky.
// Runs once when the chunk is created. The decoration then travels with the chunk
// every time TrackManager recycles it, so nothing is created during the game.
[RequireComponent(typeof(TrackChunk))]
public class ChunkDecor : MonoBehaviour
{
    [Header("Marshmallow border")]
    [SerializeField] GameObject marshmallowPrefab;
    [SerializeField] Material[] marshmallowMaterials;   // a few pastel colours
    [SerializeField] float marshmallowSpacing = 1.25f;  // metres between marshmallows
    [SerializeField] float edgeX = 4.1f;                // just outside the 7.5 m wide track

    [Header("Scenery")]
    [SerializeField] GameObject[] sceneryPrefabs;       // trees, canes, macarons...
    [SerializeField] int sceneryPerSide = 10;
    [SerializeField] float minDistance = 6f;            // from the track centre
    [SerializeField] float maxDistance = 30f;
    [SerializeField] Vector2 scaleRange = new Vector2(0.8f, 1.4f);

    [Header("Keep-out zone (no scenery here, e.g. the chocolate river)")]
    [SerializeField] bool useKeepOut = true;
    [SerializeField] float keepOutX = -14f;             // centre of the river
    [SerializeField] float keepOutHalfWidth = 4f;       // half the river width + a margin

    [Header("Cotton-candy clouds")]
    [SerializeField] GameObject[] cloudPrefabs;
    [SerializeField] int cloudsPerChunk = 2;
    [SerializeField] Vector2 cloudHeight = new Vector2(14f, 24f);
    [SerializeField] float cloudSpread = 40f;           // sideways range

    void Start()
    {
        float length = GetComponent<TrackChunk>().Length;

        // One parent for all decoration keeps the Hierarchy tidy.
        Transform decor = new GameObject("Decor").transform;
        decor.SetParent(transform, false);

        // ---- Marshmallow border on both edges, cycling through the pastel materials.
        int i = 0;
        for (float z = 0f; z < length; z += marshmallowSpacing, i++)
        {
            PlaceMarshmallow(decor, -edgeX, z, i);
            PlaceMarshmallow(decor,  edgeX, z, i + 2);   // offset so the two sides differ
        }

        // ---- Random scenery on the left and right, avoiding the keep-out zone.
        if (sceneryPrefabs.Length > 0)
        {
            for (int s = 0; s < sceneryPerSide * 2; s++)
            {
                float side = (s % 2 == 0) ? -1f : 1f;
                float x = PickSceneryX(side);
                GameObject prefab = sceneryPrefabs[Random.Range(0, sceneryPrefabs.Length)];
                GameObject obj = Instantiate(prefab, decor);

                obj.transform.localPosition = new Vector3(x, 0f, Random.Range(0f, length));
                obj.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                obj.transform.localScale *= Random.Range(scaleRange.x, scaleRange.y);
            }
        }

        // ---- Clouds high above.
        if (cloudPrefabs.Length > 0)
        {
            for (int c = 0; c < cloudsPerChunk; c++)
            {
                GameObject prefab = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
                GameObject cloud = Instantiate(prefab, decor);
                cloud.transform.localPosition = new Vector3(
                    Random.Range(-cloudSpread, cloudSpread),
                    Random.Range(cloudHeight.x, cloudHeight.y),
                    Random.Range(0f, length));
            }
        }
    }

    // Picks a sideways position on one side of the track that is not inside the keep-out zone.
    float PickSceneryX(float side)
    {
        float x = side * Random.Range(minDistance, maxDistance);
        for (int tries = 0; tries < 10; tries++)
        {
            if (!useKeepOut || Mathf.Abs(x - keepOutX) > keepOutHalfWidth) break;
            x = side * Random.Range(minDistance, maxDistance);
        }
        return x;
    }

    void PlaceMarshmallow(Transform parent, float x, float z, int colourIndex)
    {
        GameObject m = Instantiate(marshmallowPrefab, parent);
        m.transform.localPosition = new Vector3(x, m.transform.localPosition.y, z);
        if (marshmallowMaterials.Length > 0)
            m.GetComponentInChildren<MeshRenderer>().sharedMaterial =
                marshmallowMaterials[colourIndex % marshmallowMaterials.Length];
    }
}
