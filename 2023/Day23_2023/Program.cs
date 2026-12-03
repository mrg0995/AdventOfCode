using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day23_2023.txt";
string[] grid = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

int rows = grid.Length;
int cols = grid[0].Length;
var start = (0, grid[0].IndexOf('.'));
var end = (rows - 1, grid[rows - 1].IndexOf('.'));

var slopes = new Dictionary<char, (int Dr, int Dc)>
{
    ['^'] = (-1, 0),
    ['v'] = (1, 0),
    ['<'] = (0, -1),
    ['>'] = (0, 1)
};
var allDirs = new (int Dr, int Dc)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };

int LongestHike(bool ignoreSlopes)
{
    var junctions = new HashSet<(int R, int C)> { start, end };
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (grid[r][c] == '#') continue;
            int neighbors = 0;
            foreach (var (dr, dc) in allDirs)
            {
                int nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != '#')
                    neighbors++;
            }
            if (neighbors >= 3) junctions.Add((r, c));
        }
    }

    var jList = junctions.ToList();
    var jIdx = jList.Select((pos, idx) => (pos, idx)).ToDictionary(x => x.pos, x => x.idx);
    var adj = Enumerable.Range(0, jList.Count).Select(_ => new List<(int To, int Dist)>()).ToArray();

    foreach (var (jr, jc) in jList)
    {
        int u = jIdx[(jr, jc)];
        var stack = new Stack<(int R, int C, int Dist)>();
        var seen = new HashSet<(int R, int C)> { (jr, jc) };
        stack.Push((jr, jc, 0));

        while (stack.Count > 0)
        {
            var (r, c, dist) = stack.Pop();
            if (dist > 0 && junctions.Contains((r, c)))
            {
                adj[u].Add((jIdx[(r, c)], dist));
                continue;
            }

            char ch = grid[r][c];
            var dirs = (!ignoreSlopes && slopes.TryGetValue(ch, out var sd)) ? new[] { sd } : allDirs;

            foreach (var (dr, dc) in dirs)
            {
                int nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] != '#' && seen.Add((nr, nc)))
                    stack.Push((nr, nc, dist + 1));
            }
        }
    }

    int startI = jIdx[start];
    int endI = jIdx[end];
    int best = 0;

    void Dfs(int u, long mask, int totalDist)
    {
        if (u == endI)
        {
            if (totalDist > best) best = totalDist;
            return;
        }
        foreach (var (v, w) in adj[u])
        {
            long bit = 1L << v;
            if ((mask & bit) == 0)
                Dfs(v, mask | bit, totalDist + w);
        }
    }

    Dfs(startI, 1L << startI, 0);
    return best;
}

Console.WriteLine($"Part 1: {LongestHike(false)}");
Console.WriteLine($"Part 2: {LongestHike(true)}");