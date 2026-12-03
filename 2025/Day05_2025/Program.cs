using System;
using System.Collections.Generic;
using System.IO;

string contenido = File.ReadAllText("Day05_2025").Replace("\r\n", "\n").Trim();
var secciones = contenido.Split("\n\n");

var rangos = new List<(long a, long b)>();
foreach (var line in secciones[0].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
{
    var parts = line.Split('-');
    rangos.Add((long.Parse(parts[0]), long.Parse(parts[1])));
}

var ids = new List<long>();
if (secciones.Length > 1)
{
    foreach (var line in secciones[1].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
        ids.Add(long.Parse(line));
    }
}

rangos.Sort((x, y) => x.a != y.a ? x.a.CompareTo(y.a) : x.b.CompareTo(y.b));
var fusionados = new List<(long a, long b)>();

foreach (var (a, b) in rangos)
{
    if (fusionados.Count == 0 || a > fusionados[^1].b + 1)
    {
        fusionados.Add((a, b));
    }
    else if (b > fusionados[^1].b)
    {
        var last = fusionados[^1];
        fusionados[^1] = (last.a, b);
    }
}

bool EnRangos(long x)
{
    foreach (var (a, b) in fusionados)
    {
        if (x >= a && x <= b) return true;
        if (a > x) break;
    }
    return false;
}

long parte1 = 0;
foreach (var x in ids)
{
    if (EnRangos(x)) parte1++;
}

long parte2 = 0;
foreach (var (a, b) in fusionados)
{
    parte2 += (b - a + 1);
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");