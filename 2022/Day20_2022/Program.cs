using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static long Mix(long[] values, int rounds)
{
    int n = values.Length;
    var list = new List<(int OrigIdx, long Val)>(n);
    for (int i = 0; i < n; i++) list.Add((i, values[i]));

    for (int r = 0; r < rounds; r++)
    {
        for (int origIdx = 0; origIdx < n; origIdx++)
        {
            long val = values[origIdx];
            if (val == 0) continue;

            int curPos = list.FindIndex(item => item.OrigIdx == origIdx);
            var item = list[curPos];
            list.RemoveAt(curPos);

            long mod = n - 1;
            long rawNew = (curPos + val) % mod;
            if (rawNew < 0) rawNew += mod;
            list.Insert((int)rawNew, item);
        }
    }

    int zeroPos = list.FindIndex(item => item.Val == 0);
    return list[(zeroPos + 1000) % n].Val
         + list[(zeroPos + 2000) % n].Val
         + list[(zeroPos + 3000) % n].Val;
}

long[] nums = File.ReadAllLines("Day20_2022.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => long.Parse(l.Trim()))
    .ToArray();

long part1 = Mix(nums, 1);
const long key = 811589153L;
long[] scaled = nums.Select(x => x * key).ToArray();
long part2 = Mix(scaled, 10);

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");