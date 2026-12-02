using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

var rates = new Dictionary<string, int>();
var graph = new Dictionary<string, List<string>>();

var rx = new Regex(@"Valve ([A-Z]{2}) has flow rate=(\d+); tunnels? leads? to valves? (.+)");
foreach (var rawLine in File.ReadAllLines("Day16_2022.txt"))
{
    var line = rawLine.Trim();
    if (string.IsNullOrEmpty(line)) continue;
    var m = rx.Match(line);
    if (!m.Success) continue;

    string v = m.Groups[1].Value;
    int rate = int.Parse(m.Groups[2].Value);
    var targets = m.Groups[3].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    rates[v] = rate;
    graph[v] = targets;
}

var useful = rates.Where(kv => kv.Value > 0).Select(kv => kv.Key).OrderBy(k => k).ToList();
int n = useful.Count;
var usefulIdx = useful.Select((v, i) => (v, i)).ToDictionary(x => x.v, x => x.i);

static Dictionary<string, int> ShortestPaths(Dictionary<string, List<string>> g, string start)
{
    var dist = new Dictionary<string, int> { [start] = 0 };
    var q = new Queue<string>();
    q.Enqueue(start);
    while (q.Count > 0)
    {
        var cur = q.Dequeue();
        foreach (var nxt in g[cur])
        {
            if (!dist.ContainsKey(nxt))
            {
                dist[nxt] = dist[cur] + 1;
                q.Enqueue(nxt);
            }
        }
    }
    return dist;
}

var allNodes = new List<string> { "AA" };
allNodes.AddRange(useful);
var sp = allNodes.ToDictionary(u => u, u => ShortestPaths(graph, u));

var memoSolo = new Dictionary<(string Cur, int Time, int Mask), int>();

int DfsSolo(string cur, int timeLeft, int mask)
{
    var key = (cur, timeLeft, mask);
    if (memoSolo.TryGetValue(key, out int cached)) return cached;

    int best = 0;
    for (int i = 0; i < n; i++)
    {
        int bit = 1 << i;
        if ((mask & bit) != 0) continue;
        string nxt = useful[i];
        int cost = sp[cur][nxt] + 1;
        if (timeLeft > cost)
        {
            int rem = timeLeft - cost;
            int gain = rates[nxt] * rem + DfsSolo(nxt, rem, mask | bit);
            if (gain > best) best = gain;
        }
    }

    memoSolo[key] = best;
    return best;
}

int part1 = DfsSolo("AA", 30, 0);

var bestByMask = new Dictionary<int, int>();

void DfsCollect(string cur, int timeLeft, int mask, int acc)
{
    if (!bestByMask.TryGetValue(mask, out int prev) || acc > prev)
        bestByMask[mask] = acc;

    for (int i = 0; i < n; i++)
    {
        int bit = 1 << i;
        if ((mask & bit) != 0) continue;
        string nxt = useful[i];
        int cost = sp[cur][nxt] + 1;
        if (timeLeft > cost)
        {
            int rem = timeLeft - cost;
            DfsCollect(nxt, rem, mask | bit, acc + rates[nxt] * rem);
        }
    }
}

DfsCollect("AA", 26, 0, 0);

var entries = bestByMask.ToList();
int part2 = 0;
for (int i = 0; i < entries.Count; i++)
{
    for (int j = i; j < entries.Count; j++)
    {
        if ((entries[i].Key & entries[j].Key) == 0)
        {
            int sum = entries[i].Value + entries[j].Value;
            if (sum > part2) part2 = sum;
        }
    }
}

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");