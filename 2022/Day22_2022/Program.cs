using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

(int Dr, int Dc)[] deltas = [(0, 1), (1, 0), (0, -1), (-1, 0)];

var raw = File.ReadAllText("Day22_2022.txt").Replace("\r\n", "\n");
var sections = raw.Split("\n\n", 2);
var boardLines = sections[0].Split('\n');
var grid = new Dictionary<(int R, int C), char>();

for (int r = 0; r < boardLines.Length; r++)
{
    for (int c = 0; c < boardLines[r].Length; c++)
    {
        char ch = boardLines[r][c];
        if (ch == '.' || ch == '#')
            grid[(r, c)] = ch;
    }
}

var tokens = new List<string>();
foreach (Match m in Regex.Matches(sections[1].Trim(), @"\d+|[LR]"))
    tokens.Add(m.Value);

(int R, int C, int F) StepFlat(int r, int c, int f)
{
    int nr = r + deltas[f].Dr;
    int nc = c + deltas[f].Dc;
    if (!grid.ContainsKey((nr, nc)))
    {
        if (f == 0) nc = MinCInRow(r);
        else if (f == 2) nc = MaxCInRow(r);
        else if (f == 1) nr = MinRInCol(c);
        else if (f == 3) nr = MaxRInCol(c);
    }
    return grid[(nr, nc)] == '#' ? (r, c, f) : (nr, nc, f);
}

(int R, int C, int F) StepCube(int r, int c, int f)
{
    int nr = r + deltas[f].Dr;
    int nc = c + deltas[f].Dc;
    int nf = f;

    if (!grid.ContainsKey((nr, nc)))
    {
        int br = r / 50, bc = c / 50;
        int pr = r % 50, pc = c % 50;

        if ((br, bc, f) == (0, 1, 2)) { nr = 149 - pr; nc = 0; nf = 0; }
        else if ((br, bc, f) == (0, 1, 3)) { nr = 150 + pc; nc = 0; nf = 0; }
        else if ((br, bc, f) == (0, 2, 3)) { nr = 199; nc = pc; nf = 3; }
        else if ((br, bc, f) == (0, 2, 0)) { nr = 149 - pr; nc = 99; nf = 2; }
        else if ((br, bc, f) == (0, 2, 1)) { nr = 50 + pc; nc = 99; nf = 2; }
        else if ((br, bc, f) == (1, 1, 2)) { nr = 100; nc = pr; nf = 1; }
        else if ((br, bc, f) == (1, 1, 0)) { nr = 49; nc = 100 + pr; nf = 3; }
        else if ((br, bc, f) == (2, 0, 3)) { nr = 50 + pc; nc = 50; nf = 0; }
        else if ((br, bc, f) == (2, 0, 2)) { nr = 49 - pr; nc = 50; nf = 0; }
        else if ((br, bc, f) == (2, 1, 0)) { nr = 49 - pr; nc = 149; nf = 2; }
        else if ((br, bc, f) == (2, 1, 1)) { nr = 150 + pc; nc = 49; nf = 2; }
        else if ((br, bc, f) == (3, 0, 0)) { nr = 149; nc = 50 + pr; nf = 3; }
        else if ((br, bc, f) == (3, 0, 1)) { nr = 0; nc = 100 + pc; nf = 1; }
        else if ((br, bc, f) == (3, 0, 2)) { nr = 0; nc = 50 + pr; nf = 1; }
    }

    return grid[(nr, nc)] == '#' ? (r, c, f) : (nr, nc, nf);
}

int MinCInRow(int row)
{
    int min = int.MaxValue;
    foreach (var (r, c) in grid.Keys) if (r == row && c < min) min = c;
    return min;
}

int MaxCInRow(int row)
{
    int max = int.MinValue;
    foreach (var (r, c) in grid.Keys) if (r == row && c > max) max = c;
    return max;
}

int MinRInCol(int col)
{
    int min = int.MaxValue;
    foreach (var (r, c) in grid.Keys) if (c == col && r < min) min = r;
    return min;
}

int MaxRInCol(int col)
{
    int max = int.MinValue;
    foreach (var (r, c) in grid.Keys) if (c == col && r > max) max = r;
    return max;
}

int Run(bool useCube)
{
    int r = 0, c = MinCInRow(0), f = 0;
    foreach (var tok in tokens)
    {
        if (tok == "L") f = (f + 3) % 4;
        else if (tok == "R") f = (f + 1) % 4;
        else
        {
            int steps = int.Parse(tok);
            for (int i = 0; i < steps; i++)
                (r, c, f) = useCube ? StepCube(r, c, f) : StepFlat(r, c, f);
        }
    }
    return 1000 * (r + 1) + 4 * (c + 1) + f;
}

Console.WriteLine($"Part 1: {Run(false)} | Part 2: {Run(true)}");