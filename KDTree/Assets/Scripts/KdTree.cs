using System.Collections.Generic;
using UnityEngine;


// Der Node (entweder als innerer Node oder als Blatt mit den Triangles)
public class KdNode
{
    public Aabb Bounds;              // die Box dieses Nodes: wird auch als Wireframe gezeichnet
    public int Depth;                // auf welcher Ebene (Wurzel = 0)
    public int Axis = -1;            // 0 = x / 1 = y / 2 = z / an welcher Achse geteilt wurde (Unity greift auf Vectoren wie Arrays mit einem Index zu)
    public float Split;             // an welcher Stelle auf dieser Achse
    public KdNode Left, Right;      // die zwei Kinder des Nodes um den Baum immer weiter aufzuteilen
    
    public List<int> Triangles;      // Liste aller Dreiecke im Blatt. Nach der Aufteilung maximal 4
    public bool IsLeaf              // Bei jedem Lesen läuft der get-Block und prüft, ob eine Dreiecksliste da ist.
    {
        get { return Triangles != null; }
    }
}



// Den KDTree bauen:
public partial class KdTree
{
    public readonly int MaxLeafSize;
    public readonly int MaxDepth;

    public KdNode Root { get; private set; }
    readonly List<Triangle> triangles;


    // WurzelNode und Bounds erstellen
    //Bevor wir teilen können, brauchen wir die erste Box um die ganze Szene.
    public KdTree(List<Triangle> triangles, int maxLeafSize = 4, int maxDepth = 20)
    {
        this.triangles = triangles;
        MaxLeafSize = maxLeafSize;
        MaxDepth = maxDepth;

        // sceneBounds = Box um die ganze Szene
        Aabb sceneBounds = triangles[0].GetBounds(); // mit dem ersten Dreieck anfangen
        var all = new List<int>(triangles.Count); //Speicher in der richtigen Größe reservieren
        
        for (int i = 0; i < triangles.Count; i++) // Box wächst um jedes Dreieck
        {
            sceneBounds.Encapsulate(triangles[i].GetBounds()); 
            all.Add(i);
        }
        Root = BuildNode(all, sceneBounds, 0); //Anschließen aus allen Dreiecken sceneBoounds als WurzelNode definieren
    }

    //Node bauen

    KdNode BuildNode(List<int> ids, Aabb cell, int depth)
    {
        //Neuen Node anlegen
        var node = new KdNode { Bounds = cell, Depth = depth }; 

        // 1. Abbruch: Sind höchstens 4 Dreiecke übrig oder sind wir 20 Ebenen tief, wird die Node ein Blatt.
        if (ids.Count <= MaxLeafSize || depth >= MaxDepth)
        {
            node.Triangles = ids;
            return node;
        }


        // 2. Schnittachse = längste Seite der Zelle
        int axis = cell.LongestAxis(); //Vector3 lässt sich mit [axis] ansprechen: 0 ist x, 1 ist y, 2 ist z


        // 3. Median finden
        // Vergleicht zwei Dreiecke nach der Position ihres Mittelpunkts auf der Achse
        int CompareCentroids(int a, int b)
        {
            float valueA = triangles[a].Centroid[axis];
            float valueB = triangles[b].Centroid[axis];

            if (valueA < valueB) return -1;   // a kommt vor b
            if (valueA > valueB) return 1;    // a kommt nach b
            return 0;                         // gleich
        }

        ids.Sort(CompareCentroids);

        // Mittleres Element der sortierten Liste
        int middle = ids.Count / 2;
        int medianTriangle = ids[middle];
        float split = triangles[medianTriangle].Centroid[axis];

        // Abbruch: Median und Schnitt liegt nicht innerhalb der Box. Große Dreiecke (z. B. der Boden)
        if (split <= cell.Min[axis] || split >= cell.Max[axis])
        {
            node.Triangles = ids;   // alle Dreiecke bleiben in diesem Blatt
            return node;            // nicht weiter teilen
        }


        // 4. Aufteilen: Dreiecke, die die Ebene schneiden. Ragt es über die Ebene, trifft beides zu, und es steht in beiden Listen.
        var leftIds = new List<int>();
        var rightIds = new List<int>();
        foreach (int i in ids)
        {
            Aabb tb = triangles[i].GetBounds();
            if (tb.Min[axis] <= split) leftIds.Add(i); // fängt links der Ebene an → links
            if (tb.Max[axis] >= split) rightIds.Add(i); // hört rechts der Ebene auf → rechts
        }

        // Abbruch:
        // Wäre mehr als die Hälfte doppelt, lohnt sich der Schnitt nicht -> Blatt.
        // Passiert z. B., wenn sich viele Dreiecke einen Eckpunkt teilen (Pol einer Kugel).
        if (leftIds.Count + rightIds.Count > 1.5f * ids.Count)
        {
            node.Triangles = ids;
            return node;
        }


        // 5. Box schneiden und rekursiv weiterbauen
        Aabb leftCell = cell;   // Linke Kopie (Struct)
        Aabb rightCell = cell;  // Rechte Kopie (Struct)
        leftCell.Max[axis] = split;
        rightCell.Min[axis] = split;

        node.Axis = axis;
        node.Split = split;
        node.Left = BuildNode(leftIds, leftCell, depth + 1);
        node.Right = BuildNode(rightIds, rightCell, depth + 1);
        return node;
    }

    // Alle Nodes des Baums (für Wireframe und Statistik).
    public IEnumerable<KdNode> AllNodes()
    {
        var stack = new Stack<KdNode>();
        stack.Push(Root);
        while (stack.Count > 0)
        {
            KdNode n = stack.Pop();
            yield return n;             // diesen Knoten herausgeben
            if (n.IsLeaf) continue;     // Blatt
            stack.Push(n.Left);
            stack.Push(n.Right);
        }
    }
}
