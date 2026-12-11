using System.Collections.Generic;
using UnityEngine;

// Keeps a fixed number of track chunks in front of the player.
// When a chunk is fully behind the player, it is moved to the front (recycled)
// and filled with new random candies and obstacles.
public class TrackManager : MonoBehaviour
{
    [SerializeField] TrackChunk chunkPrefab;     // the prefab from _Project/Prefabs
    [SerializeField] Transform player;           // the Player object
    [SerializeField] int chunkCount = 5;         // how many chunks exist at once
    [SerializeField] float behindMargin = 15f;   // keep this much track behind the player

    readonly Queue<TrackChunk> chunks = new();   // oldest chunk is at the front
    float nextZ;                                 // where the next chunk will start

    void Start()
    {
        // Lay the first chunks end to end: z = 0, 50, 100, 150, 200.
        for (int i = 0; i < chunkCount; i++)
        {
            TrackChunk c = Instantiate(chunkPrefab, new Vector3(0f, 0f, nextZ),
                                       Quaternion.identity, transform);
            c.GetComponent<ChunkContent>().Populate(i == 0);   // first chunk: no obstacles
            chunks.Enqueue(c);
            nextZ += c.Length;
        }
    }

    void Update()
    {
        // Is the oldest chunk completely behind the player (plus a margin)?
        TrackChunk oldest = chunks.Peek();
        if (player.position.z - oldest.transform.position.z > oldest.Length + behindMargin)
        {
            // Recycle it: move it to the front instead of destroying it.
            chunks.Dequeue();
            oldest.transform.position = new Vector3(0f, 0f, nextZ);
            oldest.GetComponent<ChunkContent>().Populate(false);  // new random content
            nextZ += oldest.Length;
            chunks.Enqueue(oldest);
        }
    }
}