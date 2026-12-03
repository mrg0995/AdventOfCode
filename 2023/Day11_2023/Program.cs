using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day11_2023.txt";
string[] grid = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = grid.Length;
int cols = grid[0].Length;

var emptyRows = Enumerable.Range(0, rows).Where(r => Enumerable.Range(0, cols).All(c => grid[r][c] == '.')).ToList();
var emptyCols = Enumerable.Range(0, cols).Where(c => Enumerable.Range(0, rows).All(r => grid[r][c] == '.')).ToList();

var galaxies = new List<(int R, int C)>();
for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        if (grid[r][c] == '#') galaxies.Add((r, c));

long TotalDistance(long factor)
{
    var expanded = new List<(long R, long C)>(galaxies.Count);
    foreach (var (gr, gc) in galaxies)
    {
        long extraR = emptyRows.Count(er => er < gr) * (factor - 1);
        long extraC = emptyCols.Count(ec => ec < gc) * (factor - 1);
        expanded.Add((gr + extraR, gc + extraC));
    }

    long sum = 0;
    for (int i = 0; i < expanded.Count; i++)
    {
        for (int j = i + 1; j < expanded.Count; j++)
        {
            sum += Math.Abs(expanded[i].R - expanded[j].R) + Math.Abs(expanded[i].C - expanded[j].C);
        }
    }
    return sum;
}

Console.WriteLine($"Part 1: {TotalDistance(2)}");
Console.WriteLine($"Part 2: {TotalDistance(1_000_000)}");