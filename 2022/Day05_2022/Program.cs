using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

static (Dictionary<int, List<char>> Stacks, List<(int Count, int From, int To)> Moves) ParseInput(string raw)
{
    var parts = raw.Split("\n\n", 2);
    var rows = parts[0].Split('\n');
    var indexRow = rows[^1];
    var stacks = new Dictionary<int, List<char>>();

    for (int col = 0; col < indexRow.Length; col++)
    {
        if (char.IsDigit(indexRow[col]))
        {
            int stackNum = int.Parse(indexRow[col].ToString());
            var crates = new List<char>();
            for (int r = rows.Length - 2; r >= 0; r--)
            {
                if (col < rows[r].Length && char.IsLetter(rows[r][col]))
                    crates.Add(rows[r][col]);
            }
            stacks[stackNum] = crates;
        }
    }

    var moves = new List<(int, int, int)>();
    foreach (Match m in Regex.Matches(parts[1], @"move (\d+) from (\d+) to (\d+)"))
    {
        moves.Add((
            int.Parse(m.Groups[1].Value),
            int.Parse(m.Groups[2].Value),
            int.Parse(m.Groups[3].Value)
        ));
    }

    return (stacks, moves);
}

var raw = File.ReadAllText("Day05_2022.txt").Replace("\r\n", "\n");

var (s1, moves) = ParseInput(raw);
foreach (var (count, from, to) in moves)
{
    for (int i = 0; i < count; i++)
    {
        char crate = s1[from][^1];
        s1[from].RemoveAt(s1[from].Count - 1);
        s1[to].Add(crate);
    }
}

var (s2, _) = ParseInput(raw);
foreach (var (count, from, to) in moves)
{
    int startIdx = s2[from].Count - count;
    var slice = s2[from].GetRange(startIdx, count);
    s2[from].RemoveRange(startIdx, count);
    s2[to].AddRange(slice);
}

var p1 = new StringBuilder();
var p2 = new StringBuilder();
foreach (var key in s1.Keys.OrderBy(k => k))
{
    if (s1[key].Count > 0) p1.Append(s1[key][^1]);
    if (s2[key].Count > 0) p2.Append(s2[key][^1]);
}

Console.WriteLine($"Part 1: {p1} | Part 2: {p2}");