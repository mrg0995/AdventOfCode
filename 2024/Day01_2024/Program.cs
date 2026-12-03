using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day01_2024.txt";

var left = new List<int>();
var right = new List<int>();

foreach (var line in File.ReadLines(inputFile))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    left.Add(int.Parse(parts[0]));
    right.Add(int.Parse(parts[1]));
}

left.Sort();
right.Sort();

long part1 = left.Zip(right, (a, b) => Math.Abs((long)a - b)).Sum();

var counts = new Dictionary<int, int>();
foreach (var r in right)
{
    counts[r] = counts.GetValueOrDefault(r) + 1;
}

long part2 = left.Sum(x => (long)x * counts.GetValueOrDefault(x));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");