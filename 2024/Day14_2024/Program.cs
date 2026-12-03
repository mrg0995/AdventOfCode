using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

const string inputFile = "Day14_2024.txt";
const int width = 101;
const int height = 103;

var robots = new List<(int Px, int Py, int Vx, int Vy)>();
foreach (var line in File.ReadLines(inputFile))
{
    var nums = Regex.Matches(line, @"-?\d+");
    if (nums.Count == 4)
    {
        robots.Add((
            int.Parse(nums[0].Value),
            int.Parse(nums[1].Value),
            int.Parse(nums[2].Value),
            int.Parse(nums[3].Value)
        ));
    }
}

static int Mod(int a, int m) => ((a % m) + m) % m;

List<(int X, int Y)> PositionsAt(int sec)
{
    var list = new List<(int X, int Y)>(robots.Count);
    foreach (var r in robots)
    {
        list.Add((Mod(r.Px + r.Vx * sec, width), Mod(r.Py + r.Vy * sec, height)));
    }
    return list;
}

long SafetyFactor(List<(int X, int Y)> pts)
{
    int midX = width / 2;
    int midY = height / 2;
    long q1 = 0, q2 = 0, q3 = 0, q4 = 0;

    foreach (var (x, y) in pts)
    {
        if (x == midX || y == midY) continue;
        if (x < midX && y < midY) q1++;
        else if (x > midX && y < midY) q2++;
        else if (x < midX && y > midY) q3++;
        else q4++;
    }

    return q1 * q2 * q3 * q4;
}

long part1 = SafetyFactor(PositionsAt(100));

int bestSec = 0;
long bestSf = long.MaxValue;
for (int sec = 0; sec < width * height; sec++)
{
    long sf = SafetyFactor(PositionsAt(sec));
    if (sf < bestSf)
    {
        bestSf = sf;
        bestSec = sec;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {bestSec}");