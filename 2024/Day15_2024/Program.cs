using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day15_2024.txt";

string raw = File.ReadAllText(inputFile).Replace("\r\n", "\n").Trim();
var parts = raw.Split("\n\n");
string[] mapLines = parts[0].Split('\n', StringSplitOptions.RemoveEmptyEntries);
string moves = string.Concat(parts[1].Split('\n', StringSplitOptions.RemoveEmptyEntries));

(int dr, int dc) GetDir(char mv) => mv switch
{
    '^' => (-1, 0),
    'v' => (1, 0),
    '<' => (0, -1),
    '>' => (0, 1),
    _ => (0, 0)
};

long SolvePart1()
{
    int rows = mapLines.Length;
    int cols = mapLines[0].Length;
    char[,] grid = new char[rows, cols];
    int rr = 0, rc = 0;

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            char ch = mapLines[r][c];
            if (ch == '@') { rr = r; rc = c; grid[r, c] = '.'; }
            else grid[r, c] = ch;
        }
    }

    foreach (char mv in moves)
    {
        var (dr, dc) = GetDir(mv);
        int nr = rr + dr, nc = rc + dc;
        if (grid[nr, nc] == '#') continue;
        if (grid[nr, nc] == '.') { rr = nr; rc = nc; continue; }

        int br = nr, bc = nc;
        while (grid[br, bc] == 'O') { br += dr; bc += dc; }
        if (grid[br, bc] == '.')
        {
            grid[br, bc] = 'O';
            grid[nr, nc] = '.';
            rr = nr;
            rc = nc;
        }
    }

    long gps = 0;
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            if (grid[r, c] == 'O') gps += 100L * r + c;
    return gps;
}

long SolvePart2()
{
    int rows = mapLines.Length;
    int cols = mapLines[0].Length * 2;
    char[,] grid = new char[rows, cols];
    int rr = 0, rc = 0;

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < mapLines[0].Length; c++)
        {
            char ch = mapLines[r][c];
            if (ch == '#') { grid[r, c * 2] = '#'; grid[r, c * 2 + 1] = '#'; }
            else if (ch == 'O') { grid[r, c * 2] = '['; grid[r, c * 2 + 1] = ']'; }
            else if (ch == '.') { grid[r, c * 2] = '.'; grid[r, c * 2 + 1] = '.'; }
            else if (ch == '@') { rr = r; rc = c * 2; grid[r, c * 2] = '.'; grid[r, c * 2 + 1] = '.'; }
        }
    }

    foreach (char mv in moves)
    {
        var (dr, dc) = GetDir(mv);
        int nr = rr + dr, nc = rc + dc;
        if (grid[nr, nc] == '#') continue;
        if (grid[nr, nc] == '.') { rr = nr; rc = nc; continue; }

        if (dr == 0)
        {
            int cScan = nc;
            while (grid[nr, cScan] is '[' or ']') cScan += dc;
            if (grid[nr, cScan] == '.')
            {
                int step = -dc;
                for (int curC = cScan; curC != nc; curC += step)
                {
                    grid[nr, curC] = grid[nr, curC + step];
                }
                grid[nr, nc] = '.';
                rr = nr;
                rc = nc;
            }
        }
        else
        {
            var toMove = new HashSet<(int r, int c)>();
            var queue = new Queue<(int r, int c)>();
            var seen = new HashSet<(int r, int c)>();

            if (grid[nr, nc] == '[') { queue.Enqueue((nr, nc)); queue.Enqueue((nr, nc + 1)); }
            else if (grid[nr, nc] == ']') { queue.Enqueue((nr, nc - 1)); queue.Enqueue((nr, nc)); }

            bool blocked = false;
            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                if (!seen.Add(cell)) continue;
                toMove.Add(cell);

                int tr = cell.r + dr;
                char target = grid[tr, cell.c];
                if (target == '#') { blocked = true; break; }
                if (target == '[') { queue.Enqueue((tr, cell.c)); queue.Enqueue((tr, cell.c + 1)); }
                else if (target == ']') { queue.Enqueue((tr, cell.c - 1)); queue.Enqueue((tr, cell.c)); }
            }

            if (!blocked)
            {
                var ordered = dr > 0
                    ? toMove.OrderByDescending(p => p.r).ToList()
                    : toMove.OrderBy(p => p.r).ToList();

                foreach (var (br, bc) in ordered)
                {
                    grid[br + dr, bc] = grid[br, bc];
                    grid[br, bc] = '.';
                }
                rr = nr;
                rc = nc;
            }
        }
    }

    long gps = 0;
    for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
            if (grid[r, c] == '[') gps += 100L * r + c;
    return gps;
}

Console.WriteLine($"Part 1: {SolvePart1()}");
Console.WriteLine($"Part 2: {SolvePart2()}");