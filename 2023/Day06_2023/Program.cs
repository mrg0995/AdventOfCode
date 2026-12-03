using System;
using System.IO;
using System.Linq;

string inputPath = "Day06_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

long WaysToBeat(long t, long d)
{
    double disc = (double)t * t - 4.0 * d;
    if (disc <= 0) return 0;
    double sqrtD = Math.Sqrt(disc);
    long lo = (long)Math.Floor((t - sqrtD) / 2.0) + 1;
    long hi = (long)Math.Ceiling((t + sqrtD) / 2.0) - 1;
    return Math.Max(0, hi - lo + 1);
}

var times = lines[0].Split(':', 2)[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray();
var dists = lines[1].Split(':', 2)[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray();

long part1 = 1;
for (int i = 0; i < times.Length; i++)
{
    part1 *= WaysToBeat(times[i], dists[i]);
}

long t2 = long.Parse(string.Concat(lines[0].Split(':', 2)[1].Split(' ', StringSplitOptions.RemoveEmptyEntries)));
long d2 = long.Parse(string.Concat(lines[1].Split(':', 2)[1].Split(' ', StringSplitOptions.RemoveEmptyEntries)));
long part2 = WaysToBeat(t2, d2);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");