using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day15_2023.txt";
string raw = File.ReadAllText(inputPath).Trim().Replace("\r", "").Replace("\n", "");
string[] steps = raw.Split(',', StringSplitOptions.RemoveEmptyEntries);

int HashAlg(string s)
{
    int cur = 0;
    foreach (char ch in s)
    {
        cur = ((cur + ch) * 17) % 256;
    }
    return cur;
}

long part1 = steps.Sum(s => (long)HashAlg(s));

var boxes = new List<(string Label, int Focal)>[256];
for (int i = 0; i < 256; i++)
    boxes[i] = new List<(string, int)>();

foreach (var step in steps)
{
    if (step.EndsWith('-'))
    {
        string label = step[..^1];
        int boxIdx = HashAlg(label);
        boxes[boxIdx].RemoveAll(x => x.Label == label);
    }
    else
    {
        var parts = step.Split('=', 2);
        string label = parts[0];
        int focal = int.Parse(parts[1]);
        int boxIdx = HashAlg(label);
        var box = boxes[boxIdx];
        int existingIdx = box.FindIndex(x => x.Label == label);
        if (existingIdx >= 0)
            box[existingIdx] = (label, focal);
        else
            box.Add((label, focal));
    }
}

long part2 = 0;
for (int b = 0; b < 256; b++)
{
    for (int s = 0; s < boxes[b].Count; s++)
    {
        part2 += (long)(b + 1) * (s + 1) * boxes[b][s].Focal;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");