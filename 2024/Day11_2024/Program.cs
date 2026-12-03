using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day11_2024.txt";

var counts = new Dictionary<long, long>();
foreach (var tok in File.ReadAllText(inputFile).Split((char[])null!, StringSplitOptions.RemoveEmptyEntries))
{
    long v = long.Parse(tok);
    counts[v] = counts.GetValueOrDefault(v) + 1;
}

Dictionary<long, long> Blink(Dictionary<long, long> src)
{
    var dst = new Dictionary<long, long>();
    void Add(long key, long amount) => dst[key] = dst.GetValueOrDefault(key) + amount;

    foreach (var (val, cnt) in src)
    {
        if (val == 0)
        {
            Add(1, cnt);
        }
        else
        {
            string s = val.ToString();
            if (s.Length % 2 == 0)
            {
                int mid = s.Length / 2;
                Add(long.Parse(s[..mid]), cnt);
                Add(long.Parse(s[mid..]), cnt);
            }
            else
            {
                Add(val * 2024, cnt);
            }
        }
    }
    return dst;
}

for (int i = 0; i < 25; i++) counts = Blink(counts);
long part1 = counts.Values.Sum();

for (int i = 0; i < 50; i++) counts = Blink(counts);
long part2 = counts.Values.Sum();

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");