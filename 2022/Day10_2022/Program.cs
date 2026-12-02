using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

int x = 1;
var history = new List<int>();

foreach (var rawLine in File.ReadAllLines("Day10_2022.txt"))
{
    var line = rawLine.Trim();
    if (string.IsNullOrEmpty(line)) continue;

    if (line == "noop")
    {
        history.Add(x);
    }
    else
    {
        history.Add(x);
        history.Add(x);
        int val = int.Parse(line.Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
        x += val;
    }
}

int[] targets = [20, 60, 100, 140, 180, 220];
int part1 = 0;
foreach (int c in targets)
{
    if (c <= history.Count)
        part1 += c * history[c - 1];
}

var crt = new StringBuilder();
for (int row = 0; row < 6; row++)
{
    for (int col = 0; col < 40; col++)
    {
        int idx = row * 40 + col;
        int sprite = idx < history.Count ? history[idx] : x;
        crt.Append(Math.Abs(sprite - col) <= 1 ? '#' : '.');
    }
    if (row < 5) crt.AppendLine();
}

Console.WriteLine($"Part 1: {part1}\nPart 2:\n{crt}");
Console.WriteLine($"Part 1: {part1}\nPart 2:\n{crt}");