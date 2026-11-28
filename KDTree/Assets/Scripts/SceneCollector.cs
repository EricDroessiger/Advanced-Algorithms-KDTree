using System.Collections.Generic;
using UnityEngine;

public static class SceneCollector
{
    public static List<Triangle> Collect(Transform root, List<string> objectNames)
    {
        var triangles = new List<Triangle>();
        MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>();

        for (int objectId = 0; objectId < filters.Length; objectId++)
        {
            MeshFilter mf = filters[objectId];
            objectNames.Add(mf.name);

            Mesh mesh = mf.sharedMesh;
            Vector3[] vertices = mesh.vertices;   // Modelle: Read/Write muss aktiv sein
            int[] indices = mesh.triangles;       // je 3 Indizes = ein Dreieck
            Transform t = mf.transform;

            for (int i = 0; i < indices.Length; i += 3)
            {
                triangles.Add(new Triangle
                {
                    A = t.TransformPoint(vertices[indices[i]]),
                    B = t.TransformPoint(vertices[indices[i + 1]]),
                    C = t.TransformPoint(vertices[indices[i + 2]]),
                    ObjectId = objectId
                });
            }
        }
        return triangles;
    }
}
