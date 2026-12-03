using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day05_2023.txt";
string raw = File.ReadAllText(inputPath).Replace("\r\n", "\n").Trim();
string[] blocks = raw.Split("\n\n");

long[] seeds = blocks[0].Split(':', 2)[1]
    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .Select(long.Parse)
    .ToArray();

var maps = new List<List<(long Start, long End, long Delta)>>();
foreach (var block in blocks.Skip(1))
{
    var ranges = new List<(long Start, long End, long Delta)>();
    foreach (var line in block.Split('\n').Skip(1))
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var p = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray();
        ranges.Add((p[1], p[1] + p[2], p[0] - p[1]));
    }
    maps.Add(ranges);
}

long MapValue(long val, List<(long Start, long End, long Delta)> ranges)
{
    foreach (var r in ranges)
    {
        if (val >= r.Start && val < r.End)
            return val + r.Delta;
    }
    return val;
}

long part1 = seeds.Min(s =>
{
    long cur = s;
    foreach (var r in maps) cur = MapValue(cur, r);
    return cur;
});

List<(long Lo, long Hi)> MapIntervals(List<(long Lo, long Hi)> intervals, List<(long Start, long End, long Delta)> ranges)
{
    var result = new List<(long Lo, long Hi)>();
    var pending = new List<(long Lo, long Hi)>(intervals);

    foreach (var r in ranges)
    {
        var nextPending = new List<(long Lo, long Hi)>();
        foreach (var iv in pending)
        {
            if (iv.Hi <= r.Start || iv.Lo >= r.End)
            {
                nextPending.Add(iv);
            }
            else
            {
                if (iv.Lo < r.Start) nextPending.Add((iv.Lo, r.Start));
                if (iv.Hi > r.End) nextPending.Add((r.End, iv.Hi));
                long ovLo = Math.Max(iv.Lo, r.Start);
                long ovHi = Math.Min(iv.Hi, r.End);
                result.Add((ovLo + r.Delta, ovHi + r.Delta));
            }
        }
        pending = nextPending;
    }

    result.AddRange(pending);
    return result;
}

var currentIntervals = new List<(long Lo, long Hi)>();
for (int i = 0; i < seeds.Length; i += 2)
{
    currentIntervals.Add((seeds[i], seeds[i] + seeds[i + 1]));
}
foreach (var r in maps)
{
    currentIntervals = MapIntervals(currentIntervals, r);
}
long part2 = currentIntervals.Min(iv => iv.Lo);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");