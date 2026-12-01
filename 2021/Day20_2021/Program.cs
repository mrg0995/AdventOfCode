using System.IO;

string raw = File.ReadAllText("Day20_2021.txt").Replace("\r\n", "\n").Trim();
string[] parts = raw.Split("\n\n");

string algoStr = parts[0].Replace("\n", "").Trim();
int[] algo = algoStr.Select(ch => ch == '#' ? 1 : 0).ToArray();

var imgLines = parts[1].Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Select(l => l.Trim())
    .ToArray();

int rows = imgLines.Length;
int cols = imgLines[0].Length;
var grid = new int[rows, cols];

for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        grid[r, c] = imgLines[r][c] == '#' ? 1 : 0;

(int[,] NextGrid, int NextOutside) Enhance(int[,] curr, int outside)
{
    int rLen = curr.GetLength(0);
    int cLen = curr.GetLength(1);
    var next = new int[rLen + 2, cLen + 2];

    for (int nr = 0; nr < rLen + 2; nr++)
    {
        for (int nc = 0; nc < cLen + 2; nc++)
        {
            int idx = 0;
            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int orR = nr + dr - 1;
                    int orC = nc + dc - 1;
                    int bit = (orR >= 0 && orR < rLen && orC >= 0 && orC < cLen)
                        ? curr[orR, orC]
                        : outside;
                    idx = (idx << 1) | bit;
                }
            }
            next[nr, nc] = algo[idx];
        }
    }

    int nextOutside = outside == 1 ? algo[511] : algo[0];
    return (next, nextOutside);
}

int CountLit(int[,] g)
{
    int sum = 0;
    for (int r = 0; r < g.GetLength(0); r++)
        for (int c = 0; c < g.GetLength(1); c++)
            sum += g[r, c];
    return sum;
}

var currGrid = grid;
int outsideVal = 0;
int litAfter2 = 0;

for (int step = 1; step <= 50; step++)
{
    (currGrid, outsideVal) = Enhance(currGrid, outsideVal);
    if (step == 2) litAfter2 = CountLit(currGrid);
}

int litAfter50 = CountLit(currGrid);

Console.WriteLine($"Day 20 - Part 1: {litAfter2}");
Console.WriteLine($"Day 20 - Part 2: {litAfter50}");