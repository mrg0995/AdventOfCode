using System;
using System.IO;

int part1 = 0;
int part2 = 0;

foreach (var line in File.ReadAllLines("Day04_2022.txt"))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var pairs = line.Split(',');
    var a = pairs[0].Split('-');
    var b = pairs[1].Split('-');

    int a1 = int.Parse(a[0]), a2 = int.Parse(a[1]);
    int b1 = int.Parse(b[0]), b2 = int.Parse(b[1]);

    if ((a1 <= b1 && a2 >= b2) || (b1 <= a1 && b2 >= a2))
        part1++;

    if (Math.Max(a1, b1) <= Math.Min(a2, b2))
        part2++;
}

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");