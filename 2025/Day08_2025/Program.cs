using System;
using System.Collections.Generic;
using System.IO;

var lines = File.ReadAllLines("Day08_2025");
var puntos = new List<(long x, long y, long z)>();

foreach (var raw in lines)
{
    var l = raw.Trim();
    if (string.IsNullOrEmpty(l)) continue;
    var p = l.Split(',');
    puntos.Add((long.Parse(p[0]), long.Parse(p[1]), long.Parse(p[2])));
}

int n = puntos.Count;
var aristas = new List<(long dist2, int i, int j)>(n * (n - 1) / 2);

for (int i = 0; i < n; i++)
{
    var (x1, y1, z1) = puntos[i];
    for (int j = i + 1; j < n; j++)
    {
        var (x2, y2, z2) = puntos[j];
        long dx = x1 - x2, dy = y1 - y2, dz = z1 - z2;
        long d2 = dx * dx + dy * dy + dz * dz;
        aristas.Add((d2, i, j));
    }
}

aristas.Sort((a, b) => a.dist2.CompareTo(b.dist2));

var padre = new int[n];
var tam = new int[n];
for (int i = 0; i < n; i++) { padre[i] = i; tam[i] = 1; }
int componentes = n;

int Find(int x)
{
    while (padre[x] != x)
    {
        padre[x] = padre[padre[x]];
        x = padre[x];
    }
    return x;
}

void Union(int a, int b)
{
    int ra = Find(a), rb = Find(b);
    if (ra == rb) return;
    if (tam[ra] < tam[rb]) (ra, rb) = (rb, ra);
    padre[rb] = ra;
    tam[ra] += tam[rb];
    componentes--;
}

long parte1 = 0;
long parte2 = 0;

for (int idx = 0; idx < aristas.Count; idx++)
{
    var (_, i, j) = aristas[idx];
    Union(i, j);

    if (idx == 999)
    {
        var raices = new HashSet<int>();
        for (int k = 0; k < n; k++) raices.Add(Find(k));
        var sizes = new List<int>();
        foreach (var r in raices) sizes.Add(tam[r]);
        sizes.Sort((a, b) => b.CompareTo(a));
        parte1 = (long)sizes[0] * sizes[1] * sizes[2];
    }

    if (componentes == 1)
    {
        parte2 = puntos[i].x * puntos[j].x;
        break;
    }
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");