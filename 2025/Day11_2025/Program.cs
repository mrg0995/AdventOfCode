using System;
using System.Collections.Generic;
using System.IO;

var lines = File.ReadAllLines("Day11_2025");
var grafo = new Dictionary<string, List<string>>();

foreach (var raw in lines)
{
    var linea = raw.Trim();
    if (string.IsNullOrEmpty(linea)) continue;

    var parts = linea.Split(':', 2);
    string origen = parts[0].Trim();
    if (!grafo.ContainsKey(origen)) grafo[origen] = new List<string>();

    if (parts.Length > 1)
    {
        foreach (var d in parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            grafo[origen].Add(d);
    }
}

long ContarCaminos(string actual, string meta, Dictionary<string, long> memo)
{
    if (actual == meta) return 1;
    if (memo.TryGetValue(actual, out long cached)) return cached;

    long total = 0;
    if (grafo.TryGetValue(actual, out var vecinos))
    {
        foreach (var nxt in vecinos)
            total += ContarCaminos(nxt, meta, memo);
    }

    memo[actual] = total;
    return total;
}

long CaminosEntre(string a, string b) => ContarCaminos(a, b, new Dictionary<string, long>());

long parte1 = CaminosEntre("you", "out");

long p2A = CaminosEntre("svr", "dac") * CaminosEntre("dac", "fft") * CaminosEntre("fft", "out");
long p2B = CaminosEntre("svr", "fft") * CaminosEntre("fft", "dac") * CaminosEntre("dac", "out");
long parte2 = p2A + p2B;

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");