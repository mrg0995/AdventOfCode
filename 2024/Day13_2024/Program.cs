using System;
using System.IO;
using System.Text.RegularExpressions;

const string inputFile = "Day13_2024.txt";

string text = File.ReadAllText(inputFile);
var matches = Regex.Matches(
    text,
    @"Button A: X\+(\d+), Y\+(\d+)\s+" +
    @"Button B: X\+(\d+), Y\+(\d+)\s+" +
    @"Prize: X=(\d+), Y=(\d+)"
);

long SolveMachine(long ax, long ay, long bx, long by, long px, long py, long? maxPresses)
{
    long det = ax * by - ay * bx;
    if (det == 0) return 0;

    long numA = px * by - py * bx;
    long numB = ax * py - ay * px;

    if (numA % det != 0 || numB % det != 0) return 0;

    long a = numA / det;
    long b = numB / det;

    if (a < 0 || b < 0) return 0;
    if (maxPresses.HasValue && (a > maxPresses.Value || b > maxPresses.Value)) return 0;

    return 3 * a + b;
}

long part1 = 0;
long part2 = 0;
const long offset = 10_000_000_000_000L;

foreach (Match m in matches)
{
    long ax = long.Parse(m.Groups[1].Value);
    long ay = long.Parse(m.Groups[2].Value);
    long bx = long.Parse(m.Groups[3].Value);
    long by = long.Parse(m.Groups[4].Value);
    long px = long.Parse(m.Groups[5].Value);
    long py = long.Parse(m.Groups[6].Value);

    part1 += SolveMachine(ax, ay, bx, by, px, py, 100);
    part2 += SolveMachine(ax, ay, bx, by, px + offset, py + offset, null);
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");