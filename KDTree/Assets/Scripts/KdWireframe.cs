using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// Zeichnet beliebig viele Boxen als ein Linien-Mesh.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class KdWireframe : MonoBehaviour
{
    static readonly int[] Edges =
    {
        0, 1,  2, 3,  4, 5,  6, 7,   // Kanten entlang x
        0, 2,  1, 3,  4, 6,  5, 7,   // entlang y
        0, 4,  1, 5,  2, 6,  3, 7    // entlang z
    };

    Mesh mesh;
    MeshRenderer meshRenderer;

    public bool Visible
    {
        get => meshRenderer.enabled;
        set => meshRenderer.enabled = value;
    }

    void Awake()
    {
        mesh = new Mesh { indexFormat = IndexFormat.UInt32 };   // erlaubt > 65k Vertices
        GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void Show(List<Aabb> boxes)
    {
        var vertices = new List<Vector3>(boxes.Count * 8);
        var indices = new List<int>(boxes.Count * 24);

        foreach (Aabb b in boxes)
        {
            int start = vertices.Count;
            for (int corner = 0; corner < 8; corner++)
            {
                vertices.Add(new Vector3(
                    (corner & 1) == 0 ? b.Min.x : b.Max.x,
                    (corner & 2) == 0 ? b.Min.y : b.Max.y,
                    (corner & 4) == 0 ? b.Min.z : b.Max.z));
            }
            foreach (int e in Edges) indices.Add(start + e);
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();
    }
}
