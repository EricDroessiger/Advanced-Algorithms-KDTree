# Messwerte für den Report

Szene `KdScene`, 13 324 Dreiecke. Je Variante 3000 zufällige Strahlen (von außen und von innen,
jeder zehnte achsenparallel), gemessen im Unity-Editor im Batch-Modus. 1942 Strahlen trafen,
alle 3000 Ergebnisse stimmten mit Brute Force überein.

| maxLeafSize | maxDepth | Knoten | Blatt-Einträge / Dreiecke | Aufbau (ms) | Ø Dreieckstests k-d | Brute Force |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 20 | 24 929 | 6,17 | 311 | 109,9 | 13 324 |
| 4 | 20 | 23 141 | 6,04 | 215 | 110,0 | 13 324 |
| 16 | 20 | 7 327 | 3,75 | 163 | 129,7 | 13 324 |
| 4 | 10 | 2 037 | 2,35 | 135 | 233,8 | 13 324 |

Die Aufbauzeiten schwanken von Lauf zu Lauf; die Anzahlen sind reproduzierbar.

## Beobachtung: Abbruchkriterien

Der reine Median-Split mit Duplikaten (Blatt nur bei `maxLeafSize`, `maxDepth` oder wenn beide
Kinder alle Dreiecke bekommen) ergab bei 4 / 20:

| | Knoten | Blatt-Einträge / Dreiecke | Ebenen außerhalb der Zelle | Ø Dreieckstests |
| --- | --- | --- | --- | --- |
| ohne Zusatzregeln | 286 051 | 45,68 | 79 916 | 132,3 |
| mit Zusatzregeln | 23 141 | 6,04 | 0 | 110,0 |

Ursache: Der Schwerpunkt eines Dreiecks, das über die Zelle hinausragt, kann außerhalb der Zelle
liegen, und Dreiecke mit gemeinsamem Eckpunkt lassen sich durch keine Ebene trennen.
