using System.IO;

var depths = File.ReadAllLines("Day01_2021.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => int.Parse(l.Trim()))
    .ToArray();

int part1 = 0;
for (int i = 1; i < depths.Length; i++)
{
    if (depths[i] > depths[i - 1]) part1++;
}

int part2 = 0;
int prevSum = depths[0] + depths[1] + depths[2];
for (int i = 1; i <= depths.Length - 3; i++)
{
    int currSum = depths[i] + depths[i + 1] + depths[i + 2];
    if (currSum > prevSum) part2++;
    prevSum = currSum;
}

Console.WriteLine($"Day 1 - Part 1: {part1}");
Console.WriteLine($"Day 1 - Part 2: {part2}");