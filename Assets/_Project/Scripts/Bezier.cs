using UnityEngine;

// My own cubic Bezier curve maths (no Unity curve helpers used).
//   B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t) t^2 P2 + t^3 P3      t in [0, 1]
// P0 and P3 are the end points; P1 and P2 "pull" the curve toward them.
// The four weights (Bernstein polynomials) always add up to 1, so every point
// on the curve is a weighted average of the control points.
public static class Bezier
{
    // Position on the curve at t.
    public static Vector3 Point(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        return u * u * u * p0
             + 3f * u * u * t * p1
             + 3f * u * t * t * p2
             + t * t * t * p3;
    }

    // First derivative: the direction the curve is heading at t.
    // Useful to rotate objects so they face along the curve.
    public static Vector3 Tangent(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1f - t;
        return 3f * u * u * (p1 - p0)
             + 6f * u * t * (p2 - p1)
             + 3f * t * t * (p3 - p2);
    }
}
