using System.IO;

string raw = File.ReadAllText("Day04_2021.txt").Replace("\r\n", "\n").Trim();
string[] blocks = raw.Split("\n\n");

int[] draws = blocks[0].Split(',', StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

var boards = blocks.Skip(1).Select(b =>
{
    var grid = new (int Val, bool Marked)[5, 5];
    var rows = b.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    for (int r = 0; r < 5; r++)
    {
        var cols = rows[r].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int c = 0; c < 5; c++)
        {
            grid[r, c] = (int.Parse(cols[c]), false);
        }
    }
    return grid;
}).ToList();

bool IsWinner((int Val, bool Marked)[,] b)
{
    for (int r = 0; r < 5; r++)
        if (Enumerable.Range(0, 5).All(c => b[r, c].Marked)) return true;
    for (int c = 0; c < 5; c++)
        if (Enumerable.Range(0, 5).All(r => b[r, c].Marked)) return true;
    return false;
}

int Score((int Val, bool Marked)[,] b, int lastDraw)
{
    int sum = 0;
    for (int r = 0; r < 5; r++)
        for (int c = 0; c < 5; c++)
            if (!b[r, c].Marked) sum += b[r, c].Val;
    return sum * lastDraw;
}

var won = new HashSet<int>();
int? firstScore = null;
int? lastScore = null;

foreach (int draw in draws)
{
    for (int idx = 0; idx < boards.Count; idx++)
    {
        if (won.Contains(idx)) continue;
        var b = boards[idx];
        for (int r = 0; r < 5; r++)
            for (int c = 0; c < 5; c++)
                if (b[r, c].Val == draw) b[r, c].Marked = true;

        if (IsWinner(b))
        {
            int s = Score(b, draw);
            firstScore ??= s;
            lastScore = s;
            won.Add(idx);
        }
    }
}

Console.WriteLine($"Day 4 - Part 1: {firstScore}");
Console.WriteLine($"Day 4 - Part 2: {lastScore}");
