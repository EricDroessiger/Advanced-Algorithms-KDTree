using System.Collections.Generic;
using UnityEngine;

/// Zahlen eines Raycasts für Anzeige und Report.
public class RaycastStats
{
    public int NodesVisited;
    public int TriangleTests;
    public List<KdNode> VisitedLeaves = new List<KdNode>();
}

public partial class KdTree
{
    /// Liefert den Index des ersten getroffenen Dreiecks oder -1.
    public int Raycast(Ray ray, out float hitT, RaycastStats stats)
    {
        int bestIndex = -1;
        hitT = float.PositiveInfinity;

        if (Intersect.RayAabb(ray, Root.Bounds, out float tMin, out float tMax))
            Traverse(Root, ray, tMin, tMax, ref bestIndex, ref hitT, stats);

        return bestIndex;
    }

    void Traverse(KdNode node, Ray ray, float tMin, float tMax,
                  ref int bestIndex, ref float bestT, RaycastStats stats)
    {
        // Zelle beginnt hinter dem besten Treffer -> kann nichts Näheres enthalten
        if (tMin > bestT) return;
        stats.NodesVisited++;

        if (node.IsLeaf)
        {
            stats.VisitedLeaves.Add(node);
            foreach (int i in node.Triangles)
            {
                stats.TriangleTests++;
                if (Intersect.RayTriangle(ray, triangles[i], out float t) && t < bestT)
                {
                    bestT = t;
                    bestIndex = i;
                }
            }
            return;
        }

        float o = ray.origin[node.Axis];
        float d = ray.direction[node.Axis];

        // Nahes Kind = Seite, auf der der Strahl startet
        bool originLeft = o < node.Split || (o == node.Split && d <= 0f);
        KdNode near = originLeft ? node.Left : node.Right;
        KdNode far  = originLeft ? node.Right : node.Left;

        // Strahl parallel zur Ebene: bleibt auf einer Seite
        if (Mathf.Abs(d) < 1e-8f)
        {
            Traverse(near, ray, tMin, tMax, ref bestIndex, ref bestT, stats);
            return;
        }

        float tSplit = (node.Split - o) / d;

        if (tSplit > tMax || tSplit <= 0f)
        {
            // Ebene wird erst nach der Zelle oder hinter dem Ursprung gekreuzt
            Traverse(near, ray, tMin, tMax, ref bestIndex, ref bestT, stats);
        }
        else if (tSplit < tMin)
        {
            // Ebene liegt vor der Zelle: Strahl ist schon auf der fernen Seite
            Traverse(far, ray, tMin, tMax, ref bestIndex, ref bestT, stats);
        }
        else
        {
            // Strahl kreuzt die Ebene in der Zelle: erst nah, dann fern
            Traverse(near, ray, tMin, tSplit, ref bestIndex, ref bestT, stats);
            Traverse(far,  ray, tSplit, tMax, ref bestIndex, ref bestT, stats);
        }
    }
}
