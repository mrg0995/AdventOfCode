using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

string inputPath = "Day18_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var dirMap = new Dictionary<char, (long Dr, long Dc)>
{
    ['R'] = (0, 1),
    ['D'] = (1, 0),
    ['L'] = (0, -1),
    ['U'] = (-1, 0)
};
char[] hexDirs = { 'R', 'D', 'L', 'U' };

long LagoonArea(IEnumerable<(char Dir, long Len)> steps)
{
    long r = 0, c = 0, perimeter = 0, area2 = 0;
    foreach (var (d, len) in steps)
    {
        var (dr, dc) = dirMap[d];
        long nr = r + dr * len;
        long nc = c + dc * len;
        area2 += c * nr - nc * r;
        perimeter += len;
        r = nr;
        c = nc;
    }
    return Math.Abs(area2) / 2 + perimeter / 2 + 1;
}

var p1Steps = new List<(char, long)>();
var p2Steps = new List<(char, long)>();

foreach (var line in lines)
{
    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    p1Steps.Add((parts[0][0], long.Parse(parts[1])));

    string hex = parts[2].Trim('(', '#', ')');
    char dir2 = hexDirs[hex[5] - '0'];
    long len2 = long.Parse(hex[..5], NumberStyles.HexNumber);
    p2Steps.Add((dir2, len2));
}

Console.WriteLine($"Part 1: {LagoonArea(p1Steps)}");
Console.WriteLine($"Part 2: {LagoonArea(p2Steps)}");