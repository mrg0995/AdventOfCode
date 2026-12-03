using System;
using System.Collections.Generic;
using System.IO;

string inputPath = "Day01_2023.txt";
string[] lines = File.ReadAllLines(inputPath);

var words = new Dictionary<string, char>
{
    ["one"] = '1', ["two"] = '2', ["three"] = '3',
    ["four"] = '4', ["five"] = '5', ["six"] = '6',
    ["seven"] = '7', ["eight"] = '8', ["nine"] = '9'
};

int Part1(string[] data)
{
    int total = 0;
    foreach (var line in data)
    {
        char? first = null, last = null;
        foreach (char c in line)
        {
            if (char.IsDigit(c))
            {
                first ??= c;
                last = c;
            }
        }
        if (first.HasValue && last.HasValue)
            total += int.Parse($"{first.Value}{last.Value}");
    }
    return total;
}

int Part2(string[] data)
{
    int total = 0;
    foreach (var line in data)
    {
        var found = new List<char>();
        for (int i = 0; i < line.Length; i++)
        {
            if (char.IsDigit(line[i]))
            {
                found.Add(line[i]);
            }
            else
            {
                foreach (var kv in words)
                {
                    if (line.AsSpan(i).StartsWith(kv.Key))
                    {
                        found.Add(kv.Value);
                        break;
                    }
                }
            }
        }
        if (found.Count > 0)
            total += int.Parse($"{found[0]}{found[^1]}");
    }
    return total;
}

Console.WriteLine($"Part 1: {Part1(lines)}");
Console.WriteLine($"Part 2: {Part2(lines)}");