using UnityEngine;

/// Ein Dreieck in Weltkoordinaten. ObjectId zeigt, zu welchem Szenenobjekt es gehört.
public struct Triangle
{
    public Vector3 A, B, C;
    public int ObjectId;    // zu welchem Objekt es gehört (für "Treffer: Torus")

    public Vector3 Centroid => (A + B + C) / 3f;    // Mittelpunkt, der Wert wird bei jedem Zugriff neu berechnet

    public Aabb GetBounds()     // kleinste Box in die ein Dreieck hineinpasst
    {
        return new Aabb
        {
            Min = Vector3.Min(A, Vector3.Min(B, C)),    // pro Achse der kleinste Wert
            Max = Vector3.Max(A, Vector3.Max(B, C))     // pro Achse der größte Wert
        };
    }
}

/// Achsenparallele Box. (Axis-Aligned Bounding Box)
public struct Aabb
{
    public Vector3 Min, Max;  // zwei gegenüberliegende Ecken (Bei einer würfel wäre das z.B. die vordere, untere, linke ecke für min und die jhintere, obere, rechte ecke für max)

    public Vector3 Size => Max - Min; // Breite, Höhe, Tiefe

    
    public int LongestAxis() // 0 = x, 1 = y, 2 = z: die Achse, auf der die Box am längsten ist.
    {
        Vector3 s = Size;
        if (s.x >= s.y && s.x >= s.z) return 0;
        return s.y >= s.z ? 1 : 2;
    }

    public void Encapsulate(Aabb other) // Box so vergrößern, dass "other" hineinpasst
    {
        Min = Vector3.Min(Min, other.Min);
        Max = Vector3.Max(Max, other.Max);
    }
}
