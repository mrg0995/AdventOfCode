using System;
using System.Collections.Generic;
using System.IO;

(int Dr, int Dc)[] allAdj =
[
    (-1, -1), (-1, 0), (-1, 1),
    (0, -1),           (0, 1),
    (1, -1),  (1, 0),  (1, 1),
];

(int Dr, int Dc)[][] rules =
[
    [(-1, -1), (-1, 0), (-1, 1)],
    [(1, -1), (1, 0), (1, 1)],
    [(-1, -1), (0, -1), (1, -1)],
    [(-1, 1), (0, 1), (1, 1)],
];

(int Dr, int Dc)[] moveDeltas = [(-1, 0), (1, 0), (0, -1), (0, 1)];

var elves = new HashSet<(int R, int C)>();
var lines = File.ReadAllLines("Day23_2022.txt");
for (int r = 0; r < lines.Length; r++)
{
    var line = lines[r].Trim();
    for (int c = 0; c < line.Length; c++)
        if (line[c] == '#') elves.Add((r, c));
}

int EmptyTiles(HashSet<(int R, int C)> set)
{
    int minR = int.MaxValue, maxR = int.MinValue;
    int minC = int.MaxValue, maxC = int.MinValue;
    foreach (var (r, c) in set)
    {
        if (r < minR) minR = r;
        if (r > maxR) maxR = r;
        if (c < minC) minC = c;
        if (c > maxC) maxC = c;
    }
    return (maxR - minR + 1) * (maxC - minC + 1) - set.Count;
}

int part1 = 0;
int round = 0;

while (true)
{
    var proposals = new Dictionary<(int R, int C), (int R, int C)>();
    var destCount = new Dictionary<(int R, int C), int>();

    foreach (var (r, c) in elves)
    {
        bool anyAdj = false;
        foreach (var (dr, dc) in allAdj)
        {
            if (elves.Contains((r + dr, c + dc)))
            {
                anyAdj = true;
                break;
            }
        }
        if (!anyAdj) continue;

        for (int k = 0; k < 4; k++)
        {
            int idx = (round + k) % 4;
            bool clear = true;
            foreach (var (dr, dc) in rules[idx])
            {
                if (elves.Contains((r + dr, c + dc)))
                {
                    clear = false;
                    break;
                }
            }
            if (clear)
            {
                var dest = (r + moveDeltas[idx].Dr, c + moveDeltas[idx].Dc);
                proposals[(r, c)] = dest;
                destCount[dest] = destCount.GetValueOrDefault(dest, 0) + 1;
                break;
            }
        }
    }

    var next = new HashSet<(int R, int C)>();
    bool moved = false;
    foreach (var pos in elves)
    {
        if (proposals.TryGetValue(pos, out var dest) && destCount[dest] == 1)
        {
            next.Add(dest);
            moved = true;
        }
        else
        {
            next.Add(pos);
        }
    }

    elves = next;
    round++;

    if (round == 10) part1 = EmptyTiles(elves);
    if (!moved) break;
}

Console.WriteLine($"Part 1: {part1} | Part 2: {round}");