using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day21_2023.txt";
string[] grid = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

(int R, int C) start = (0, 0);
for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        if (grid[r][c] == 'S') start = (r, c);

int Mod(int a, int m) => ((a % m) + m) % m;

long ReachableInSteps(int maxSteps)
{
    var visited = new HashSet<(int R, int C)> { start };
    var q = new Queue<(int R, int C, int Dist)>();
    q.Enqueue((start.R, start.C, 0));

    int targetParity = maxSteps % 2;
    long count = 0;
    int[] dr = { -1, 1, 0, 0 };
    int[] dc = { 0, 0, -1, 1 };

    while (q.Count > 0)
    {
        var (r, c, dist) = q.Dequeue();
        if (dist % 2 == targetParity) count++;
        if (dist == maxSteps) continue;

        for (int i = 0; i < 4; i++)
        {
            int nr = r + dr[i], nc = c + dc[i];
            if (grid[Mod(nr, rows)][Mod(nc, cols)] != '#' && visited.Add((nr, nc)))
                q.Enqueue((nr, nc, dist + 1));
        }
    }
    return count;
}

long part1 = ReachableInSteps(64);

int n = rows;
int rem = 26501365 % n;
long y0 = ReachableInSteps(rem);
long y1 = ReachableInSteps(rem + n);
long y2 = ReachableInSteps(rem + 2 * n);

long cCoef = y0;
long aCoef = (y2 - 2 * y1 + y0) / 2;
long bCoef = y1 - y0 - aCoef;
long k = 26501365 / n;
long part2 = aCoef * k * k + bCoef * k + cCoef;

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");