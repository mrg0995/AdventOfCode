using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

var raw = File.ReadAllText("Day01_2022.txt").Replace("\r\n", "\n");
var totals = new List<int>();

foreach (var block in raw.Trim().Split("\n\n"))
{
    int sum = block
        .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Sum(int.Parse);
    totals.Add(sum);
}

totals.Sort((a, b) => b.CompareTo(a));
int part1 = totals[0];
int part2 = totals.Take(3).Sum();

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");