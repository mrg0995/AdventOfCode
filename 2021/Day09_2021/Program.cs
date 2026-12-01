using System.IO;

var lines = File.ReadAllLines("Day09_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
int[,] grid = new int[rows, cols];

for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        grid[r, c] = lines[r][c] - '0';

(int Dr, int Dc)[] dirs = [(-1, 0), (1, 0), (0, -1), (0, 1)];

var lowPoints = new List<(int R, int C)>();
int riskSum = 0;

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        int val = grid[r, c];
        bool isLow = true;
        foreach (var (dr, dc) in dirs)
        {
            int nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr, nc] <= val)
            {
                isLow = false;
                break;
            }
        }
        if (isLow)
        {
            lowPoints.Add((r, c));
            riskSum += val + 1;
        }
    }
}

var basinSizes = new List<int>();
foreach (var start in lowPoints)
{
    var visited = new HashSet<(int, int)> { start };
    var q = new Queue<(int R, int C)>();
    q.Enqueue(start);

    while (q.Count > 0)
    {
        var (r, c) = q.Dequeue();
        foreach (var (dr, dc) in dirs)
        {
            int nr = r + dr, nc = c + dc;
            var next = (nr, nc);
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols
                && !visited.Contains(next) && grid[nr, nc] < 9)
            {
                visited.Add(next);
                q.Enqueue(next);
            }
        }
    }
    basinSizes.Add(visited.Count);
}

long top3 = basinSizes.OrderByDescending(x => x).Take(3).Aggregate(1L, (acc, x) => acc * x);

Console.WriteLine($"Day 9 - Part 1: {riskSum}");
Console.WriteLine($"Day 9 - Part 2: {top3}");
