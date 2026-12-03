using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day05_2024.txt";

string raw = File.ReadAllText(inputFile).Replace("\r\n", "\n").Trim();
var blocks = raw.Split("\n\n");

var afterMap = new Dictionary<int, HashSet<int>>();
foreach (var line in blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var parts = line.Split('|');
    int a = int.Parse(parts[0]);
    int b = int.Parse(parts[1]);
    if (!afterMap.TryGetValue(a, out var set))
    {
        set = new HashSet<int>();
        afterMap[a] = set;
    }
    set.Add(b);
}

bool IsOrdered(List<int> update)
{
    for (int i = 0; i < update.Count; i++)
    {
        for (int j = i + 1; j < update.Count; j++)
        {
            if (afterMap.TryGetValue(update[j], out var set) && set.Contains(update[i]))
                return false;
        }
    }
    return true;
}

int ComparePages(int x, int y)
{
    if (afterMap.TryGetValue(x, out var afterX) && afterX.Contains(y)) return -1;
    if (afterMap.TryGetValue(y, out var afterY) && afterY.Contains(x)) return 1;
    return 0;
}

var updates = blocks[1]
    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(l => l.Split(',').Select(int.Parse).ToList())
    .ToList();

long part1 = 0;
long part2 = 0;

foreach (var u in updates)
{
    if (IsOrdered(u))
    {
        part1 += u[u.Count / 2];
    }
    else
    {
        var fixedList = u.OrderBy(x => x, Comparer<int>.Create(ComparePages)).ToList();
        part2 += fixedList[fixedList.Count / 2];
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");