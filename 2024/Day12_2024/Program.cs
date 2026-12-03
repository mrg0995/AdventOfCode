using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day12_2024.txt";

var grid = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;
(int dr, int dc)[] dirs = [(-1, 0), (0, 1), (1, 0), (0, -1)];

var visited = new HashSet<(int r, int c)>();
long part1 = 0;
long part2 = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (visited.Contains((r, c))) continue;

        char plant = grid[r][c];
        var region = new HashSet<(int r, int c)>();
        var queue = new Queue<(int r, int c)>();
        visited.Add((r, c));
        queue.Enqueue((r, c));

        while (queue.Count > 0)
        {
            var (cr, cc) = queue.Dequeue();
            region.Add((cr, cc));

            foreach (var (dr, dc) in dirs)
            {
                int nr = cr + dr;
                int nc = cc + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols &&
                    grid[nr][nc] == plant && visited.Add((nr, nc)))
                {
                    queue.Enqueue((nr, nc));
                }
            }
        }

        long area = region.Count;
        long perimeter = 0;
        long corners = 0;

        foreach (var (cr, cc) in region)
        {
            foreach (var (dr, dc) in dirs)
            {
                if (!region.Contains((cr + dr, cc + dc))) perimeter++;
            }

            for (int i = 0; i < 4; i++)
            {
                var (dr1, dc1) = dirs[i];
                var (dr2, dc2) = dirs[(i + 1) % 4];
                bool s1 = region.Contains((cr + dr1, cc + dc1));
                bool s2 = region.Contains((cr + dr2, cc + dc2));
                bool diag = region.Contains((cr + dr1 + dr2, cc + dc1 + dc2));

                if (!s1 && !s2) corners++;
                else if (s1 && s2 && !diag) corners++;
            }
        }

        part1 += area * perimeter;
        part2 += area * corners;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");