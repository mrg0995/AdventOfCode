using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day21_2024.txt";

var codes = File.ReadLines(inputFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

var numPad = new Dictionary<char, (int r, int c)>
{
    ['7'] = (0, 0),
    ['8'] = (0, 1),
    ['9'] = (0, 2),
    ['4'] = (1, 0),
    ['5'] = (1, 1),
    ['6'] = (1, 2),
    ['1'] = (2, 0),
    ['2'] = (2, 1),
    ['3'] = (2, 2),
    ['0'] = (3, 1),
    ['A'] = (3, 2)
};
var numGap = (3, 0);

var dirPad = new Dictionary<char, (int r, int c)>
{
    ['^'] = (0, 1),
    ['A'] = (0, 2),
    ['<'] = (1, 0),
    ['v'] = (1, 1),
    ['>'] = (1, 2)
};
var dirGap = (0, 0);

List<string> PadSequences((int r, int c) start, (int r, int c) goal, (int r, int c) gap)
{
    int dr = goal.r - start.r;
    int dc = goal.c - start.c;
    if (dr == 0 && dc == 0) return ["A"];

    string vert = new string(dr > 0 ? 'v' : '^', Math.Abs(dr));
    string horiz = new string(dc > 0 ? '>' : '<', Math.Abs(dc));
    var result = new HashSet<string>();

    bool validVh = true;
    int cr = start.r, cc = start.c;
    for (int i = 0; i < Math.Abs(dr); i++) { cr += dr > 0 ? 1 : -1; if ((cr, cc) == gap) validVh = false; }
    for (int i = 0; i < Math.Abs(dc); i++) { cc += dc > 0 ? 1 : -1; if ((cr, cc) == gap) validVh = false; }
    if (validVh) result.Add(vert + horiz + "A");

    bool validHv = true;
    cr = start.r; cc = start.c;
    for (int i = 0; i < Math.Abs(dc); i++) { cc += dc > 0 ? 1 : -1; if ((cr, cc) == gap) validHv = false; }
    for (int i = 0; i < Math.Abs(dr); i++) { cr += dr > 0 ? 1 : -1; if ((cr, cc) == gap) validHv = false; }
    if (validHv) result.Add(horiz + vert + "A");

    return result.ToList();
}

var memo = new Dictionary<(string seq, int depth), long>();

long DirCost(string seq, int depth)
{
    if (depth == 0) return seq.Length;
    var key = (seq, depth);
    if (memo.TryGetValue(key, out long cached)) return cached;

    long total = 0;
    var cur = dirPad['A'];
    foreach (char ch in seq)
    {
        var nxt = dirPad[ch];
        total += PadSequences(cur, nxt, dirGap).Min(sub => DirCost(sub, depth - 1));
        cur = nxt;
    }

    memo[key] = total;
    return total;
}

long CodeComplexity(string code, int numDirRobots)
{
    long presses = 0;
    var cur = numPad['A'];
    foreach (char ch in code)
    {
        var nxt = numPad[ch];
        presses += PadSequences(cur, nxt, numGap).Min(sub => DirCost(sub, numDirRobots));
        cur = nxt;
    }
    int numPart = int.Parse(new string(code.Where(char.IsDigit).ToArray()));
    return presses * numPart;
}

long part1 = codes.Sum(c => CodeComplexity(c, 2));
long part2 = codes.Sum(c => CodeComplexity(c, 25));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");