using System;
using System.Collections.Generic;
using System.IO;

record Point(int R, int C);

class Program
{
    static HashSet<Point> ParseTrees(string text)
    {
        var trees = new HashSet<Point>();
        var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        for (int r = 0; r < lines.Length; r++)
        {
            string line = lines[r].Trim();
            for (int c = 0; c < line.Length; c++)
            {
                if (line[c] == '#')
                {
                    trees.Add(new Point(r, c));
                }
            }
        }
        return trees;
    }

    static int Part1(HashSet<Point> trees)
    {
        int count = 0;
        var byRow = new Dictionary<int, List<int>>();

        foreach (var p in trees)
        {
            if (!byRow.TryGetValue(p.R, out var cols))
            {
                cols = new List<int>();
                byRow[p.R] = cols;
            }
            cols.Add(p.C);
        }

        foreach (var (r, cols) in byRow)
        {
            cols.Sort();
            for (int i = 0; i < cols.Count; i++)
            {
                for (int j = i + 1; j < cols.Count; j++)
                {
                    int c1 = cols[i];
                    int c2 = cols[j];
                    int d = c2 - c1;

                    if (trees.Contains(new Point(r + d, c1)) &&
                        trees.Contains(new Point(r + d, c2)))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    static int Part2(HashSet<Point> trees)
    {
        var treeList = new List<Point>(trees);
        int directedMatches = 0;

        foreach (var p1 in treeList)
        {
            foreach (var p2 in treeList)
            {
                if (p1 == p2) continue;

                int dr = p2.R - p1.R;
                int dc = p2.C - p1.C;

                var p3 = new Point(p1.R - dc, p1.C + dr);
                var p4 = new Point(p2.R - dc, p2.C + dr);

                if (trees.Contains(p3) && trees.Contains(p4))
                {
                    directedMatches++;
                }
            }
        }

        return directedMatches / 4;
    }

    static void Main()
    {
        string input = File.ReadAllText("Day03_2026");
        var trees = ParseTrees(input);

        Console.WriteLine($"Parte 1: {Part1(trees)}");
        Console.WriteLine($"Parte 2: {Part2(trees)}");
    }
}