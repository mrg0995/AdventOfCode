using System;
using System.Collections.Generic;
using System.IO;

var lines = File.ReadAllLines("Day12_2022.txt");
var nonEmpty = new List<string>();
foreach (var l in lines)
    if (!string.IsNullOrWhiteSpace(l)) nonEmpty.Add(l.Trim());

int rows = nonEmpty.Count;
int cols = nonEmpty[0].Length;
var grid = new int[rows, cols];
(int R, int C) start = (0, 0), end = (0, 0);

for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        char ch = nonEmpty[r][c];
        if (ch == 'S')
        {
            start = (r, c);
            grid[r, c] = 0;
        }
        else if (ch == 'E')
        {
            end = (r, c);
            grid[r, c] = 25;
        }
        else
        {
            grid[r, c] = ch - 'a';
        }
    }
}

var dist = new int[rows, cols];
for (int r = 0; r < rows; r++)
    for (int c = 0; c < cols; c++)
        dist[r, c] = -1;

var queue = new Queue<(int R, int C)>();
dist[end.R, end.C] = 0;
queue.Enqueue(end);

int[] dr = [-1, 1, 0, 0];
int[] dc = [0, 0, -1, 1];

while (queue.Count > 0)
{
    var (r, c) = queue.Dequeue();
    int curD = dist[r, c];
    int curE = grid[r, c];

    for (int k = 0; k < 4; k++)
    {
        int nr = r + dr[k];
        int nc = c + dc[k];
        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && dist[nr, nc] == -1)
        {
            if (grid[nr, nc] >= curE - 1)
            {
                dist[nr, nc] = curD + 1;
                queue.Enqueue((nr, nc));
            }
        }
    }
}

int part1 = dist[start.R, start.C];
int bestA = int.MaxValue;
for (int r = 0; r < rows; r++)
{
    for (int c = 0; c < cols; c++)
    {
        if (grid[r, c] == 0 && dist[r, c] != -1 && dist[r, c] < bestA)
            bestA = dist[r, c];
    }
}

Console.WriteLine($"Part 1: {part1} | Part 2: {(bestA == int.MaxValue ? -1 : bestA)}");