using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day22_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var bricks = lines.Select(line =>
{
    var ab = line.Split('~');
    var p1 = ab[0].Split(',').Select(int.Parse).ToArray();
    var p2 = ab[1].Split(',').Select(int.Parse).ToArray();
    return new[]
    {
        Math.Min(p1[0], p2[0]), Math.Min(p1[1], p2[1]), Math.Min(p1[2], p2[2]),
        Math.Max(p1[0], p2[0]), Math.Max(p1[1], p2[1]), Math.Max(p1[2], p2[2])
    };
}).OrderBy(b => b[2]).ToList();

bool OverlapsXY(int[] a, int[] b) =>
    Math.Max(a[0], b[0]) <= Math.Min(a[3], b[3]) &&
    Math.Max(a[1], b[1]) <= Math.Min(a[4], b[4]);

for (int i = 0; i < bricks.Count; i++)
{
    int maxZ = 1;
    for (int j = 0; j < i; j++)
    {
        if (OverlapsXY(bricks[i], bricks[j]))
            maxZ = Math.Max(maxZ, bricks[j][5] + 1);
    }
    int dz = bricks[i][2] - maxZ;
    bricks[i][2] -= dz;
    bricks[i][5] -= dz;
}

bricks = bricks.OrderBy(b => b[2]).ToList();
int n = bricks.Count;
var supports = Enumerable.Range(0, n).Select(_ => new HashSet<int>()).ToArray();
var supportedBy = Enumerable.Range(0, n).Select(_ => new HashSet<int>()).ToArray();

for (int j = 0; j < n; j++)
{
    for (int i = 0; i < j; i++)
    {
        if (OverlapsXY(bricks[i], bricks[j]) && bricks[j][2] == bricks[i][5] + 1)
        {
            supports[i].Add(j);
            supportedBy[j].Add(i);
        }
    }
}

int part1 = Enumerable.Range(0, n).Count(i => supports[i].All(j => supportedBy[j].Count >= 2));

long part2 = 0;
for (int i = 0; i < n; i++)
{
    var q = new Queue<int>(supports[i].Where(j => supportedBy[j].Count == 1));
    var fallen = new HashSet<int>(q) { i };

    while (q.Count > 0)
    {
        int cur = q.Dequeue();
        foreach (int nxt in supports[cur])
        {
            if (!fallen.Contains(nxt) && supportedBy[nxt].IsSubsetOf(fallen))
            {
                fallen.Add(nxt);
                q.Enqueue(nxt);
            }
        }
    }
    part2 += fallen.Count - 1;
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");