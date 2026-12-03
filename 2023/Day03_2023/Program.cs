using System;
using System.Collections.Generic;
using System.IO;

string inputPath = "Day03_2023.txt";
string[] grid = File.ReadAllLines(inputPath);

int rows = grid.Length;
int cols = rows > 0 ? grid[0].Length : 0;

int part1 = 0;
var gearParts = new Dictionary<(int R, int C), List<int>>();

for (int r = 0; r < rows; r++)
{
    int c = 0;
    while (c < cols)
    {
        if (char.IsDigit(grid[r][c]))
        {
            int start = c;
            while (c < cols && char.IsDigit(grid[r][c])) c++;
            int num = int.Parse(grid[r][start..c]);

            var symbols = new HashSet<(int R, int C)>();
            var stars = new HashSet<(int R, int C)>();

            for (int rr = Math.Max(0, r - 1); rr <= Math.Min(rows - 1, r + 1); rr++)
            {
                for (int cc = Math.Max(0, start - 1); cc <= Math.Min(cols - 1, c); cc++)
                {
                    char ch = grid[rr][cc];
                    if (!char.IsDigit(ch) && ch != '.')
                    {
                        symbols.Add((rr, cc));
                        if (ch == '*') stars.Add((rr, cc));
                    }
                }
            }

            if (symbols.Count > 0) part1 += num;

            foreach (var star in stars)
            {
                if (!gearParts.TryGetValue(star, out var list))
                {
                    list = new List<int>();
                    gearParts[star] = list;
                }
                list.Add(num);
            }
        }
        else
        {
            c++;
        }
    }
}

long part2 = 0;
foreach (var nums in gearParts.Values)
{
    if (nums.Count == 2)
        part2 += (long)nums[0] * nums[1];
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");