using System.IO;

int[] positions = File.ReadAllText("Day07_2021.txt")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(int.Parse)
    .ToArray();

int lo = positions.Min();
int hi = positions.Max();

long part1 = long.MaxValue;
long part2 = long.MaxValue;

for (int target = lo; target <= hi; target++)
{
    long fuel1 = 0;
    long fuel2 = 0;
    foreach (int p in positions)
    {
        long dist = Math.Abs((long)p - target);
        fuel1 += dist;
        fuel2 += dist * (dist + 1) / 2;
    }
    if (fuel1 < part1) part1 = fuel1;
    if (fuel2 < part2) part2 = fuel2;
}

Console.WriteLine($"Day 7 - Part 1: {part1}");
Console.WriteLine($"Day 7 - Part 2: {part2}");