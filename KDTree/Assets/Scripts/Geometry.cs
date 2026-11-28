using UnityEngine;

/// Ein Dreieck in Weltkoordinaten. ObjectId zeigt, zu welchem Szenenobjekt es gehört.
public struct Triangle
{
    public Vector3 A, B, C;
    public int ObjectId;

    public Vector3 Centroid => (A + B + C) / 3f;

    public Aabb GetBounds()
    {
        return new Aabb
        {
            Min = Vector3.Min(A, Vector3.Min(B, C)),
            Max = Vector3.Max(A, Vector3.Max(B, C))
        };
    }
}

/// Achsenparallele Box (axis-aligned bounding box).
public struct Aabb
{
    public Vector3 Min, Max;

    public Vector3 Size => Max - Min;

    /// 0 = x, 1 = y, 2 = z: die Achse, auf der die Box am längsten ist.
    public int LongestAxis()
    {
        Vector3 s = Size;
        if (s.x >= s.y && s.x >= s.z) return 0;
        return s.y >= s.z ? 1 : 2;
    }

    public void Encapsulate(Aabb other)
    {
        Min = Vector3.Min(Min, other.Min);
        Max = Vector3.Max(Max, other.Max);
    }
}
