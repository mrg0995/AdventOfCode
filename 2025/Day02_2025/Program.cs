using System;
using System.Collections.Generic;
using System.IO;

string raw = File.ReadAllText("Day02_2025").Trim();
var rangos = new List<(long start, long end)>();

foreach (var part in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
{
    var bounds = part.Split('-');
    rangos.Add((long.Parse(bounds[0]), long.Parse(bounds[1])));
}

bool EsInvalidoP1(long n)
{
    string s = n.ToString();
    if (s.Length % 2 != 0) return false;
    int mid = s.Length / 2;
    return s[..mid] == s[mid..];
}

bool EsInvalidoP2(long n)
{
    string s = n.ToString();
    int len = s.Length;
    for (int k = 1; k <= len / 2; k++)
    {
        if (len % k != 0) continue;
        string sub = s[..k];
        int reps = len / k;
        bool ok = true;
        for (int r = 1; r < reps; r++)
        {
            if (s.AsSpan(r * k, k) != sub.AsSpan())
            {
                ok = false;
                break;
            }
        }
        if (ok) return true;
    }
    return false;
}

long parte1 = 0;
long parte2 = 0;

foreach (var (start, end) in rangos)
{
    for (long val = start; val <= end; val++)
    {
        if (EsInvalidoP1(val)) parte1 += val;
        if (EsInvalidoP2(val)) parte2 += val;
    }
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");