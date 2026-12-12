using UnityEngine;

// Fills one track chunk with random candies and obstacles.
// TrackManager calls Populate() every time this chunk is placed in front of the player.
[RequireComponent(typeof(TrackChunk))]
public class ChunkContent : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject candyPrefab;      // single candy
    [SerializeField] GameObject bonusPrefab;      // hologram bonus candy (worth more)
    [SerializeField] GameObject wallPrefab;       // chocolate wall (jump over it)
    [SerializeField] GameObject gumballPrefab;    // rolling gumball
    [SerializeField] GameObject candyArcPrefab;   // Bezier arc of candies

    [Header("Layout")]
    [SerializeField] float rowSpacing = 10f;      // one row of content every 10 m
    [SerializeField] float laneWidth = 2.5f;
    [SerializeField, Range(0f, 1f)] float bonusChance = 0.15f;  // chance of a bonus per candy line

    Transform content;   // parent of everything spawned, so it is easy to clear

    public void Populate(bool empty)
    {
        // Remove what was spawned the last time this chunk was used.
        if (content != null) Destroy(content.gameObject);
        content = new GameObject("Content").transform;
        content.SetParent(transform, false);          // sits at the chunk's origin
        if (empty) return;                            // the first chunk stays clear

        float length = GetComponent<TrackChunk>().Length;
        for (float z = rowSpacing / 2f; z < length; z += rowSpacing)
        {
            // At most ONE obstacle per row, so there is always a free lane.
            int obstacleLane = Random.Range(0, 3);
            float roll = Random.value;

            if (roll < 0.5f)              // 50%: wall with a candy arc over it
            {
                Spawn(wallPrefab, obstacleLane, z, 0.75f);
                Spawn(candyArcPrefab, obstacleLane, z - 6f, 0f);   // arc peaks over the wall
            }
            else if (roll < 0.7f)         // 20%: rolling gumball
            {
                Spawn(gumballPrefab, obstacleLane, z, 0.75f);
            }
            // remaining 30%: no obstacle in this row

            // A short line of 3 candies in one of the other two lanes.
            // Sometimes the middle one is a hologram bonus candy.
            int candyLane = (obstacleLane + Random.Range(1, 3)) % 3;
            bool bonus = bonusPrefab != null && Random.value < bonusChance;
            for (int i = 0; i < 3; i++)
            {
                GameObject prefab = (bonus && i == 1) ? bonusPrefab : candyPrefab;
                Spawn(prefab, candyLane, z - 2f + i * 2f, 1f);
            }
        }
    }

    // Lane 0/1/2 -> x = -2.5 / 0 / 2.5. Position is local to the chunk.
    void Spawn(GameObject prefab, int lane, float z, float y)
    {
        Vector3 local = new Vector3((lane - 1) * laneWidth, y, z);
        Instantiate(prefab, content.TransformPoint(local), Quaternion.identity, content);
    }
}