using UnityEngine;

// Places items (candies) along a cubic Bezier arc, e.g. over a jump.
// The 4 control points are LOCAL to this object, so moving the object moves the arc.
public class CandyArc : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;   // what to place (a candy)
    [SerializeField] int count = 7;           // how many items along the arc

    [Header("Control points (local space)")]
    [SerializeField] Vector3 p0 = new Vector3(0f, 1f,   0f);   // start (player centre height)
    [SerializeField] Vector3 p1 = new Vector3(0f, 3.5f, 3f);   // pulls the curve up
    [SerializeField] Vector3 p2 = new Vector3(0f, 3.5f, 9f);   // keeps it up
    [SerializeField] Vector3 p3 = new Vector3(0f, 1f,  12f);   // landing point

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            float t = i / (count - 1f);                               // 0 ... 1
            Vector3 local = Bezier.Point(p0, p1, p2, p3, t);
            Vector3 world = transform.TransformPoint(local);          // local -> world
            Instantiate(itemPrefab, world, Quaternion.identity, transform);
        }
    }

    // Draws the curve in the Scene view, even outside Play mode.
    void OnDrawGizmos()
    {
        Vector3 a = transform.TransformPoint(p0), b = transform.TransformPoint(p1);
        Vector3 c = transform.TransformPoint(p2), d = transform.TransformPoint(p3);

        Gizmos.color = Color.gray;                 // control polygon
        Gizmos.DrawLine(a, b); Gizmos.DrawLine(b, c); Gizmos.DrawLine(c, d);

        Gizmos.color = Color.yellow;               // the curve itself, as 20 short lines
        Vector3 prev = a;
        for (int i = 1; i <= 20; i++)
        {
            Vector3 next = Bezier.Point(a, b, c, d, i / 20f);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
