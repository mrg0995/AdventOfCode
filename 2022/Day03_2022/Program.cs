using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static int Priority(char c) => c is >= 'a' and <= 'z'
    ? c - 'a' + 1
    : c - 'A' + 27;

var lines = File.ReadAllLines("Day03_2022.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Trim())
    .ToList();

int part1 = 0;
foreach (var line in lines)
{
    int mid = line.Length / 2;
    var left = line[..mid].ToHashSet();
    var right = line[mid..].ToHashSet();
    left.IntersectWith(right);
    part1 += Priority(left.First());
}

int part2 = 0;
for (int i = 0; i + 2 < lines.Count; i += 3)
{
    var badge = lines[i].ToHashSet();
    badge.IntersectWith(lines[i + 1]);
    badge.IntersectWith(lines[i + 2]);
    part2 += Priority(badge.First());
}

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");