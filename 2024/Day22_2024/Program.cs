using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day22_2024.txt";
const long mod = 16777216L;

static long NextSecret(long s)
{
    s = ((s * 64L) ^ s) % mod;
    s = ((s / 32L) ^ s) % mod;
    s = ((s * 2048L) ^ s) % mod;
    return s;
}

var initialSecrets = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .Select(long.Parse)
    .ToList();

long part1 = 0;
var seqTotals = new Dictionary<(int, int, int, int), long>();
int[] prices = new int[2001];

foreach (long init in initialSecrets)
{
    long s = init;
    prices[0] = (int)(s % 10);
    for (int step = 1; step <= 2000; step++)
    {
        s = NextSecret(s);
        prices[step] = (int)(s % 10);
    }
    part1 += s;

    var seen = new HashSet<(int, int, int, int)>();
    for (int i = 1; i <= 2000 - 3; i++)
    {
        var quad = (
            prices[i] - prices[i - 1],
            prices[i + 1] - prices[i],
            prices[i + 2] - prices[i + 1],
            prices[i + 3] - prices[i + 2]
        );
        if (seen.Add(quad))
        {
            seqTotals[quad] = seqTotals.GetValueOrDefault(quad) + prices[i + 3];
        }
    }
}

long part2 = seqTotals.Count > 0 ? seqTotals.Values.Max() : 0;

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");