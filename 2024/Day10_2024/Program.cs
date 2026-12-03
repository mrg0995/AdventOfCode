using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day10_2024.txt";

var lines = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
int[,] grid = new int[rows, cols];

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        grid[r, c] = lines[r][c] - '0';
    }
}

(int dr, int dc)[] dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)];

(int score, int rating) EvaluateTrailhead(int sr, int sc)
{
    var nines = new HashSet<(int r, int c)>();
    var memo = new Dictionary<(int r, int c), int>();

    int Dfs(int r, int c)
    {
        int h = grid[r, c];
        if (h == 9)
        {
            nines.Add((r, c));
            return 1;
        }
        if (memo.TryGetValue((r, c), out int cached)) return cached;

        int paths = 0;
        foreach (var (dr, dc) in dirs)
        {
            int nr = r + dr;
            int nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr, nc] == h + 1)
            {
                paths += Dfs(nr, nc);
            }
        }

        memo[(r, c)] = paths;
        return paths;
    }

    int rating = Dfs(sr, sc);
    return (nines.Count, rating);
}

long part1 = 0;
long part2 = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (grid[r, c] == 0)
        {
            var (score, rating) = EvaluateTrailhead(r, c);
            part1 += score;
            part2 += rating;
        }
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");