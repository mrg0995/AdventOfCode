using System;
using System.Collections.Generic;
using System.IO;

var rawLines = File.ReadAllLines("Day07_2025");
var filas = new List<string>();
foreach (var l in rawLines)
{
    var t = l.TrimEnd('\r');
    if (t.Length > 0) filas.Add(t);
}

int startCol = filas[0].IndexOf('S');
var conteos = new Dictionary<int, long> { [startCol] = 1 };
long parte1 = 0;

for (int r = 1; r < filas.Count; r++)
{
    string fila = filas[r];
    var siguiente = new Dictionary<int, long>();

    void AddCount(int c, long val)
    {
        if (siguiente.TryGetValue(c, out long cur)) siguiente[c] = cur + val;
        else siguiente[c] = val;
    }

    foreach (var (col, cant) in conteos)
    {
        if (cant == 0) continue;
        if (col >= 0 && col < fila.Length && fila[col] == '^')
        {
            parte1++;
            AddCount(col - 1, cant);
            AddCount(col + 1, cant);
        }
        else
        {
            AddCount(col, cant);
        }
    }

    conteos = siguiente;
}

long parte2 = 0;
foreach (var v in conteos.Values) parte2 += v;

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");