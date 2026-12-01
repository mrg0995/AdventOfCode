using System.IO;

var lines = File.ReadAllLines("Day15_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int baseR = lines.Length;
int baseC = lines[0].Length;
int[,] baseGrid = new int[baseR, baseC];

for (int r = 0; r < baseR; r++)
    for (int c = 0; c < baseC; c++)
        baseGrid[r, c] = lines[r][c] - '0';

int LowestRisk(int tileFactor)
{
    int rows = baseR * tileFactor;
    int cols = baseC * tileFactor;

    int RiskAt(int r, int c)
    {
        int tr = r / baseR, br = r % baseR;
        int tc = c / baseC, bc = c % baseC;
        int val = baseGrid[br, bc] + tr + tc;
        return ((val - 1) % 9) + 1;
    }

    var dist = new int[rows, cols];
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            dist[r, c] = int.MaxValue;

    dist[0, 0] = 0;
    var pq = new PriorityQueue<(int R, int C), int>();
    pq.Enqueue((0, 0), 0);

    (int Dr, int Dc)[] dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    while (pq.Count > 0)
    {
        pq.TryDequeue(out var curr, out int cost);
        int r = curr.R, c = curr.C;

        if (r == rows - 1 && c == cols - 1) return cost;
        if (cost > dist[r, c]) continue;

        foreach (var (dr, dc) in dirs)
        {
            int nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
            {
                int ncost = cost + RiskAt(nr, nc);
                if (ncost < dist[nr, nc])
                {
                    dist[nr, nc] = ncost;
                    pq.Enqueue((nr, nc), ncost);
                }
            }
        }
    }

    return -1;
}

Console.WriteLine($"Day 15 - Part 1: {LowestRisk(1)}");
Console.WriteLine($"Day 15 - Part 2: {LowestRisk(5)}");