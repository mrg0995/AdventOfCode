using System;
using System.Collections.Generic;
using System.IO;

static int Sign(int x) => Math.Sign(x);

static (char Dir, int Steps)[] ParseMoves(string path)
{
    var list = new List<(char, int)>();
    foreach (var line in File.ReadAllLines(path))
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        list.Add((parts[0][0], int.Parse(parts[1])));
    }
    return list.ToArray();
}

static int Simulate((char Dir, int Steps)[] moves, int length)
{
    var rope = new (int X, int Y)[length];
    var visited = new HashSet<(int, int)> { rope[^1] };

    foreach (var (dir, steps) in moves)
    {
        (int dx, int dy) = dir switch
        {
            'U' => (0, 1),
            'D' => (0, -1),
            'L' => (-1, 0),
            'R' => (1, 0),
            _ => throw new ArgumentException($"Invalid dir: {dir}")
        };

        for (int s = 0; s < steps; s++)
        {
            rope[0] = (rope[0].X + dx, rope[0].Y + dy);

            for (int i = 1; i < length; i++)
            {
                int ox = rope[i - 1].X - rope[i].X;
                int oy = rope[i - 1].Y - rope[i].Y;
                if (Math.Abs(ox) > 1 || Math.Abs(oy) > 1)
                {
                    rope[i] = (rope[i].X + Sign(ox), rope[i].Y + Sign(oy));
                }
            }

            visited.Add(rope[^1]);
        }
    }

    return visited.Count;
}

var moves = ParseMoves("Day09_2022.txt");
Console.WriteLine($"Part 1: {Simulate(moves, 2)} | Part 2: {Simulate(moves, 10)}");