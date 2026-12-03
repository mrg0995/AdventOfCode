using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day08_2024.txt";

var grid = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

var antennas = new Dictionary<char, List<(int r, int c)>>();
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        char ch = grid[r][c];
        if (ch == '.') continue;
        if (!antennas.TryGetValue(ch, out var list))
        {
            list = new List<(int r, int c)>();
            antennas[ch] = list;
        }
        list.Add((r, c));
    }
}

bool InBounds(int r, int c) => r >= 0 && r < rows && c >= 0 && c < cols;

var antinodesP1 = new HashSet<(int r, int c)>();
var antinodesP2 = new HashSet<(int r, int c)>();

foreach (var coords in antennas.Values)
{
    for (int i = 0; i < coords.Count; i++)
    {
        for (int j = i + 1; j < coords.Count; j++)
        {
            var (r1, c1) = coords[i];
            var (r2, c2) = coords[j];
            int dr = r2 - r1;
            int dc = c2 - c1;

            var a1 = (r1 - dr, c1 - dc);
            var a2 = (r2 + dr, c2 + dc);
            if (InBounds(a1.Item1, a1.Item2)) antinodesP1.Add(a1);
            if (InBounds(a2.Item1, a2.Item2)) antinodesP1.Add(a2);

            int k = 0;
            while (InBounds(r1 - k * dr, c1 - k * dc))
            {
                antinodesP2.Add((r1 - k * dr, c1 - k * dc));
                k++;
            }

            k = 0;
            while (InBounds(r2 + k * dr, c2 + k * dc))
            {
                antinodesP2.Add((r2 + k * dr, c2 + k * dc));
                k++;
            }
        }
    }
}

Console.WriteLine($"Part 1: {antinodesP1.Count}");
Console.WriteLine($"Part 2: {antinodesP2.Count}");