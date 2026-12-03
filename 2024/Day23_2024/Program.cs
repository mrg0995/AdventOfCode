using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day23_2024.txt";

var adj = new Dictionary<string, HashSet<string>>();
var allNodes = new HashSet<string>();

void AddEdge(string a, string b)
{
    if (!adj.TryGetValue(a, out var set))
    {
        set = new HashSet<string>();
        adj[a] = set;
    }
    set.Add(b);
}

foreach (var line in File.ReadLines(inputFile))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Trim().Split('-');
    AddEdge(parts[0], parts[1]);
    AddEdge(parts[1], parts[0]);
    allNodes.Add(parts[0]);
    allNodes.Add(parts[1]);
}

var sorted = allNodes.OrderBy(x => x, StringComparer.Ordinal).ToList();
int n = sorted.Count;
long part1 = 0;

for (int i = 0; i < n; i++)
{
    string u = sorted[i];
    for (int j = i + 1; j < n; j++)
    {
        string v = sorted[j];
        if (!adj[u].Contains(v)) continue;
        for (int k = j + 1; k < n; k++)
        {
            string w = sorted[k];
            if (adj[u].Contains(w) && adj[v].Contains(w))
            {
                if (u.StartsWith('t') || v.StartsWith('t') || w.StartsWith('t'))
                {
                    part1++;
                }
            }
        }
    }
}

var bestClique = new List<string>();

void BronKerbosch(HashSet<string> r, HashSet<string> p, HashSet<string> x)
{
    if (p.Count == 0 && x.Count == 0)
    {
        if (r.Count > bestClique.Count)
        {
            bestClique = r.OrderBy(s => s, StringComparer.Ordinal).ToList();
        }
        return;
    }

    var unionPx = p.Union(x);
    string pivot = unionPx.First();
    var pivotNeighbors = adj.TryGetValue(pivot, out var pn) ? pn : new HashSet<string>();
    var candidates = p.Where(v => !pivotNeighbors.Contains(v)).ToList();

    foreach (var v in candidates)
    {
        var vNeighbors = adj.TryGetValue(v, out var vn) ? vn : new HashSet<string>();
        var nextR = new HashSet<string>(r) { v };
        var nextP = new HashSet<string>(p.Where(u => vNeighbors.Contains(u)));
        var nextX = new HashSet<string>(x.Where(u => vNeighbors.Contains(u)));

        BronKerbosch(nextR, nextP, nextX);
        p.Remove(v);
        x.Add(v);
    }
}

BronKerbosch(new HashSet<string>(), new HashSet<string>(allNodes), new HashSet<string>());
string part2 = string.Join(",", bestClique);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");