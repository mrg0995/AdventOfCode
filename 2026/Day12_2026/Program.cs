using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class RecursiveWorkshop
{
    const long INF = long.MaxValue / 4;

    class Room
    {
        public string[] RecursiveGrid;
        public string[] MundaneGrid;
    }

    static Dictionary<string, Room> ParseInput(string text)
    {
        var rooms = new Dictionary<string, Room>();
        var parts = Regex.Split(text.Trim(), @"Room ""([^""]+)"":");
        for (int i = 1; i < parts.Length; i += 2)
        {
            string name = parts[i].Trim();
            var blocks = parts[i + 1].Trim()
                .Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(b => b.Trim().Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(l => l.Trim()).ToArray())
                .ToArray();

            rooms[name] = new Room
            {
                RecursiveGrid = blocks[0],
                MundaneGrid = blocks[1]
            };
        }
        return rooms;
    }

    static long[,] ComputeMundaneDistances(string[] grid)
    {
        int R = grid.Length, C = grid[0].Length;
        var doors = new Dictionary<int, (int r, int c)>();

        for (int c = 0; c < C; c++)
        {
            if (grid[0][c] == '.') doors[0] = (0, c);
            if (grid[R - 1][c] == '.') doors[1] = (R - 1, c);
        }
        for (int r = 0; r < R; r++)
        {
            if (grid[r][0] == '.') doors[2] = (r, 0);
            if (grid[r][C - 1] == '.') doors[3] = (r, C - 1);
        }

        var distMatrix = new long[4, 4];
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++)
                distMatrix[i, j] = INF;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        foreach (var kvp in doors)
        {
            int startDir = kvp.Key;
            var startPos = kvp.Value;
            var q = new Queue<(int r, int c, int d)>();
            var visited = new Dictionary<(int, int), int>();

            q.Enqueue((startPos.r, startPos.c, 0));
            visited[startPos] = 0;

            while (q.Count > 0)
            {
                var (r, c, d) = q.Dequeue();
                for (int i = 0; i < 4; i++)
                {
                    int nr = r + dr[i], nc = c + dc[i];
                    if (nr >= 0 && nr < R && nc >= 0 && nc < C && grid[nr][nc] == '.')
                    {
                        if (!visited.ContainsKey((nr, nc)))
                        {
                            visited[(nr, nc)] = d + 1;
                            q.Enqueue((nr, nc, d + 1));
                        }
                    }
                }
            }

            foreach (var endKvp in doors)
            {
                if (visited.TryGetValue(endKvp.Value, out int d))
                    distMatrix[startDir, endKvp.Key] = d;
            }
        }

        return distMatrix;
    }

    static Dictionary<string, long[,]> ExpandLevel(
        Dictionary<string, Room> rooms,
        Dictionary<string, long[,]> prevDists)
    {
        var nextDists = new Dictionary<string, long[,]>();
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };
        int[] oppSide = { 1, 0, 3, 2 };

        foreach (var kvp in rooms)
        {
            string name = kvp.Key;
            string[] recGrid = kvp.Value.RecursiveGrid;
            int R = recGrid.Length, C = recGrid[0].Length;

            var distMatrix = new long[4, 4];
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++)
                    distMatrix[i, j] = INF;

            for (int startDir = 0; startDir < 4; startDir++)
            {
                var pq = new PriorityQueue<(int r, int c, int side), long>();
                var visited = new long[R, C, 4];
                for (int r = 0; r < R; r++)
                    for (int c = 0; c < C; c++)
                        for (int s = 0; s < 4; s++)
                            visited[r, c, s] = INF;

                if (startDir == 0)
                    for (int c = 0; c < C; c++) { visited[0, c, 0] = 0; pq.Enqueue((0, c, 0), 0); }
                else if (startDir == 1)
                    for (int c = 0; c < C; c++) { visited[R - 1, c, 1] = 0; pq.Enqueue((R - 1, c, 1), 0); }
                else if (startDir == 2)
                    for (int r = 0; r < R; r++) { visited[r, 0, 2] = 0; pq.Enqueue((r, 0, 2), 0); }
                else
                    for (int r = 0; r < R; r++) { visited[r, C - 1, 3] = 0; pq.Enqueue((r, C - 1, 3), 0); }

                while (pq.Count > 0)
                {
                    pq.TryDequeue(out var state, out long cost);
                    int r = state.r, c = state.c, side = state.side;

                    if (cost > visited[r, c, side]) continue;

                    string roomType = recGrid[r][c].ToString();
                    var internalCosts = prevDists[roomType];

                    for (int nextSide = 0; nextSide < 4; nextSide++)
                    {
                        if (internalCosts[side, nextSide] < INF)
                        {
                            long newCost = cost + internalCosts[side, nextSide];
                            if (newCost < visited[r, c, nextSide])
                            {
                                visited[r, c, nextSide] = newCost;
                                pq.Enqueue((r, c, nextSide), newCost);
                            }
                        }
                    }

                    int nr = r + dr[side], nc = c + dc[side], nSide = oppSide[side];
                    if (nr >= 0 && nr < R && nc >= 0 && nc < C)
                    {
                        if (cost + 1 < visited[nr, nc, nSide])
                        {
                            visited[nr, nc, nSide] = cost + 1;
                            pq.Enqueue((nr, nc, nSide), cost + 1);
                        }
                    }
                }

                for (int c = 0; c < C; c++)
                {
                    distMatrix[startDir, 0] = Math.Min(distMatrix[startDir, 0], visited[0, c, 0]);
                    distMatrix[startDir, 1] = Math.Min(distMatrix[startDir, 1], visited[R - 1, c, 1]);
                }
                for (int r = 0; r < R; r++)
                {
                    distMatrix[startDir, 2] = Math.Min(distMatrix[startDir, 2], visited[r, 0, 2]);
                    distMatrix[startDir, 3] = Math.Min(distMatrix[startDir, 3], visited[r, C - 1, 3]);
                }
            }

            nextDists[name] = distMatrix;
        }

        return nextDists;
    }

    static long SolveFromFile(string filePath, int expansions = 8)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"No se encontró el archivo en: {Path.GetFullPath(filePath)}");
        }

        string puzzleInput = File.ReadAllText(filePath);
        var rooms = ParseInput(puzzleInput);
        var dists = rooms.ToDictionary(
            kvp => kvp.Key,
            kvp => ComputeMundaneDistances(kvp.Value.MundaneGrid)
        );

        for (int i = 0; i <= expansions; i++)
        {
            dists = ExpandLevel(rooms, dists);
        }

        return dists["T"][2, 3];
    }

    static void Main()
    {
        string rutaArchivo = "Day12_2026.txt";

        try
        {
            long resultado = SolveFromFile(rutaArchivo, 8);
            Console.WriteLine($"Pasos mínimos (8 expansiones): {resultado}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}