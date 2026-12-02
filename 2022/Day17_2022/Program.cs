using System;
using System.Collections.Generic;
using System.IO;

(int X, int Y)[][] shapes =
[
    [(0, 0), (1, 0), (2, 0), (3, 0)],
    [(1, 0), (0, 1), (1, 1), (2, 1), (1, 2)],
    [(0, 0), (1, 0), (2, 0), (2, 1), (2, 2)],
    [(0, 0), (0, 1), (0, 2), (0, 3)],
    [(0, 0), (1, 0), (0, 1), (1, 1)],
];

static int[] TopProfile(HashSet<(int X, int Y)> chamber, int maxY, int depth = 30)
{
    int floor = Math.Max(0, maxY - depth);
    var prof = new int[maxY - floor + 1];
    int idx = 0;
    for (int y = maxY; y >= floor; y--)
    {
        int mask = 0;
        for (int x = 0; x < 7; x++)
            if (chamber.Contains((x, y))) mask |= 1 << x;
        prof[idx++] = mask;
    }
    return prof;
}

long SimulateRocks(string jets, long totalRocks)
{
    var chamber = new HashSet<(int X, int Y)>();
    for (int x = 0; x < 7; x++) chamber.Add((x, 0));

    int maxY = 0;
    int jetIdx = 0;
    int numJets = jets.Length;
    var seen = new Dictionary<(int ShapeIdx, int JetIdx, string ProfKey), (long RockCount, int Height)>();
    long extraHeight = 0;
    long rockIdx = 0;

    while (rockIdx < totalRocks)
    {
        var shape = shapes[(int)(rockIdx % shapes.Length)];
        int x0 = 2, y0 = maxY + 4;

        while (true)
        {
            char jet = jets[jetIdx % numJets];
            jetIdx++;
            int dx = jet == '>' ? 1 : -1;

            bool canMoveX = true;
            foreach (var (sx, sy) in shape)
            {
                int nx = x0 + dx + sx;
                if (nx < 0 || nx >= 7 || chamber.Contains((nx, y0 + sy)))
                {
                    canMoveX = false;
                    break;
                }
            }
            if (canMoveX) x0 += dx;

            bool canMoveY = true;
            foreach (var (sx, sy) in shape)
            {
                if (chamber.Contains((x0 + sx, y0 - 1 + sy)))
                {
                    canMoveY = false;
                    break;
                }
            }

            if (canMoveY)
            {
                y0--;
            }
            else
            {
                foreach (var (sx, sy) in shape)
                {
                    int nx = x0 + sx, ny = y0 + sy;
                    chamber.Add((nx, ny));
                    if (ny > maxY) maxY = ny;
                }
                break;
            }
        }

        rockIdx++;

        if (extraHeight == 0 && maxY > 40)
        {
            string profKey = string.Join(',', TopProfile(chamber, maxY));
            var state = ((int)(rockIdx % shapes.Length), jetIdx % numJets, profKey);
            if (seen.TryGetValue(state, out var prev))
            {
                long cycleRocks = rockIdx - prev.RockCount;
                long cycleGain = maxY - prev.Height;
                long remaining = totalRocks - rockIdx;
                long cycles = remaining / cycleRocks;
                if (cycles > 0)
                {
                    extraHeight = cycles * cycleGain;
                    rockIdx += cycles * cycleRocks;
                }
            }
            else
            {
                seen[state] = (rockIdx, maxY);
            }
        }
    }

    return maxY + extraHeight;
}

string jets = File.ReadAllText("Day17_2022.txt").Trim();
Console.WriteLine($"Part 1: {SimulateRocks(jets, 2022)} | Part 2: {SimulateRocks(jets, 1_000_000_000_000L)}");s