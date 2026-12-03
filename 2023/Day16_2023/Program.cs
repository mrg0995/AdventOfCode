using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day16_2023.txt";
string[] grid = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

int EnergizedCount(int startR, int startC, int dr, int dc)
{
    var seen = new HashSet<(int R, int C, int Dr, int Dc)>();
    var q = new Queue<(int R, int C, int Dr, int Dc)>();
    q.Enqueue((startR, startC, dr, dc));

    while (q.Count > 0)
    {
        var (r, c, dR, dC) = q.Dequeue();
        int nr = r + dR, nc = c + dC;
        if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;

        char ch = grid[nr][nc];
        Span<(int Dr, int Dc)> nextDirs = stackalloc (int, int)[2];
        int count = 0;

        if (ch == '.' || (ch == '-' && dR == 0) || (ch == '|' && dC == 0))
            nextDirs[count++] = (dR, dC);
        else if (ch == '/')
            nextDirs[count++] = (-dC, -dR);
        else if (ch == '\\')
            nextDirs[count++] = (dC, dR);
        else if (ch == '|')
        {
            nextDirs[count++] = (-1, 0);
            nextDirs[count++] = (1, 0);
        }
        else if (ch == '-')
        {
            nextDirs[count++] = (0, -1);
            nextDirs[count++] = (0, 1);
        }

        for (int i = 0; i < count; i++)
        {
            var state = (nr, nc, nextDirs[i].Dr, nextDirs[i].Dc);
            if (seen.Add(state)) q.Enqueue(state);
        }
    }

    return seen.Select(s => (s.R, s.C)).Distinct().Count();
}

int part1 = EnergizedCount(0, -1, 0, 1);

int part2 = 0;
for (int r = 0; r < rows; r++)
{
    part2 = Math.Max(part2, EnergizedCount(r, -1, 0, 1));
    part2 = Math.Max(part2, EnergizedCount(r, cols, 0, -1));
}
for (int c = 0; c < cols; c++)
{
    part2 = Math.Max(part2, EnergizedCount(-1, c, 1, 0));
    part2 = Math.Max(part2, EnergizedCount(rows, c, -1, 0));
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");