using System.IO;

var lines = File.ReadAllLines("Day25_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int rows = lines.Length;
int cols = lines[0].Length;
var grid = new char[rows, cols];

for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        grid[r, c] = lines[r][c];

int step = 0;
while (true)
{
    step++;
    bool moved = false;

    var eastMoves = new List<(int R, int C, int Nr, int Nc)>();
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c] == '>')
            {
                int nc = (c + 1) % cols;
                if (grid[r, nc] == '.')
                    eastMoves.Add((r, c, r, nc));
            }
        }
    }

    foreach (var (r, c, nr, nc) in eastMoves)
    {
        grid[r, c] = '.';
        grid[nr, nc] = '>';
        moved = true;
    }

    var southMoves = new List<(int R, int C, int Nr, int Nc)>();
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r, c] == 'v')
            {
                int nr = (r + 1) % rows;
                if (grid[nr, c] == '.')
                    southMoves.Add((r, c, nr, c));
            }
        }
    }

    foreach (var (r, c, nr, nc) in southMoves)
    {
        grid[r, c] = '.';
        grid[nr, nc] = 'v';
        moved = true;
    }

    if (!moved) break;
}

Console.WriteLine($"Day 25 - Part 1: {step}");
Console.WriteLine("Day 25 - Part 2: Merry Christmas!");