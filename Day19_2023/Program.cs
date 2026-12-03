using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day19_2023.txt";
string raw = File.ReadAllText(inputPath).Replace("\r\n", "\n").Trim();
var sections = raw.Split("\n\n");

var workflows = new Dictionary<string, List<(char? Var, char Op, int Val, string Dest)>>();
foreach (var line in sections[0].Split('\n'))
{
    int brace = line.IndexOf('{');
    string name = line[..brace];
    string body = line[(brace + 1)..^1];
    var rules = new List<(char?, char, int, string)>();

    foreach (var item in body.Split(','))
    {
        int colon = item.IndexOf(':');
        if (colon >= 0)
        {
            char varName = item[0];
            char op = item[1];
            int val = int.Parse(item[2..colon]);
            string dest = item[(colon + 1)..];
            rules.Add((varName, op, val, dest));
        }
        else
        {
            rules.Add((null, '\0', 0, item));
        }
    }
    workflows[name] = rules;
}

var parts = new List<Dictionary<char, int>>();
foreach (var line in sections[1].Split('\n'))
{
    var dict = new Dictionary<char, int>();
    foreach (var kv in line[1..^1].Split(','))
    {
        dict[kv[0]] = int.Parse(kv[2..]);
    }
    parts.Add(dict);
}

bool IsAccepted(Dictionary<char, int> part)
{
    string cur = "in";
    while (cur != "A" && cur != "R")
    {
        foreach (var (v, op, val, dest) in workflows[cur])
        {
            if (!v.HasValue || (op == '<' && part[v.Value] < val) || (op == '>' && part[v.Value] > val))
            {
                cur = dest;
                break;
            }
        }
    }
    return cur == "A";
}

long part1 = parts.Where(IsAccepted).Sum(p => (long)p.Values.Sum());

long CountRanges(string wfName, Dictionary<char, (int Lo, int Hi)> ranges)
{
    if (wfName == "R") return 0;
    if (wfName == "A")
    {
        long prod = 1;
        foreach (var (lo, hi) in ranges.Values)
        {
            if (lo > hi) return 0;
            prod *= (hi - lo + 1);
        }
        return prod;
    }

    long total = 0;
    var cur = new Dictionary<char, (int Lo, int Hi)>(ranges);

    foreach (var (v, op, val, dest) in workflows[wfName])
    {
        if (!v.HasValue)
        {
            total += CountRanges(dest, cur);
            break;
        }

        char key = v.Value;
        var (lo, hi) = cur[key];
        (int Lo, int Hi) passR = op == '<' ? (lo, Math.Min(hi, val - 1)) : (Math.Max(lo, val + 1), hi);
        (int Lo, int Hi) failR = op == '<' ? (Math.Max(lo, val), hi) : (lo, Math.Min(hi, val));

        if (passR.Lo <= passR.Hi)
        {
            var nxt = new Dictionary<char, (int, int)>(cur) { [key] = passR };
            total += CountRanges(dest, nxt);
        }

        if (failR.Lo <= failR.Hi)
            cur[key] = failR;
        else
            break;
    }

    return total;
}

var initRanges = new Dictionary<char, (int, int)>
{
    ['x'] = (1, 4000),
    ['m'] = (1, 4000),
    ['a'] = (1, 4000),
    ['s'] = (1, 4000)
};
long part2 = CountRanges("in", initRanges);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");