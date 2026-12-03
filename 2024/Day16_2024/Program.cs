using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day16_2024.txt";

var grid = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;
(int dr, int dc)[] dirs = [(0, 1), (1, 0), (0, -1), (-1, 0)];

int sr = 0, sc = 0, er = 0, ec = 0;
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (grid[r][c] == 'S') { sr = r; sc = c; }
        else if (grid[r][c] == 'E') { er = r; ec = c; }
    }
}

var start = (r: sr, c: sc, d: 0);
var dist = new Dictionary<(int r, int c, int d), int> { [start] = 0 };
var parents = new Dictionary<(int r, int c, int d), List<(int r, int c, int d)>>();
var pq = new PriorityQueue<(int r, int c, int d), int>();
pq.Enqueue(start, 0);

void TryRelax((int r, int c, int d) cur, (int r, int c, int d) nxt, int newCost)
{
    if (!dist.TryGetValue(nxt, out int old) || newCost < old)
    {
        dist[nxt] = newCost;
        parents[nxt] = [cur];
        pq.Enqueue(nxt, newCost);
    }
    else if (newCost == old)
    {
        parents[nxt].Add(cur);
    }
}

while (pq.TryDequeue(out var cur, out int cost))
{
    if (dist.TryGetValue(cur, out int bestKnown) && cost > bestKnown) continue;

    var (dr, dc) = dirs[cur.d];
    int nr = cur.r + dr;
    int nc = cur.c + dc;
    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != '#')
    {
        TryRelax(cur, (nr, nc, cur.d), cost + 1);
    }

    int leftD = (cur.d + 3) % 4;
    int rightD = (cur.d + 1) % 4;
    TryRelax(cur, (cur.r, cur.c, leftD), cost + 1000);
    TryRelax(cur, (cur.r, cur.c, rightD), cost + 1000);
}

var endStates = Enumerable.Range(0, 4)
    .Select(d => (r: er, c: ec, d))
    .Where(s => dist.ContainsKey(s))
    .ToList();

int bestCost = endStates.Min(s => dist[s]);

var bestTiles = new HashSet<(int r, int c)>();
var visited = new HashSet<(int r, int c, int d)>();
var queue = new Queue<(int r, int c, int d)>(endStates.Where(s => dist[s] == bestCost));

while (queue.Count > 0)
{
    var st = queue.Dequeue();
    if (!visited.Add(st)) continue;
    bestTiles.Add((st.r, st.c));

    if (parents.TryGetValue(st, out var prevs))
    {
        foreach (var p in prevs)
        {
            if (!visited.Contains(p)) queue.Enqueue(p);
        }
    }
}

Console.WriteLine($"Part 1: {bestCost}");
Console.WriteLine($"Part 2: {bestTiles.Count}");