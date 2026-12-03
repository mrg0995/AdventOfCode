using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day12_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var records = new List<(string Pat, int[] Groups)>();
foreach (var line in lines)
{
    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var grp = parts[1].Split(',').Select(int.Parse).ToArray();
    records.Add((parts[0], grp));
}

long CountArrangements(string pattern, int[] groups)
{
    var memo = new Dictionary<(int I, int GIdx, int CurLen), long>();

    long Dp(int i, int gIdx, int curLen)
    {
        if (i == pattern.Length)
        {
            if (gIdx == groups.Length && curLen == 0) return 1L;
            if (gIdx == groups.Length - 1 && curLen == groups[gIdx]) return 1L;
            return 0L;
        }

        var key = (i, gIdx, curLen);
        if (memo.TryGetValue(key, out long cached)) return cached;

        long ans = 0;
        char ch = pattern[i];

        if (ch == '.' || ch == '?')
        {
            if (curLen == 0)
                ans += Dp(i + 1, gIdx, 0);
            else if (gIdx < groups.Length && curLen == groups[gIdx])
                ans += Dp(i + 1, gIdx + 1, 0);
        }

        if (ch == '#' || ch == '?')
        {
            if (gIdx < groups.Length && curLen < groups[gIdx])
                ans += Dp(i + 1, gIdx, curLen + 1);
        }

        memo[key] = ans;
        return ans;
    }

    return Dp(0, 0, 0);
}

long part1 = records.Sum(r => CountArrangements(r.Pat, r.Groups));

long part2 = records.Sum(r =>
{
    string foldedPat = string.Join("?", Enumerable.Repeat(r.Pat, 5));
    int[] foldedGroups = Enumerable.Repeat(r.Groups, 5).SelectMany(x => x).ToArray();
    return CountArrangements(foldedPat, foldedGroups);
});

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");