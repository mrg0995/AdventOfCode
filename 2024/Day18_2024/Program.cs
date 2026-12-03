using System;
using System.Collections.Generic;
using System.IO;

const string inputFile = "Day18_2024.txt";
const int size = 71;
const int firstBytes = 1024;

var falling = new List<(int X, int Y)>();
foreach (var line in File.ReadLines(inputFile))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Split(',');
    falling.Add((int.Parse(parts[0]), int.Parse(parts[1])));
}

int? ShortestPath(int blockedCount)
{
    var corrupted = new HashSet<(int X, int Y)>();
    for (int i = 0; i < blockedCount && i < falling.Count; i++)
    {
        corrupted.Add(falling[i]);
    }

    var start = (X: 0, Y: 0);
    var goal = (X: size - 1, Y: size - 1);
    if (corrupted.Contains(start) || corrupted.Contains(goal)) return null;

    var queue = new Queue<(int X, int Y, int Dist)>();
    var seen = new HashSet<(int X, int Y)> { start };
    queue.Enqueue((0, 0, 0));

    (int dx, int dy)[] dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    while (queue.Count > 0)
    {
        var (x, y, dist) = queue.Dequeue();
        if (x == goal.X && y == goal.Y) return dist;

        foreach (var (dx, dy) in dirs)
        {
            int nx = x + dx;
            int ny = y + dy;
            var next = (nx, ny);
            if (nx >= 0 && nx < size && ny >= 0 && ny < size &&
                !corrupted.Contains(next) && seen.Add(next))
            {
                queue.Enqueue((nx, ny, dist + 1));
            }
        }
    }

    return null;
}

int? part1 = ShortestPath(firstBytes);

int lo = Math.Min(firstBytes, falling.Count);
int hi = falling.Count;
while (lo < hi)
{
    int mid = lo + (hi - lo) / 2;
    if (ShortestPath(mid).HasValue) lo = mid + 1;
    else hi = mid;
}

var blocker = falling[lo - 1];
string part2 = $"{blocker.X},{blocker.Y}";

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");