using System;
using System.IO;
using System.Linq;

const string inputFile = "Day04_2024.txt";

var grid = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

(int dr, int dc)[] dirs =
[
    (-1, 0), (-1, 1), (0, 1), (1, 1),
    (1, 0), (1, -1), (0, -1), (-1, -1)
];
const string target = "XMAS";
int part1 = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (grid[r][c] != 'X') continue;
        foreach (var (dr, dc) in dirs)
        {
            bool ok = true;
            for (int k = 0; k < target.Length; k++)
            {
                int nr = r + dr * k;
                int nc = c + dc * k;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] != target[k])
                {
                    ok = false;
                    break;
                }
            }
            if (ok) part1++;
        }
    }
}

int part2 = 0;
for (int r = 1; r < rows - 1; r++)
{
    for (int c = 1; c < cols - 1; c++)
    {
        if (grid[r][c] != 'A') continue;
        char tl = grid[r - 1][c - 1], br = grid[r + 1][c + 1];
        char tr = grid[r - 1][c + 1], bl = grid[r + 1][c - 1];
        bool diag1 = (tl == 'M' && br == 'S') || (tl == 'S' && br == 'M');
        bool diag2 = (tr == 'M' && bl == 'S') || (tr == 'S' && bl == 'M');
        if (diag1 && diag2) part2++;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");