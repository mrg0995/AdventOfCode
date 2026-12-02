using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

var sizes = new Dictionary<string, long> { ["/"] = 0 };
var stack = new List<string>();

foreach (var rawLine in File.ReadAllLines("Day07_2022.txt"))
{
    var line = rawLine.Trim();
    if (string.IsNullOrEmpty(line)) continue;

    if (line == "$ cd /")
    {
        stack.Clear();
        stack.Add("/");
    }
    else if (line == "$ cd ..")
    {
        if (stack.Count > 1)
            stack.RemoveAt(stack.Count - 1);
    }
    else if (line.StartsWith("$ cd "))
    {
        var name = line[5..].Trim();
        var parent = stack[^1];
        var full = parent == "/" ? $"/{name}" : $"{parent.TrimEnd('/')}/{name}";
        stack.Add(full);
        sizes.TryAdd(full, 0);
    }
    else if (line.StartsWith("$ ls") || line.StartsWith("dir "))
    {
        continue;
    }
    else
    {
        var spaceIdx = line.IndexOf(' ');
        long fileSize = long.Parse(line[..spaceIdx]);
        foreach (var dir in stack)
        {
            sizes[dir] = sizes.GetValueOrDefault(dir, 0) + fileSize;
        }
    }
}

long part1 = sizes.Values.Where(v => v <= 100_000).Sum();
long totalDisk = 70_000_000;
long requiredFree = 30_000_000;
long used = sizes.GetValueOrDefault("/", 0);
long needToFree = requiredFree - (totalDisk - used);
long part2 = sizes.Values.Where(v => v >= needToFree).Min();

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");