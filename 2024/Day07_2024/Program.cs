using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day07_2024.txt";

var equations = new List<(long Target, int[] Nums)>();

foreach (var line in File.ReadLines(inputFile))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var colonParts = line.Split(':', 2);
    long target = long.Parse(colonParts[0].Trim());
    int[] nums = colonParts[1]
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
        .Select(int.Parse)
        .ToArray();
    equations.Add((target, nums));
}

bool CanReach(long target, int[] nums, bool allowConcat)
{
    bool Dfs(int idx, long acc)
    {
        if (acc > target) return false;
        if (idx == nums.Length) return acc == target;

        long nxt = nums[idx];
        if (Dfs(idx + 1, acc + nxt)) return true;
        if (Dfs(idx + 1, acc * nxt)) return true;
        if (allowConcat)
        {
            long concat = long.Parse($"{acc}{nxt}");
            if (Dfs(idx + 1, concat)) return true;
        }
        return false;
    }

    return Dfs(1, nums[0]);
}

long part1 = equations.Where(e => CanReach(e.Target, e.Nums, false)).Sum(e => e.Target);
long part2 = equations.Where(e => CanReach(e.Target, e.Nums, true)).Sum(e => e.Target);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");