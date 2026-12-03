using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day20_2024.txt";

var grid = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;
int sr = 0, sc = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (grid[r][c] == 'S') { sr = r; sc = c; }
    }
}

var dist = new Dictionary<(int r, int c), int> { [(sr, sc)] = 0 };
var queue = new Queue<(int r, int c)>();
queue.Enqueue((sr, sc));

(int dr, int dc)[] dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];

while (queue.Count > 0)
{
    var (r, c) = queue.Dequeue();
    int curD = dist[(r, c)];
    foreach (var (dr, dc) in dirs)
    {
        int nr = r + dr;
        int nc = c + dc;
        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols &&
            grid[nr][nc] != '#' && !dist.ContainsKey((nr, nc)))
        {
            dist[(nr, nc)] = curD + 1;
            queue.Enqueue((nr, nc));
        }
    }
}

var cells = dist.Keys.ToList();

long CountCheats(int maxCheatDist, int minSaving)
{
    long count = 0;
    for (int i = 0; i < cells.Count; i++)
    {
        var (r1, c1) = cells[i];
        int d1 = dist[(r1, c1)];
        for (int j = 0; j < cells.Count; j++)
        {
            if (i == j) continue;
            var (r2, c2) = cells[j];
            int manhattan = Math.Abs(r1 - r2) + Math.Abs(c1 - c2);
            if (manhattan <= maxCheatDist)
            {
                int d2 = dist[(r2, c2)];
                int saving = d2 - (d1 + manhattan);
                if (saving >= minSaving) count++;
            }
        }
    }
    return count;
}

long part1 = CountCheats(2, 100);
long part2 = CountCheats(20, 100);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");