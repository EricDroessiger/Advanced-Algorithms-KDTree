using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class HitHighlighter : MonoBehaviour
{
    Mesh mesh;
    MeshRenderer meshRenderer;

    void Awake()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = GetComponent<MeshRenderer>();
    }

    /// offset: kleiner Vektor Richtung Kamera
    public void Show(Triangle tri, Vector3 offset)
    {
        mesh.Clear();
        mesh.vertices = new[] { tri.A + offset, tri.B + offset, tri.C + offset };
        mesh.triangles = new[] { 0, 1, 2 };
        mesh.RecalculateBounds();
        meshRenderer.enabled = true;
    }

    public void Hide() => meshRenderer.enabled = false;
}
