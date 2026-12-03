using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day06_2024.txt";

var lines = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
char[,] grid = new char[rows, cols];

(int dr, int dc)[] dirs = [(-1, 0), (0, 1), (1, 0), (0, -1)];
int startR = 0, startC = 0, startD = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        char ch = lines[r][c];
        if (ch is '^' or '>' or 'v' or '<')
        {
            startR = r;
            startC = c;
            startD = ch switch { '^' => 0, '>' => 1, 'v' => 2, '<' => 3, _ => 0 };
            grid[r, c] = '.';
        }
        else
        {
            grid[r, c] = ch;
        }
    }
}

(HashSet<(int r, int c)> visitedCells, bool looped) Simulate((int r, int c)? extraObs)
{
    int r = startR, c = startC, d = startD;
    var visitedCells = new HashSet<(int r, int c)>();
    var visitedStates = new HashSet<(int r, int c, int d)>();

    while (r >= 0 && r < rows && c >= 0 && c < cols)
    {
        var state = (r, c, d);
        if (!visitedStates.Add(state))
        {
            return (visitedCells, true);
        }
        visitedCells.Add((r, c));

        var (dr, dc) = dirs[d];
        int nr = r + dr;
        int nc = c + dc;

        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols &&
            (grid[nr, nc] == '#' || (extraObs.HasValue && extraObs.Value == (nr, nc))))
        {
            d = (d + 1) % 4;
        }
        else
        {
            r = nr;
            c = nc;
        }
    }

    return (visitedCells, false);
}

var (pathCells, _) = Simulate(null);
int part1 = pathCells.Count;

int part2 = 0;
foreach (var obs in pathCells)
{
    if (obs == (startR, startC)) continue;
    var (_, looped) = Simulate(obs);
    if (looped) part2++;
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");