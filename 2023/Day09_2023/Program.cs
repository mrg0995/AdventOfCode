using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day09_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var histories = lines
    .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray())
    .ToList();

long Extrapolate(long[] seq, bool backwards)
{
    var rows = new List<long[]> { (long[])seq.Clone() };
    while (rows[^1].Any(v => v != 0))
    {
        var prev = rows[^1];
        var next = new long[prev.Length - 1];
        for (int i = 0; i < next.Length; i++)
            next[i] = prev[i + 1] - prev[i];
        rows.Add(next);
    }

    long val = 0;
    for (int r = rows.Count - 1; r >= 0; r--)
    {
        val = backwards ? rows[r][0] - val : rows[r][^1] + val;
    }
    return val;
}

long part1 = histories.Sum(h => Extrapolate(h, false));
long part2 = histories.Sum(h => Extrapolate(h, true));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");