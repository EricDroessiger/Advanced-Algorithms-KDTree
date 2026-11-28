using System.Collections.Generic;
using UnityEngine;

public class KdNode
{
    public Aabb Bounds;              // Zelle: wird auch als Wireframe gezeichnet
    public int Depth;
    public int Axis = -1;            // 0/1/2 bei inneren Knoten
    public float Split;              // Lage der Teilungsebene auf Axis
    public KdNode Left, Right;
    public List<int> Triangles;      // nur in Blättern: Indizes in die Dreiecksliste

    public bool IsLeaf => Triangles != null;
}

public partial class KdTree
{
    public readonly int MaxLeafSize;
    public readonly int MaxDepth;

    public KdNode Root { get; private set; }
    readonly List<Triangle> triangles;

    public KdTree(List<Triangle> triangles, int maxLeafSize = 4, int maxDepth = 20)
    {
        this.triangles = triangles;
        MaxLeafSize = maxLeafSize;
        MaxDepth = maxDepth;

        // Startzelle = Box um die ganze Szene
        Aabb sceneBounds = triangles[0].GetBounds();
        var all = new List<int>(triangles.Count);
        for (int i = 0; i < triangles.Count; i++)
        {
            sceneBounds.Encapsulate(triangles[i].GetBounds());
            all.Add(i);
        }
        Root = Build(all, sceneBounds, 0);
    }

    KdNode Build(List<int> ids, Aabb cell, int depth)
    {
        var node = new KdNode { Bounds = cell, Depth = depth };

        // 1. Abbruch: wenige Dreiecke oder maximale Tiefe -> Blatt
        if (ids.Count <= MaxLeafSize || depth >= MaxDepth)
        {
            node.Triangles = ids;
            return node;
        }

        // 2. Achse = längste Seite der Zelle
        int axis = cell.LongestAxis();

        // 3. Median der Schwerpunkte auf dieser Achse
        ids.Sort((a, b) => triangles[a].Centroid[axis].CompareTo(triangles[b].Centroid[axis]));
        float split = triangles[ids[ids.Count / 2]].Centroid[axis];

        // Der Schwerpunkt eines überstehenden Dreiecks kann außerhalb der Zelle liegen.
        // Eine Ebene dort würde die Zelle nicht teilen -> Blatt
        if (split <= cell.Min[axis] || split >= cell.Max[axis])
        {
            node.Triangles = ids;
            return node;
        }

        // 4. Aufteilen: Dreiecke, die die Ebene schneiden, kommen in beide Listen
        var leftIds = new List<int>();
        var rightIds = new List<int>();
        foreach (int i in ids)
        {
            Aabb tb = triangles[i].GetBounds();
            if (tb.Min[axis] <= split) leftIds.Add(i);
            if (tb.Max[axis] >= split) rightIds.Add(i);
        }

        // Wenig Fortschritt (mehr als die Hälfte der Dreiecke wäre doppelt) -> Blatt.
        // Passiert z. B., wenn sich viele Dreiecke einen Eckpunkt teilen (Pol einer Kugel).
        if (leftIds.Count + rightIds.Count > 1.5f * ids.Count)
        {
            node.Triangles = ids;
            return node;
        }

        // 5. Zelle an der Ebene schneiden und rekursiv weiterbauen
        Aabb leftCell = cell;
        Aabb rightCell = cell;
        leftCell.Max[axis] = split;
        rightCell.Min[axis] = split;

        node.Axis = axis;
        node.Split = split;
        node.Left = Build(leftIds, leftCell, depth + 1);
        node.Right = Build(rightIds, rightCell, depth + 1);
        return node;
    }

    /// Alle Knoten des Baums (für Wireframe und Statistik).
    public IEnumerable<KdNode> AllNodes()
    {
        var stack = new Stack<KdNode>();
        stack.Push(Root);
        while (stack.Count > 0)
        {
            KdNode n = stack.Pop();
            yield return n;
            if (n.IsLeaf) continue;
            stack.Push(n.Left);
            stack.Push(n.Right);
        }
    }
}
