using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day17_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
var dirs = new (int Dr, int Dc)[] { (0, 1), (1, 0), (0, -1), (-1, 0) };

int MinHeatLoss(int minStraight, int maxStraight)
{
    var pq = new PriorityQueue<(int R, int C, int Dir, int Steps), int>();
    var dist = new Dictionary<(int R, int C, int Dir, int Steps), int>();

    pq.Enqueue((0, 0, -1, 0), 0);

    while (pq.TryDequeue(out var state, out int cost))
    {
        var (r, c, dIdx, steps) = state;
        if (r == rows - 1 && c == cols - 1 && steps >= minStraight)
            return cost;

        if (dist.TryGetValue(state, out int best) && best < cost)
            continue;

        for (int ndIdx = 0; ndIdx < 4; ndIdx++)
        {
            if (dIdx != -1 && (ndIdx + 2) % 4 == dIdx) continue;
            if (ndIdx == dIdx && steps >= maxStraight) continue;
            if (dIdx != -1 && ndIdx != dIdx && steps < minStraight) continue;

            int nr = r + dirs[ndIdx].Dr;
            int nc = c + dirs[ndIdx].Dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
            {
                int nSteps = ndIdx == dIdx ? steps + 1 : 1;
                int nCost = cost + (lines[nr][nc] - '0');
                var nState = (nr, nc, ndIdx, nSteps);

                if (!dist.TryGetValue(nState, out int prevCost) || nCost < prevCost)
                {
                    dist[nState] = nCost;
                    pq.Enqueue(nState, nCost);
                }
            }
        }
    }

    return -1;
}

Console.WriteLine($"Part 1: {MinHeatLoss(1, 3)}");
Console.WriteLine($"Part 2: {MinHeatLoss(4, 10)}");