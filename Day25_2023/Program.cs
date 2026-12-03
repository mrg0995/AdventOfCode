using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day25_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var adj = new Dictionary<string, HashSet<string>>();
void AddEdge(string u, string v)
{
    if (!adj.TryGetValue(u, out var set)) adj[u] = set = new HashSet<string>();
    set.Add(v);
}

foreach (var line in lines)
{
    var parts = line.Split(':', 2);
    string u = parts[0].Trim();
    foreach (var v in parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries))
    {
        AddEdge(u, v);
        AddEdge(v, u);
    }
}

var nodes = adj.Keys.ToList();

(int CutSize, int Reachable) MaxFlowAndReachable(string source, string sink)
{
    var flow = new Dictionary<(string, string), int>();
    int totalFlow = 0;

    while (true)
    {
        var parent = new Dictionary<string, string?> { [source] = null };
        var q = new Queue<string>();
        q.Enqueue(source);

        while (q.Count > 0 && !parent.ContainsKey(sink))
        {
            string u = q.Dequeue();
            foreach (var v in adj[u])
            {
                int used = flow.GetValueOrDefault((u, v));
                if (!parent.ContainsKey(v) && 1 - used > 0)
                {
                    parent[v] = u;
                    q.Enqueue(v);
                }
            }
        }

        if (!parent.ContainsKey(sink))
            return (totalFlow, parent.Count);

        totalFlow++;
        string cur = sink;
        while (cur != source)
        {
            string prev = parent[cur]!;
            flow[(prev, cur)] = flow.GetValueOrDefault((prev, cur)) + 1;
            flow[(cur, prev)] = flow.GetValueOrDefault((cur, prev)) - 1;
            cur = prev;
        }
    }
}

string src = nodes[0];
long part1 = 0;
for (int i = 1; i < nodes.Count; i++)
{
    var (cutSize, groupA) = MaxFlowAndReachable(src, nodes[i]);
    if (cutSize == 3)
    {
        part1 = (long)groupA * (nodes.Count - groupA);
        break;
    }
}

Console.WriteLine($"Part 1: {part1}");