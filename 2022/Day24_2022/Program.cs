using System;
using System.Collections.Generic;
using System.IO;

static int Gcd(int a, int b)
{
    while (b != 0)
    {
        int t = a % b;
        a = b;
        b = t;
    }
    return a;
}

static int Lcm(int a, int b) => a / Gcd(a, b) * b;

var lines = new List<string>();
foreach (var l in File.ReadAllLines("Day24_2022.txt"))
    if (!string.IsNullOrWhiteSpace(l)) lines.Add(l.TrimEnd('\r', '\n'));

int h = lines.Count - 2;
int w = lines[0].Length - 2;
int period = Lcm(h, w);

var blizzards = new List<(int R, int C, char D)>();
for (int r = 1; r <= h; r++)
{
    for (int c = 1; c <= w; c++)
    {
        char ch = lines[r][c];
        if (ch is '^' or 'v' or '<' or '>')
            blizzards.Add((r - 1, c - 1, ch));
    }
}

var blockedAt = new HashSet<(int R, int C)>[period];
for (int t = 0; t < period; t++)
{
    var set = new HashSet<(int R, int C)>();
    foreach (var (br, bc, d) in blizzards)
    {
        int rr = br, cc = bc;
        if (d == '^') rr = (((br - t) % h) + h) % h;
        else if (d == 'v') rr = (br + t) % h;
        else if (d == '<') cc = (((bc - t) % w) + w) % w;
        else if (d == '>') cc = (bc + t) % w;
        set.Add((rr, cc));
    }
    blockedAt[t] = set;
}

(int R, int C) start = (-1, 0);
(int R, int C) goal = (h, w - 1);
(int Dr, int Dc)[] moves = [(0, 0), (-1, 0), (1, 0), (0, -1), (0, 1)];

int Bfs((int R, int C) src, (int R, int C) dst, int startT)
{
    var visited = new HashSet<(int ModT, int R, int C)> { (startT % period, src.R, src.C) };
    var queue = new Queue<(int T, int R, int C)>();
    queue.Enqueue((startT, src.R, src.C));

    while (queue.Count > 0)
    {
        var (t, r, c) = queue.Dequeue();
        if ((r, c) == dst) return t;

        int nt = t + 1;
        var blocked = blockedAt[nt % period];

        foreach (var (dr, dc) in moves)
        {
            int nr = r + dr, nc = c + dc;
            bool isEndpoint = (nr, nc) == src || (nr, nc) == dst;
            if (!isEndpoint)
            {
                if (nr < 0 || nr >= h || nc < 0 || nc >= w) continue;
                if (blocked.Contains((nr, nc))) continue;
            }

            var st = (nt % period, nr, nc);
            if (visited.Add(st))
                queue.Enqueue((nt, nr, nc));
        }
    }

    return -1;
}

int leg1 = Bfs(start, goal, 0);
int leg2 = Bfs(goal, start, leg1);
int leg3 = Bfs(start, goal, leg2);

Console.WriteLine($"Part 1: {leg1} | Part 2: {leg3}");