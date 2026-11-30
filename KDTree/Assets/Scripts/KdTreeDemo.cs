using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class KdTreeDemo : MonoBehaviour
{
    [Header("Scene")]
    public Transform sceneRoot;          // SceneGeometry
    public Camera viewCamera;

    [Header("Visualization")]
    public KdWireframe treeWireframe;
    public KdWireframe visitedWireframe;
    public HitHighlighter highlighter;
    public LineRenderer rayLine;

    [Header("Tree")]
    public int maxLeafSize = 4;
    public int maxDepth = 20;

    List<Triangle> triangles;
    readonly List<string> objectNames = new List<string>();
    KdTree tree;
    int treeDepth;
    int shownDepth = 3;
    string buildInfo = "", rayInfo = "Taste F: Raycast";

    const string Help =
        "RMB + Maus/WASD/QE: fliegen | MMB: Pan | Rad: Zoom\n" +
        "F: Raycast | K: Wireframe | V: besuchte Blätter | Pfeil hoch/runter: Tiefe";

    void Start()
    {
        triangles = SceneCollector.Collect(sceneRoot, objectNames);

        var sw = Stopwatch.StartNew();
        tree = new KdTree(triangles, maxLeafSize, maxDepth);
        sw.Stop();

        int nodes = 0, leaves = 0, leafEntries = 0;
        foreach (KdNode n in tree.AllNodes())
        {
            nodes++;
            treeDepth = Mathf.Max(treeDepth, n.Depth);
            if (n.IsLeaf) { leaves++; leafEntries += n.Triangles.Count; }
        }
        buildInfo = $"{triangles.Count} Dreiecke | {nodes} Knoten | {leaves} Blätter | " +
                    $"Tiefe {treeDepth} | {leafEntries} Blatt-Einträge | Aufbau {sw.ElapsedMilliseconds} ms";
        Debug.Log(buildInfo);

        UpdateWireframe();
        highlighter.Hide();
        rayLine.enabled = false;
    }

    void Update()
    {
        //Controls
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (kb.fKey.wasPressedThisFrame) CastRay();
        if (kb.kKey.wasPressedThisFrame) treeWireframe.Visible = !treeWireframe.Visible;
        if (kb.vKey.wasPressedThisFrame) visitedWireframe.Visible = !visitedWireframe.Visible;

        if (kb.upArrowKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame)
        {
            shownDepth = Mathf.Min(shownDepth + 1, treeDepth);
            UpdateWireframe();
        }
        if (kb.downArrowKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame)
        {
            shownDepth = Mathf.Max(shownDepth - 1, 0);
            UpdateWireframe();
        }
    }


    /// Welche Boxen gezeigt werden
    /// Zeigt die Unterteilung bis zur gewählten Tiefe: Knoten/Node auf dieser Tiefe
    /// plus Blätter, die schon früher enden.
    void UpdateWireframe()
    {
        var boxes = new List<Aabb>();
        foreach (KdNode n in tree.AllNodes())
        {
            if (n.Depth == shownDepth || (n.IsLeaf && n.Depth < shownDepth))
                boxes.Add(n.Bounds);
        }
        treeWireframe.Show(boxes);
    }



    void CastRay()
    {
        Transform cam = viewCamera.transform;
        var ray = new Ray(cam.position, cam.forward);   // aktuelle Blickrichtung

        // k-d Tree
        var stats = new RaycastStats();
        var sw = Stopwatch.StartNew();
        int hit = tree.Raycast(ray, out float t, stats);
        double kdMs = sw.Elapsed.TotalMilliseconds;

        // Brute Force Test als Kontrolle
        sw.Restart();
        int bf = Intersect.BruteForce(ray, triangles, out float bfT, out int bfTests);
        double bfMs = sw.Elapsed.TotalMilliseconds;
        bool same = (hit < 0 && bf < 0) || (hit >= 0 && bf >= 0 && Mathf.Abs(t - bfT) < 1e-4f);

        // Strahl als Linie (sichtbar, sobald man zur Seite fliegt)
        rayLine.positionCount = 2;
        rayLine.SetPosition(0, ray.origin);
        rayLine.SetPosition(1, ray.GetPoint(hit >= 0 ? t : 1000f));
        rayLine.enabled = true;

        // Treffer rot, besuchte Blätter gelb
        if (hit >= 0) highlighter.Show(triangles[hit], -ray.direction * Mathf.Max(0.001f, t * 0.001f));
        else highlighter.Hide();

        var leafBoxes = new List<Aabb>();
        foreach (KdNode leaf in stats.VisitedLeaves) leafBoxes.Add(leaf.Bounds);
        visitedWireframe.Show(leafBoxes);

        rayInfo = hit >= 0
            ? $"Treffer: {objectNames[triangles[hit].ObjectId]}, Dreieck #{hit}, Abstand {t:F2}"
            : "Kein Treffer";
        rayInfo += $"\nk-d Tree: {stats.NodesVisited} Knoten, {stats.VisitedLeaves.Count} Blätter, " +
                   $"{stats.TriangleTests} Dreieckstests, {kdMs:F3} ms";
        rayInfo += $"\nBrute Force: {bfTests} Dreieckstests, {bfMs:F3} ms";
        rayInfo += same ? "\nErgebnis = Brute Force" : "\nACHTUNG: weicht von Brute Force ab";
        Debug.Log(rayInfo);
    }






    void OnGUI()
    {
        // Fadenkreuz in der Bildmitte = Richtung des Strahls
        GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 10, 20, 20), "+");
        GUI.Box(new Rect(8, 8, 640, 130), "");
        GUI.Label(new Rect(16, 12, 630, 125), buildInfo + "\n" + rayInfo + "\n" + Help);
    }
}
