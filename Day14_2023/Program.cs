using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day14_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = lines.Length;
int cols = lines[0].Length;

char[,] CloneGrid()
{
    var g = new char[rows, cols];
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            g[r, c] = lines[r][c];
    return g;
}

void TiltNorth(char[,] g)
{
    for (int c = 0; c < cols; c++)
    {
        int writeR = 0;
        for (int r = 0; r < rows; r++)
        {
            if (g[r, c] == '#')
            {
                writeR = r + 1;
            }
            else if (g[r, c] == 'O')
            {
                g[r, c] = '.';
                g[writeR, c] = 'O';
                writeR++;
            }
        }
    }
}

char[,] RotateCw(char[,] g)
{
    var next = new char[cols, rows];
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            next[c, rows - 1 - r] = g[r, c];
    return next;
}

char[,] SpinCycle(char[,] g)
{
    var cur = g;
    for (int i = 0; i < 4; i++)
    {
        TiltNorth(cur);
        cur = RotateCw(cur);
    }
    return cur;
}

string Serialize(char[,] g)
{
    var chars = new char[rows * cols];
    int idx = 0;
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            chars[idx++] = g[r, c];
    return new string(chars);
}

long NorthLoad(char[,] g)
{
    long total = 0;
    for (int r = 0; r < rows; r++)
    {
        long weight = rows - r;
        for (int c = 0; c < cols; c++)
            if (g[r, c] == 'O') total += weight;
    }
    return total;
}

var p1 = CloneGrid();
TiltNorth(p1);
long part1 = NorthLoad(p1);

var p2 = CloneGrid();
var seen = new Dictionary<string, int>();
int targetCycles = 1_000_000_000;
for (int cycle = 0; cycle < targetCycles; cycle++)
{
    string key = Serialize(p2);
    if (seen.TryGetValue(key, out int prevCycle))
    {
        int period = cycle - prevCycle;
        int remaining = (targetCycles - cycle) % period;
        for (int k = 0; k < remaining; k++)
            p2 = SpinCycle(p2);
        break;
    }
    seen[key] = cycle;
    p2 = SpinCycle(p2);
}

long part2 = NorthLoad(p2);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");