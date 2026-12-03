using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

string contenido = File.ReadAllText("Day12_2025").Replace("\r\n", "\n").Trim();
var bloques = contenido.Split("\n\n");

var areasForma = new List<int>();
for (int i = 0; i < bloques.Length - 1; i++)
{
    int cnt = 0;
    foreach (char ch in bloques[i]) if (ch == '#') cnt++;
    areasForma.Add(cnt);
}

var regionesLines = bloques[^1].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
int regionesValidas = 0;

foreach (var linea in regionesLines)
{
    var match = Regex.Match(linea, @"^(\d+)x(\d+):\s*(.+)$");
    if (!match.Success) continue;

    int w = int.Parse(match.Groups[1].Value);
    int h = int.Parse(match.Groups[2].Value);
    var parts = match.Groups[3].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    int totalRegalos = 0;
    long areaRequerida = 0;
    for (int i = 0; i < parts.Length; i++)
    {
        int c = int.Parse(parts[i]);
        totalRegalos += c;
        if (i < areasForma.Count) areaRequerida += (long)c * areasForma[i];
    }

    int bloques3x3 = (w / 3) * (h / 3);
    long areaTotal = (long)w * h;

    if (bloques3x3 >= totalRegalos || (areaTotal >= areaRequerida && bloques3x3 >= totalRegalos))
    {
        regionesValidas++;
    }
}

Console.WriteLine($"Resultado: {regionesValidas}");