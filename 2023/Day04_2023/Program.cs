using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day04_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var matches = new int[lines.Length];
for (int i = 0; i < lines.Length; i++)
{
    var numsPart = lines[i].Split(':', 2)[1];
    var halves = numsPart.Split('|', 2);
    var winning = halves[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
    var mine = halves[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
    matches[i] = mine.Count(winning.Contains);
}

long part1 = 0;
foreach (int m in matches)
{
    if (m > 0) part1 += 1L << (m - 1);
}

var counts = Enumerable.Repeat(1L, matches.Length).ToArray();
for (int i = 0; i < matches.Length; i++)
{
    for (int j = i + 1; j < Math.Min(matches.Length, i + 1 + matches[i]); j++)
    {
        counts[j] += counts[i];
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {counts.Sum()}");