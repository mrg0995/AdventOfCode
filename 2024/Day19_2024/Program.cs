using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day19_2024.txt";

string raw = File.ReadAllText(inputFile).Replace("\r\n", "\n").Trim();
var blocks = raw.Split("\n\n");

var patterns = blocks[0]
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .ToHashSet();

var designs = blocks[1]
    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

int maxPatLen = patterns.Count > 0 ? patterns.Max(p => p.Length) : 0;

long CountWays(string design)
{
    int n = design.Length;
    var memo = new Dictionary<int, long>();

    long Dfs(int idx)
    {
        if (idx == n) return 1L;
        if (memo.TryGetValue(idx, out long cached)) return cached;

        long total = 0L;
        int limit = Math.Min(maxPatLen, n - idx);
        for (int len = 1; len <= limit; len++)
        {
            if (patterns.Contains(design.Substring(idx, len)))
            {
                total += Dfs(idx + len);
            }
        }

        memo[idx] = total;
        return total;
    }

    return Dfs(0);
}

long part1 = 0;
long part2 = 0;

foreach (var d in designs)
{
    long ways = CountWays(d);
    if (ways > 0) part1++;
    part2 += ways;
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");