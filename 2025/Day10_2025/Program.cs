using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text.RegularExpressions;

var lines = File.ReadAllLines("Day10_2025");

int ResolverParte1(string patron, List<List<int>> botones)
{
    int m = patron.Length;
    int objetivo = 0;
    for (int i = 0; i < m; i++)
    {
        if (patron[i] == '#') objetivo |= (1 << i);
    }

    var mascaras = new List<int>();
    foreach (var btn in botones)
    {
        int mask = 0;
        foreach (var b in btn)
        {
            if (b >= 0 && b < m) mask |= (1 << b);
        }
        mascaras.Add(mask);
    }

    int numBtn = mascaras.Count;
    int mejor = int.MaxValue;
    int totalStates = 1 << numBtn;

    for (int estado = 0; estado < totalStates; estado++)
    {
        int pulsos = BitOperations.PopCount((uint)estado);
        if (pulsos >= mejor) continue;

        int acc = 0;
        for (int i = 0; i < numBtn; i++)
        {
            if (((estado >> i) & 1) != 0) acc ^= mascaras[i];
        }

        if (acc == objetivo) mejor = pulsos;
    }

    return mejor == int.MaxValue ? 0 : mejor;
}

long ResolverParte2(List<int> objetivos, List<List<int>> botones)
{
    int dims = objetivos.Count;
    if (dims == 0) return 0;

    var vectores = new List<int[]>();
    foreach (var btn in botones)
    {
        var v = new int[dims];
        foreach (var idx in btn)
        {
            if (idx >= 0 && idx < dims) v[idx] = 1;
        }
        vectores.Add(v);
    }

    int numBtn = vectores.Count;
    var memo = new Dictionary<string, long>();
    const long INF = 1_000_000_000_000L;

    string Key(int[] arr) => string.Join(",", arr);

    long Dfs(int[] rem)
    {
        bool allZero = true;
        for (int d = 0; d < dims; d++)
        {
            if (rem[d] < 0) return INF;
            if (rem[d] != 0) allZero = false;
        }
        if (allZero) return 0;

        string k = Key(rem);
        if (memo.TryGetValue(k, out long cached)) return cached;

        var paridad = new int[dims];
        for (int d = 0; d < dims; d++) paridad[d] = rem[d] & 1;

        long best = INF;
        int totalMasks = 1 << numBtn;

        for (int mask = 0; mask < totalMasks; mask++)
        {
            var xorVec = new int[dims];
            int costeParidad = BitOperations.PopCount((uint)mask);

            for (int i = 0; i < numBtn; i++)
            {
                if (((mask >> i) & 1) != 0)
                {
                    var vec = vectores[i];
                    for (int d = 0; d < dims; d++) xorVec[d] ^= vec[d];
                }
            }

            bool match = true;
            for (int d = 0; d < dims; d++)
            {
                if (xorVec[d] != paridad[d]) { match = false; break; }
            }
            if (!match) continue;

            var siguiente = new int[dims];
            for (int d = 0; d < dims; d++) siguiente[d] = (rem[d] - xorVec[d]) / 2;

            long sub = Dfs(siguiente);
            if (sub < INF)
            {
                long total = costeParidad + 2 * sub;
                if (total < best) best = total;
            }
        }

        memo[k] = best;
        return best;
    }

    long ans = Dfs(objetivos.ToArray());
    return ans >= INF ? 0 : ans;
}

long parte1 = 0;
long parte2 = 0;

foreach (var raw in lines)
{
    var linea = raw.Trim();
    if (string.IsNullOrEmpty(linea)) continue;

    var mPat = Regex.Match(linea, @"\[([.#]+)\]");
    string patron = mPat.Success ? mPat.Groups[1].Value : "";

    var botones = new List<List<int>>();
    foreach (Match m in Regex.Matches(linea, @"\(([^)]*)\)"))
    {
        var list = new List<int>();
        foreach (var tok in m.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            list.Add(int.Parse(tok));
        botones.Add(list);
    }

    var objetivos = new List<int>();
    var mReq = Regex.Match(linea, @"\{([^}]*)\}");
    if (mReq.Success)
    {
        foreach (var tok in mReq.Groups[1].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            objetivos.Add(int.Parse(tok));
    }

    parte1 += ResolverParte1(patron, botones);
    parte2 += ResolverParte2(objetivos, botones);
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");