var grid = File.ReadAllLines("Day11_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.ToCharArray())
    .ToArray();

int rows = grid.Length, cols = grid[0].Length;
(int dr, int dc)[] dirs = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)];

char[][] Clone(char[][] b) => b.Select(r => (char[])r.Clone()).ToArray();

bool Step(char[][] board, char[][] nxt, bool sight, int threshold)
{
    bool changed = false;
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            char ch = board[r][c];
            if (ch == '.') { nxt[r][c] = '.'; continue; }
            int occ = 0;
            foreach (var (dr, dc) in dirs)
            {
                int nr = r + dr, nc = c + dc;
                if (sight)
                {
                    while (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] == '.')
                    {
                        nr += dr;
                        nc += dc;
                    }
                }
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && board[nr][nc] == '#')
                    occ++;
            }
            if (ch == 'L' && occ == 0) { nxt[r][c] = '#'; changed = true; }
            else if (ch == '#' && occ >= threshold) { nxt[r][c] = 'L'; changed = true; }
            else nxt[r][c] = ch;
        }
    }
    return changed;
}

int Simulate(bool sight, int threshold)
{
    var cur = Clone(grid);
    var nxt = Clone(grid);
    while (Step(cur, nxt, sight, threshold))
    {
        (cur, nxt) = (nxt, cur);
    }
    return cur.Sum(r => r.Count(ch => ch == '#'));
}

Console.WriteLine($"Parte 1: {Simulate(false, 4)}");
Console.WriteLine($"Parte 2: {Simulate(true, 5)}");