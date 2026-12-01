using System.IO;

int[] initial = File.ReadAllText("Day06_2021.txt")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(int.Parse)
    .ToArray();

long SimulateDays(int days)
{
    long[] counts = new long[9];
    foreach (int timer in initial) counts[timer]++;

    for (int d = 0; d < days; d++)
    {
        long spawning = counts[0];
        for (int age = 0; age < 8; age++) counts[age] = counts[age + 1];
        counts[6] += spawning;
        counts[8] = spawning;
    }
    return counts.Sum();
}

Console.WriteLine($"Day 6 - Part 1: {SimulateDays(80)}");
Console.WriteLine($"Day 6 - Part 2: {SimulateDays(256)}");