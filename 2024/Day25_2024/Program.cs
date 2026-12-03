using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day25_2024.txt";

string raw = File.ReadAllText(inputFile).Replace("\r\n", "\n").Trim();
var blocks = raw
    .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
    .Select(b => b.Split('\n', StringSplitOptions.RemoveEmptyEntries))
    .ToList();

var locks = new List<int[]>();
var keys = new List<int[]>();

foreach (var block in blocks)
{
    int rows = block.Length;
    int cols = block[0].Length;
    bool isLock = block[0].All(ch => ch == '#');

    var heights = new int[cols];
    if (isLock)
    {
        for (int c = 0; c < cols; c++)
        {
            int cnt = 0;
            for (int r = 1; r < rows; r++)
            {
                if (block[r][c] == '#') cnt++;
                else break;
            }
            heights[c] = cnt;
        }
        locks.Add(heights);
    }
    else
    {
        for (int c = 0; c < cols; c++)
        {
            int cnt = 0;
            for (int r = rows - 2; r >= 0; r--)
            {
                if (block[r][c] == '#') cnt++;
                else break;
            }
            heights[c] = cnt;
        }
        keys.Add(heights);
    }
}

int maxPinSum = blocks.Count > 0 ? blocks[0].Length - 2 : 5;
long part1 = 0;

foreach (var l in locks)
{
    foreach (var k in keys)
    {
        bool fits = true;
        for (int i = 0; i < l.Length; i++)
        {
            if (l[i] + k[i] > maxPinSum)
            {
                fits = false;
                break;
            }
        }
        if (fits) part1++;
    }
}

Console.WriteLine($"Part 1: {part1}");