using System;
using System.Collections.Generic;
using System.IO;

(int Dx, int Dy, int Dz)[] dirs =
[
    (1, 0, 0), (-1, 0, 0),
    (0, 1, 0), (0, -1, 0),
    (0, 0, 1), (0, 0, -1),
];

var cubes = new HashSet<(int X, int Y, int Z)>();
foreach (var line in File.ReadAllLines("Day18_2022.txt"))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var p = line.Split(',');
    cubes.Add((int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])));
}

int part1 = 0;
int minX = int.MaxValue, minY = int.MaxValue, minZ = int.MaxValue;
int maxX = int.MinValue, maxY = int.MinValue, maxZ = int.MinValue;

foreach (var (x, y, z) in cubes)
{
    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
    minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
    minZ = Math.Min(minZ, z); maxZ = Math.Max(maxZ, z);

    foreach (var (dx, dy, dz) in dirs)
        if (!cubes.Contains((x + dx, y + dy, z + dz))) part1++;
}

minX--; minY--; minZ--;
maxX++; maxY++; maxZ++;

var start = (minX, minY, minZ);
var exterior = new HashSet<(int, int, int)> { start };
var queue = new Queue<(int X, int Y, int Z)>();
queue.Enqueue(start);

while (queue.Count > 0)
{
    var (cx, cy, cz) = queue.Dequeue();
    foreach (var (dx, dy, dz) in dirs)
    {
        int nx = cx + dx, ny = cy + dy, nz = cz + dz;
        if (nx >= minX && nx <= maxX && ny >= minY && ny <= maxY && nz >= minZ && nz <= maxZ)
        {
            var next = (nx, ny, nz);
            if (!cubes.Contains(next) && exterior.Add(next))
                queue.Enqueue(next);
        }
    }
}

int part2 = 0;
foreach (var (x, y, z) in cubes)
    foreach (var (dx, dy, dz) in dirs)
        if (exterior.Contains((x + dx, y + dy, z + dz))) part2++;

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");