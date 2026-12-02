using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

var lines = File.ReadAllLines("Day08_2022.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Trim())
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
var grid = new int[rows, cols];

for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        grid[r, c] = lines[r][c] - '0';

int visibleCount = 0;
long bestScenic = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        int h = grid[r, c];

        var up = new List<int>();
        for (int rr = r - 1; rr >= 0; rr--) up.Add(grid[rr, c]);

        var down = new List<int>();
        for (int rr = r + 1; rr < rows; rr++) down.Add(grid[rr, c]);

        var left = new List<int>();
        for (int cc = c - 1; cc >= 0; cc--) left.Add(grid[r, cc]);

        var right = new List<int>();
        for (int cc = c + 1; cc < cols; cc++) right.Add(grid[r, cc]);

        bool isVisible =
            r == 0 || c == 0 || r == rows - 1 || c == cols - 1 ||
            up.All(x => x < h) ||
            down.All(x => x < h) ||
            left.All(x => x < h) ||
            right.All(x => x < h);

        if (isVisible) visibleCount++;

        long score = 1;
        foreach (var ray in new[] { up, down, left, right })
        {
            long dist = 0;
            foreach (int x in ray)
            {
                dist++;
                if (x >= h) break;
            }
            score *= dist;
        }

        if (score > bestScenic) bestScenic = score;
    }
}

Console.WriteLine($"Part 1: {visibleCount} | Part 2: {bestScenic}");