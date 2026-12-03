using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day10_2023.txt";
string[] grid = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

(int R, int C) start = (0, 0);
for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        if (grid[r][c] == 'S') start = (r, c);

var dirs = new (int Dr, int Dc, HashSet<char> Accepts)[]
{
    (-1, 0, new() { '|', '7', 'F' }),
    (1, 0, new() { '|', 'L', 'J' }),
    (0, -1, new() { '-', 'L', 'F' }),
    (0, 1, new() { '-', 'J', '7' }),
};

var canExit = new Dictionary<char, (int Dr, int Dc)[]>
{
    ['|'] = new[] { (-1, 0), (1, 0) },
    ['-'] = new[] { (0, -1), (0, 1) },
    ['L'] = new[] { (-1, 0), (0, 1) },
    ['J'] = new[] { (-1, 0), (0, -1) },
    ['7'] = new[] { (1, 0), (0, -1) },
    ['F'] = new[] { (1, 0), (0, 1) },
};

var loop = new List<(int R, int C)>();

foreach (var (dr, dc, accepts) in dirs)
{
    int nr = start.R + dr, nc = start.C + dc;
    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && accepts.Contains(grid[nr][nc]))
    {
        var path = new List<(int R, int C)> { start, (nr, nc) };
        var prev = start;
        var cur = (nr, nc);

        while (cur != start)
        {
            char ch = grid[cur.R][cur.C];
            (int R, int C)? nxt = null;
            foreach (var (ddr, ddc) in canExit[ch])
            {
                var cand = (cur.R + ddr, cur.C + ddc);
                if (cand != prev)
                {
                    nxt = cand;
                    break;
                }
            }
            if (!nxt.HasValue) break;
            prev = cur;
            cur = nxt.Value;
            if (cur != start) path.Add(cur);
        }

        if (cur == start)
        {
            loop = path;
            break;
        }
    }
}

int part1 = loop.Count / 2;

long area2 = 0;
int n = loop.Count;
for (int i = 0; i < n; i++)
{
    var p1 = loop[i];
    var p2 = loop[(i + 1) % n];
    area2 += (long)p1.C * p2.R - (long)p2.C * p1.R;
}
double area = Math.Abs(area2) / 2.0;
long part2 = (long)(area - n / 2.0 + 1);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");