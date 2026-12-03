using System;
using System.Collections.Generic;
using System.IO;

var lines = File.ReadAllLines("Day04_2025");
var rowsList = new List<char[]>();
foreach (var l in lines)
{
    var t = l.Trim();
    if (!string.IsNullOrEmpty(t)) rowsList.Add(t.ToCharArray());
}

int filas = rowsList.Count;
int cols = filas > 0 ? rowsList[0].Length : 0;
(int dr, int dc)[] dirs =
[
    (-1, -1), (-1, 0), (-1, 1),
    (0, -1),           (0, 1),
    (1, -1),  (1, 0),  (1, 1)
];

List<(int r, int c)> Accesibles(char[][] g)
{
    var res = new List<(int r, int c)>();
    for (int r = 0; r < filas; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (g[r][c] == '@')
            {
                int vecinos = 0;
                foreach (var (dr, dc) in dirs)
                {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < filas && nc >= 0 && nc < cols && g[nr][nc] == '@')
                        vecinos++;
                }
                if (vecinos < 4) res.Add((r, c));
            }
        }
    }
    return res;
}

var original = rowsList.ToArray();
int parte1 = Accesibles(original).Count;

var trabajo = new char[filas][];
for (int i = 0; i < filas; i++) trabajo[i] = (char[])original[i].Clone();

int parte2 = 0;
while (true)
{
    var quitar = Accesibles(trabajo);
    if (quitar.Count == 0) break;
    parte2 += quitar.Count;
    foreach (var (r, c) in quitar) trabajo[r][c] = '.';
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");