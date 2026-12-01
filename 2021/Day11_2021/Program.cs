using System.IO;

var lines = File.ReadAllLines("Day11_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
int[,] baseGrid = new int[rows, cols];

for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        baseGrid[r, c] = lines[r][c] - '0';

int[,] CloneGrid(int[,] src)
{
    var copy = new int[rows, cols];
    Array.Copy(src, copy, src.Length);
    return copy;
}

int StepSimulation(int[,] grid)
{
    var flashed = new HashSet<(int, int)>();
    var q = new Queue<(int R, int C)>();

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            grid[r, c]++;
            if (grid[r, c] > 9)
            {
                var pos = (r, c);
                flashed.Add(pos);
                q.Enqueue(pos);
            }
        }
    }

    while (q.Count > 0)
    {
        var (r, c) = q.Dequeue();
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                int nr = r + dr, nc = c + dc;
                var next = (nr, nc);
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !flashed.Contains(next))
                {
                    grid[nr, nc]++;
                    if (grid[nr, nc] > 9)
                    {
                        flashed.Add(next);
                        q.Enqueue(next);
                    }
                }
            }
        }
    }

    foreach (var (r, c) in flashed)
        grid[r, c] = 0;

    return flashed.Count;
}

var gridP1 = CloneGrid(baseGrid);
int totalFlashes100 = 0;
for (int i = 0; i < 100; i++)
    totalFlashes100 += StepSimulation(gridP1);

var gridP2 = CloneGrid(baseGrid);
int totalCells = rows * cols;
int syncStep = 0;
while (true)
{
    syncStep++;
    if (StepSimulation(gridP2) == totalCells) break;
}

Console.WriteLine($"Day 11 - Part 1: {totalFlashes100}");
Console.WriteLine($"Day 11 - Part 2: {syncStep}");
