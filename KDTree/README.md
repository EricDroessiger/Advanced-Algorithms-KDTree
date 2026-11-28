# Assignment 2: k-d Tree & Raycast

**Mitglieder:** Andreas Knabel, Eric Drößiger

## Öffnen und Bauen

- Unity **6000.5.6f1** (URP, neues Input System)
- Den Ordner `KDTree/` im Unity Hub öffnen, Szene `Assets/Scenes/KdScene.unity` laden, Play drücken.
- Windows-Build: *File > Build Profiles > Windows*, in der *Scene List* nur `KdScene`, Zielordner `Build/`.
- Fertige Version: `Build/KDTree.exe`

## Steuerung

| Eingabe | Aktion |
| --- | --- |
| Rechte Maustaste + Maus | Umsehen (Rotation) |
| Rechte Maustaste + WASD, Q/E | Fliegen, runter/hoch (Shift = schneller) |
| Mittlere Maustaste + Maus | Verschieben (Pan) |
| Mausrad | Vor/zurück (Zoom) |
| `F` | Raycast in Blickrichtung (Fadenkreuz) |
| `K` | k-d-Tree-Wireframe an/aus |
| `V` | Besuchte Blätter an/aus |
| Pfeil hoch/runter, Num +/− | Angezeigte Baumtiefe |

## Skripte (`Assets/Scripts/`)

| Datei | Inhalt |
| --- | --- |
| `Geometry.cs` | Datentypen `Triangle` und `Aabb` |
| `SceneCollector.cs` | Dreiecke der Szene in Weltkoordinaten sammeln |
| `Intersect.cs` | Raycast–Box (Slab), Raycast–Dreieck (Möller–Trumbore), Brute-Force-Referenz |
| `KdTree.cs` | Aufbau: Achse nach längster Seite, Median-Split, Dreiecke in Blättern |
| `KdTree.Raycast.cs` | Traversierung von vorne nach hinten |
| `KdWireframe.cs` | Zellen als Linien-Mesh |
| `HitHighlighter.cs` | Getroffenes Dreieck rot |
| `FlyCamera.cs` | Kamerasteuerung |
| `KdTreeDemo.cs` | Verbindet alles, Tasten, Info-Anzeige |

Der Algorithmus verwendet keine Unity-Physik; die Szene enthält keine Collider.

## Abbruchkriterien beim Aufbau

Ein Knoten wird zum Blatt, wenn

1. er höchstens `maxLeafSize` (4) Dreiecke enthält oder die Tiefe `maxDepth` (20) erreicht ist,
2. der Median nicht innerhalb der Zelle liegt (der Schwerpunkt eines überstehenden Dreiecks kann außerhalb liegen), oder
3. durch den Split mehr als die Hälfte der Dreiecke doppelt gespeichert würde.

## Szene

Boden, Würfel, Kugeln, Zylinder, Kapsel, Wand, ein prozedural erzeugter Torusknoten
(`Assets/Models/TorusKnot.obj`) und das eigene Modell `Assets/Models/PatchLightModel.fbx`,
zusammen 14 108 Dreiecke.
