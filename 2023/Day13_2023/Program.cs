using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day13_2023.txt";
string raw = File.ReadAllText(inputPath).Replace("\r\n", "\n").Trim();
var blocks = raw.Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
    .Select(b => b.Split('\n', StringSplitOptions.RemoveEmptyEntries))
    .ToList();

int FindSummary(string[] grid, int targetSmudges)
{
    int rows = grid.Length;
    int cols = grid[0].Length;

    for (int r = 1; r < rows; r++)
    {
        int mismatches = 0;
        int top = r - 1, bot = r;
        while (top >= 0 && bot < rows)
        {
            for (int c = 0; c < cols; c++)
                if (grid[top][c] != grid[bot][c]) mismatches++;
            top--;
            bot++;
        }
        if (mismatches == targetSmudges) return 100 * r;
    }

    for (int c = 1; c < cols; c++)
    {
        int mismatches = 0;
        int left = c - 1, right = c;
        while (left >= 0 && right < cols)
        {
            for (int r = 0; r < rows; r++)
                if (grid[r][left] != grid[r][right]) mismatches++;
            left--;
            right++;
        }
        if (mismatches == targetSmudges) return c;
    }

    return 0;
}

long part1 = blocks.Sum(b => FindSummary(b, 0));
long part2 = blocks.Sum(b => FindSummary(b, 1));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");