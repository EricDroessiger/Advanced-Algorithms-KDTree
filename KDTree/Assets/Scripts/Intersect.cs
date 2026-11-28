using System.Collections.Generic;
using UnityEngine;

public static class Intersect
{
    const float Epsilon = 1e-8f;

    /// Slab-Test. true, wenn der Strahl die Box trifft.
    /// tEnter/tExit: Abschnitt des Strahls innerhalb der Box (tEnter >= 0).
    public static bool RayAabb(Ray ray, Aabb box, out float tEnter, out float tExit)
    {
        tEnter = 0f;
        tExit = float.PositiveInfinity;

        for (int axis = 0; axis < 3; axis++)
        {
            float o = ray.origin[axis];
            float d = ray.direction[axis];

            if (Mathf.Abs(d) < Epsilon)
            {
                // Strahl parallel zur Scheibe: muss schon drin liegen
                if (o < box.Min[axis] || o > box.Max[axis]) return false;
                continue;
            }

            float t0 = (box.Min[axis] - o) / d;
            float t1 = (box.Max[axis] - o) / d;
            if (t0 > t1) (t0, t1) = (t1, t0);

            tEnter = Mathf.Max(tEnter, t0);
            tExit = Mathf.Min(tExit, t1);
            if (tEnter > tExit) return false;
        }
        return true;
    }

    /// Möller–Trumbore. true und Abstand t, wenn der Strahl das Dreieck trifft.
    public static bool RayTriangle(Ray ray, in Triangle tri, out float t)
    {
        t = 0f;
        Vector3 e1 = tri.B - tri.A;
        Vector3 e2 = tri.C - tri.A;
        Vector3 p = Vector3.Cross(ray.direction, e2);
        float det = Vector3.Dot(e1, p);
        if (Mathf.Abs(det) < Epsilon) return false;   // Strahl parallel zum Dreieck

        float invDet = 1f / det;
        Vector3 s = ray.origin - tri.A;
        float u = Vector3.Dot(s, p) * invDet;
        if (u < 0f || u > 1f) return false;

        Vector3 q = Vector3.Cross(s, e1);
        float v = Vector3.Dot(ray.direction, q) * invDet;
        if (v < 0f || u + v > 1f) return false;

        t = Vector3.Dot(e2, q) * invDet;
        return t > 1e-5f;                              // nur Treffer vor dem Ursprung
    }

    /// Referenz: testet jedes Dreieck. Liefert Index des nächsten Treffers oder -1.
    public static int BruteForce(Ray ray, List<Triangle> triangles, out float bestT, out int tests)
    {
        int best = -1;
        bestT = float.PositiveInfinity;
        tests = triangles.Count;

        for (int i = 0; i < triangles.Count; i++)
        {
            if (RayTriangle(ray, triangles[i], out float t) && t < bestT)
            {
                bestT = t;
                best = i;
            }
        }
        return best;
    }
}
