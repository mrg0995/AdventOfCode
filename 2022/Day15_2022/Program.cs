using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

static List<(int Sx, int Sy, int Bx, int By, int Dist)> ParseSensors(string path)
{
    var list = new List<(int, int, int, int, int)>();
    foreach (var line in File.ReadAllLines(path))
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var nums = Regex.Matches(line, @"-?\d+").Select(m => int.Parse(m.Value)).ToArray();
        int dist = Math.Abs(nums[0] - nums[2]) + Math.Abs(nums[1] - nums[3]);
        list.Add((nums[0], nums[1], nums[2], nums[3], dist));
    }
    return list;
}

static List<(long Lo, long Hi)> MergedAtRow(List<(int Sx, int Sy, int Bx, int By, int Dist)> sensors, long y)
{
    var ivs = new List<(long Lo, long Hi)>();
    foreach (var (sx, sy, _, _, dist) in sensors)
    {
        long rem = dist - Math.Abs((long)sy - y);
        if (rem >= 0)
            ivs.Add((sx - rem, sx + rem));
    }
    ivs.Sort((a, b) => a.Lo.CompareTo(b.Lo));

    var merged = new List<(long Lo, long Hi)>();
    foreach (var (lo, hi) in ivs)
    {
        if (merged.Count == 0 || lo > merged[^1].Hi + 1)
            merged.Add((lo, hi));
        else
            merged[^1] = (merged[^1].Lo, Math.Max(merged[^1].Hi, hi));
    }
    return merged;
}

static long Part1(List<(int Sx, int Sy, int Bx, int By, int Dist)> sensors, long y)
{
    var merged = MergedAtRow(sensors, y);
    long covered = merged.Sum(iv => iv.Hi - iv.Lo + 1);
    var beaconsOnRow = new HashSet<int>();
    foreach (var (_, _, bx, by, _) in sensors)
    {
        if (by == y && merged.Any(iv => iv.Lo <= bx && bx <= iv.Hi))
            beaconsOnRow.Add(bx);
    }
    return covered - beaconsOnRow.Count;
}

static long Part2(List<(int Sx, int Sy, int Bx, int By, int Dist)> sensors, long bound)
{
    var posLines = new HashSet<long>();
    var negLines = new HashSet<long>();
    foreach (var (sx, sy, _, _, dist) in sensors)
    {
        long d = dist + 1;
        posLines.Add((long)sy - sx + d);
        posLines.Add((long)sy - sx - d);
        negLines.Add((long)sx + sy + d);
        negLines.Add((long)sx + sy - d);
    }

    foreach (long p in posLines)
    {
        foreach (long n in negLines)
        {
            if (((n - p) & 1L) != 0) continue;
            long x = (n - p) / 2;
            long y = (n + p) / 2;
            if (x >= 0 && x <= bound && y >= 0 && y <= bound)
            {
                bool outsideAll = true;
                foreach (var (sx, sy, _, _, dist) in sensors)
                {
                    if (Math.Abs(x - sx) + Math.Abs(y - sy) <= dist)
                    {
                        outsideAll = false;
                        break;
                    }
                }
                if (outsideAll)
                    return x * 4_000_000L + y;
            }
        }
    }
    return -1;
}

var sensors = ParseSensors("Day15_2022.txt");
Console.WriteLine($"Part 1: {Part1(sensors, 2_000_000)} | Part 2: {Part2(sensors, 4_000_000)}");