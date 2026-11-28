# Messwerte für den Report

Szene `KdScene`, 14 108 Dreiecke. Je Variante dieselben 3000 zufälligen Strahlen (von außen und von innen,
jeder zehnte achsenparallel), gemessen im Windows-Build. 1967 Strahlen trafen, alle Ergebnisse stimmten
in jeder Variante mit Brute Force überein. Aufbauzeit = Median aus 5 Läufen.

| maxLeafSize | maxDepth | Knoten | Blatt-Einträge / Dreiecke | Aufbau (ms) | Ø Dreieckstests | Ø Zeit pro Strahl (ms) |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 20 | 23 457 | 5,87 | 232 | 212,4 | 0,018 |
| 4 | 20 | 21 817 | 5,76 | 225 | 212,5 | 0,018 |
| 16 | 20 | 7 411 | 3,79 | 178 | 226,7 | 0,019 |
| 4 | 10 | 1 995 | 2,40 | 143 | 322,4 | 0,025 |
| Brute Force | | | | | 14 108 | 0,869 |

## Mit und ohne zusätzliche Abbruchregeln (4 / 20)

| | Knoten | Blatt-Einträge / Dreiecke | Ebenen außerhalb der Zelle | Aufbau (ms) | Ø Dreieckstests |
| --- | --- | --- | --- | --- | --- |
| ohne | 312 767 | 55,22 | 87 678 | 660 | 268,6 |
| mit | 21 817 | 5,76 | 0 | 225 | 212,5 |
