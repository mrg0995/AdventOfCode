using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static readonly (int dr, int dc)[] Directions =
    [
        (-1, 0),
        (1, 0), 
        (0, -1),
        (0, 1) 
    ];

    static void Main()
    {
        string rawInput = File.Exists("Day10_2026.txt")
            ? File.ReadAllText("Day10_2026.txt")
            : GetExampleInput();

        var regions = rawInput
            .Replace("\r\n", "\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(block => block.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            .ToArray();

        int count = regions.Length;
        var part1Steps = new int[count];
        var part2Steps = new int[count];

        Parallel.For(0, count, i =>
        {
            part1Steps[i] = SolvePart1Region(regions[i]);
            part2Steps[i] = SolvePart2Region(regions[i]);
        });

        long productPart1 = 1;
        long productPart2 = 1;

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Región {i + 1}: Parte 1 = {part1Steps[i]} | Parte 2 = {part2Steps[i]}");
            productPart1 *= part1Steps[i];
            productPart2 *= part2Steps[i];
        }

        Console.WriteLine($"\nTotal Parte 1 (producto): {productPart1}");
        Console.WriteLine($"Total Parte 2 (producto): {productPart2}");
    }

    static int SolvePart1Region(string[] grid)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        var robots = new List<(int r, int c)>();
        var shelters = new List<(int r, int c)>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = grid[r][c];
                if (ch == '@') robots.Add((r, c));
                else if (ch == 'S') shelters.Add((r, c));
            }
        }

        int n = robots.Count;
        int m = shelters.Count;
        int[,] costMatrix = new int[n, m];

        for (int i = 0; i < n; i++)
        {
            var dist = GetShortestDistances(grid, robots[i]);
            for (int j = 0; j < m; j++)
            {
                costMatrix[i, j] = dist.TryGetValue(shelters[j], out int d) ? d : 1_000_000;
            }
        }

        return HungarianAlgorithm(costMatrix);
    }

    static Dictionary<(int r, int c), int> GetShortestDistances(string[] grid, (int r, int c) start)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;
        var dist = new Dictionary<(int r, int c), int> { [start] = 0 };
        var queue = new Queue<(int r, int c)>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            int d = dist[(r, c)];

            foreach (var (dr, dc) in Directions)
            {
                int nr = r + dr;
                int nc = c + dc;

                if ((uint)nr < (uint)rows && (uint)nc < (uint)cols && grid[nr][nc] != '#')
                {
                    var next = (nr, nc);
                    if (!dist.ContainsKey(next))
                    {
                        dist[next] = d + 1;
                        queue.Enqueue(next);
                    }
                }
            }
        }

        return dist;
    }

    static int HungarianAlgorithm(int[,] costMatrix)
    {
        int n = costMatrix.GetLength(0);
        int m = costMatrix.GetLength(1);
        int[] u = new int[n + 1];
        int[] v = new int[m + 1];
        int[] p = new int[m + 1];
        int[] way = new int[m + 1];

        for (int i = 1; i <= n; i++)
        {
            p[0] = i;
            int j0 = 0;
            int[] minv = new int[m + 1];
            Array.Fill(minv, int.MaxValue);
            bool[] used = new bool[m + 1];

            do
            {
                used[j0] = true;
                int i0 = p[j0];
                int delta = int.MaxValue;
                int j1 = 0;

                for (int j = 1; j <= m; j++)
                {
                    if (!used[j])
                    {
                        int cur = costMatrix[i0 - 1, j - 1] - u[i0] - v[j];
                        if (cur < minv[j])
                        {
                            minv[j] = cur;
                            way[j] = j0;
                        }
                        if (minv[j] < delta)
                        {
                            delta = minv[j];
                            j1 = j;
                        }
                    }
                }

                for (int j = 0; j <= m; j++)
                {
                    if (used[j])
                    {
                        u[p[j]] += delta;
                        v[j] -= delta;
                    }
                    else
                    {
                        minv[j] -= delta;
                    }
                }
                j0 = j1;
            } while (p[j0] != 0);

            do
            {
                int j1 = way[j0];
                p[j0] = p[j1];
                j0 = j1;
            } while (j0 != 0);
        }

        return -v[0];
    }

    static int SolvePart2Region(string[] grid)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        var initialRobots = new List<int>();
        var shelters = new HashSet<int>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int pos = r * cols + c;
                char ch = grid[r][c];
                if (ch == '@') initialRobots.Add(pos);
                else if (ch == 'S') shelters.Add(pos);
            }
        }

        initialRobots.Sort();
        int k = initialRobots.Count;
        bool usePackedKey = k <= 8 && rows <= 256 && cols <= 256;

        var startArray = initialRobots.ToArray();
        var queue = new Queue<(int[] state, int steps)>();
        queue.Enqueue((startArray, 0));

        var visitedPacked = usePackedKey ? new HashSet<ulong>() : null;
        var visitedFallback = !usePackedKey ? new HashSet<StateKey>() : null;

        if (usePackedKey)
            visitedPacked!.Add(PackState(startArray, cols));
        else
            visitedFallback!.Add(new StateKey(startArray));

        while (queue.Count > 0)
        {
            var (curr, steps) = queue.Dequeue();

            bool allInShelters = true;
            for (int i = 0; i < k; i++)
            {
                if (!shelters.Contains(curr[i]))
                {
                    allInShelters = false;
                    break;
                }
            }

            if (allInShelters)
                return steps;

            foreach (var (dr, dc) in Directions)
            {
                int[] next = StepBroadcastSinglePass(curr, grid, rows, cols, dr, dc);
                Array.Sort(next);

                if (usePackedKey)
                {
                    ulong key = PackState(next, cols);
                    if (visitedPacked!.Add(key))
                        queue.Enqueue((next, steps + 1));
                }
                else
                {
                    var key = new StateKey(next);
                    if (visitedFallback!.Add(key))
                        queue.Enqueue((next, steps + 1));
                }
            }
        }

        return -1;
    }

    static int[] StepBroadcastSinglePass(int[] robots, string[] grid, int rows, int cols, int dr, int dc)
    {
        int k = robots.Length;
        int[] next = new int[k];
        var occupied = new HashSet<int>(k);

        int[] order = Enumerable.Range(0, k).ToArray();
        Array.Sort(order, (a, b) =>
        {
            int ra = robots[a] / cols, ca = robots[a] % cols;
            int rb = robots[b] / cols, cb = robots[b] % cols;
            if (dr != 0) return -dr * ra.CompareTo(rb);
            return -dc * ca.CompareTo(cb);             
        });

        bool[] decided = new bool[k];
        foreach (int idx in order)
        {
            int r = robots[idx] / cols;
            int c = robots[idx] % cols;
            int nr = r + dr;
            int nc = c + dc;
            int targetPos = nr * cols + nc;

            if ((uint)nr < (uint)rows && (uint)nc < (uint)cols &&
                grid[nr][nc] != '#' && !occupied.Contains(targetPos))
            {
                next[idx] = targetPos;
                occupied.Add(targetPos);
                decided[idx] = true;
            }
        }

        foreach (int idx in order)
        {
            if (!decided[idx])
            {
                next[idx] = robots[idx];
                occupied.Add(robots[idx]);
            }
        }

        return next;
    }

    static ulong PackState(int[] sortedPositions, int cols)
    {
        ulong packed = 0;
        for (int i = 0; i < sortedPositions.Length; i++)
        {
            int r = sortedPositions[i] / cols;
            int c = sortedPositions[i] % cols;
            ulong coord = (ulong)(((r & 0xFF) << 8) | (c & 0xFF));
            packed |= coord << (i * 16);
        }
        return packed;
    }

    readonly struct StateKey : IEquatable<StateKey>
    {
        private readonly int[] _positions;
        private readonly int _hash;

        public StateKey(int[] positions)
        {
            _positions = positions;
            int h = 17;
            for (int i = 0; i < positions.Length; i++)
                h = h * 31 + positions[i];
            _hash = h;
        }

        public bool Equals(StateKey other)
        {
            if (_positions.Length != other._positions.Length) return false;
            for (int i = 0; i < _positions.Length; i++)
                if (_positions[i] != other._positions[i]) return false;
            return true;
        }

        public override bool Equals(object? obj) => obj is StateKey other && Equals(other);
        public override int GetHashCode() => _hash;
    }

    static string GetExampleInput() => """
        ###################
        #@#...#@....#@....#
        #.#.#.#.###.#.#####
        #...#.#.#.#.#.#...#
        #.#####.#.#.#.#.#.#
        #....S#...#S#...#S#
        ###################

        #########################
        #@..#.#@....#@..#.#@....#
        #.###.#.#####.#.#.#####.#
        #.....#.#...#.#.#.#.#...#
        #####.#.#.###.###.#.#.###
        #....S#....S#....S#....S#
        #########################

        #########################
        #@..#...#@....#.#@......#
        #.#.#.#.#.#####.#.#.#####
        #.#...#.#.#.....#.#.....#
        #.#######.#.###.#.#####.#
        #...#...#.#...#.#.#...#.#
        #.#.#.###.###.#.#.###.#.#
        #.#....S#.....#S#...#..S#
        #########################
        """;
}