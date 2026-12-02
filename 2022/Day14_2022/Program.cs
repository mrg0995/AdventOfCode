using System;
using System.Collections.Generic;
using System.IO;

static (HashSet<(int X, int Y)> Rocks, int MaxY) ParseRocks(string path)
{
    var rocks = new HashSet<(int, int)>();
    int maxY = 0;

    foreach (var rawLine in File.ReadAllLines(path))
    {
        var line = rawLine.Trim();
        if (string.IsNullOrEmpty(line)) continue;

        var tokens = line.Split(" -> ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var pts = new List<(int X, int Y)>();
        foreach (var t in tokens)
        {
            var xy = t.Split(',');
            pts.Add((int.Parse(xy[0]), int.Parse(xy[1])));
        }

        for (int i = 0; i + 1 < pts.Count; i++)
        {
            var (x1, y1) = pts[i];
            var (x2, y2) = pts[i + 1];
            maxY = Math.Max(maxY, Math.Max(y1, y2));

            if (x1 == x2)
            {
                int step = y2 >= y1 ? 1 : -1;
                for (int y = y1; y != y2 + step; y += step)
                    rocks.Add((x1, y));
            }
            else if (y1 == y2)
            {
                int step = x2 >= x1 ? 1 : -1;
                for (int x = x1; x != x2 + step; x += step)
                    rocks.Add((x, y1));
            }
        }
    }

    return (rocks, maxY);
}

var (rocks, maxY) = ParseRocks("Day14_2022.txt");

var occ1 = new HashSet<(int X, int Y)>(rocks);
int settled1 = 0;
bool abyss = false;
while (!abyss)
{
    int x = 500, y = 0;
    while (true)
    {
        if (y > maxY)
        {
            abyss = true;
            break;
        }
        if (!occ1.Contains((x, y + 1))) y++;
        else if (!occ1.Contains((x - 1, y + 1))) { x--; y++; }
        else if (!occ1.Contains((x + 1, y + 1))) { x++; y++; }
        else
        {
            occ1.Add((x, y));
            settled1++;
            break;
        }
    }
}

var occ2 = new HashSet<(int X, int Y)>(rocks);
int floorY = maxY + 2;
int settled2 = 0;
while (!occ2.Contains((500, 0)))
{
    int x = 500, y = 0;
    while (true)
    {
        if (y + 1 == floorY)
        {
            occ2.Add((x, y));
            settled2++;
            break;
        }
        if (!occ2.Contains((x, y + 1))) y++;
        else if (!occ2.Contains((x - 1, y + 1))) { x--; y++; }
        else if (!occ2.Contains((x + 1, y + 1))) { x++; y++; }
        else
        {
            occ2.Add((x, y));
            settled2++;
            break;
        }
    }
}

Console.WriteLine($"Part 1: {settled1} | Part 2: {settled2}");