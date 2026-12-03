using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day02_2024.txt";

bool IsSafe(IReadOnlyList<int> levels)
{
    if (levels.Count < 2) return true;
    bool allInc = true;
    bool allDec = true;

    for (int i = 1; i < levels.Count; i++)
    {
        int diff = levels[i] - levels[i - 1];
        if (diff < 1 || diff > 3) allInc = false;
        if (diff > -1 || diff < -3) allDec = false;
    }

    return allInc || allDec;
}

bool IsSafeDampened(IReadOnlyList<int> levels)
{
    if (IsSafe(levels)) return true;

    for (int i = 0; i < levels.Count; i++)
    {
        var copy = new List<int>(levels.Count - 1);
        for (int j = 0; j < levels.Count; j++)
        {
            if (j != i) copy.Add(levels[j]);
        }
        if (IsSafe(copy)) return true;
    }

    return false;
}

var reports = File.ReadLines(inputFile)
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList())
    .ToList();

int part1 = reports.Count(IsSafe);
int part2 = reports.Count(IsSafeDampened);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");