using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

class Program
{
    [Flags]
    enum Dir
    {
        None = 0,
        Up = 1,
        Down = 2,
        Left = 4,
        Right = 8
    }

    static readonly Dir[] AllDirs = { Dir.Up, Dir.Down, Dir.Left, Dir.Right };
    static readonly char[] AllTiles = { '|', '-', 'F', '7', 'L', 'J' };

    static readonly Dictionary<char, Dir> TileDirs = new()
    {
        ['|'] = Dir.Up | Dir.Down,
        ['-'] = Dir.Left | Dir.Right,
        ['F'] = Dir.Down | Dir.Right,
        ['7'] = Dir.Down | Dir.Left,
        ['L'] = Dir.Up | Dir.Right,
        ['J'] = Dir.Up | Dir.Left
    };

    static readonly Dictionary<char, long> BaseTime = new()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    };

    static (int dr, int dc) Delta(Dir d) => d switch
    {
        Dir.Up => (-1, 0),
        Dir.Down => (1, 0),
        Dir.Left => (0, -1),
        Dir.Right => (0, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(d))
    };

    static Dir Opposite(Dir d) => d switch
    {
        Dir.Up => Dir.Down,
        Dir.Down => Dir.Up,
        Dir.Left => Dir.Right,
        Dir.Right => Dir.Left,
        _ => throw new ArgumentOutOfRangeException(nameof(d))
    };

    static string[] ParseLines(string text) =>
        text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd())
            .Where(l => l.Length > 0)
            .ToArray();

    static HashSet<char>?[,] BuildInitialDomains(string[] lines)
    {
        int rows = lines.Length;
        int cols = lines[0].Length;
        var possible = new HashSet<char>?[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = lines[r][c];
                if (ch == '#')
                {
                    possible[r, c] = null;
                }
                else if (ch == '.')
                {
                    possible[r, c] = new HashSet<char>(AllTiles);
                }
                else if (TileDirs.ContainsKey(ch))
                {
                    possible[r, c] = new HashSet<char> { ch };
                }
                else
                {
                    throw new FormatException($"Carácter inesperado '{ch}' en ({r}, {c})");
                }
            }
        }
        return possible;
    }

    static bool Propagate(HashSet<char>?[,] possible)
    {
        int rows = possible.GetLength(0);
        int cols = possible.GetLength(1);
        bool changed = true;

        while (changed)
        {
            changed = false;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var cands = possible[r, c];
                    if (cands == null) continue;
                    if (cands.Count == 0) return false;

                    Dir mustConnect = Dir.None;
                    Dir cannotConnect = Dir.None;

                    foreach (Dir d in AllDirs)
                    {
                        var (dr, dc) = Delta(d);
                        int nr = r + dr;
                        int nc = c + dc;

                        if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || possible[nr, nc] == null)
                        {
                            cannotConnect |= d;
                        }
                        else
                        {
                            var nbCands = possible[nr, nc]!;
                            if (nbCands.Count == 0) return false;
                            Dir opp = Opposite(d);

                            bool allHaveOpp = true;
                            bool noneHaveOpp = true;
                            foreach (char t in nbCands)
                            {
                                bool has = (TileDirs[t] & opp) != 0;
                                if (!has) allHaveOpp = false;
                                if (has) noneHaveOpp = false;
                            }

                            if (allHaveOpp) mustConnect |= d;
                            else if (noneHaveOpp) cannotConnect |= d;
                        }
                    }

                    var newCands = new HashSet<char>();
                    foreach (char t in cands)
                    {
                        Dir td = TileDirs[t];
                        if ((td & mustConnect) == mustConnect && (td & cannotConnect) == Dir.None)
                        {
                            newCands.Add(t);
                        }
                    }

                    if (newCands.Count == 0) return false;

                    if (newCands.Count < cands.Count)
                    {
                        possible[r, c] = newCands;
                        changed = true;
                    }
                }
            }
        }
        return true;
    }

    static long ComputePrintTime(char[,] board)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        long total = 0;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = board[r, c];
                if (BaseTime.TryGetValue(ch, out long bt))
                {
                    total += bt * (1L + r + 1000L * c);
                }
            }
        }
        return total;
    }

    static long SolvePart1(string text)
    {
        var lines = ParseLines(text);
        var possible = BuildInitialDomains(lines);
        if (!Propagate(possible))
        {
            throw new InvalidOperationException("Contradicción al propagar en Parte 1.");
        }

        int rows = possible.GetLength(0);
        int cols = possible.GetLength(1);
        var deduced = new char[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                var cell = possible[r, c];
                if (cell == null) deduced[r, c] = '#';
                else if (cell.Count == 1) deduced[r, c] = cell.First();
                else deduced[r, c] = '.';
            }
        }
        return ComputePrintTime(deduced);
    }

    static bool IsSingleClosedLoop(char[,] board)
    {
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);
        int trackCount = 0;
        (int r, int c) start = (-1, -1);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (TileDirs.ContainsKey(board[r, c]))
                {
                    if (trackCount == 0) start = (r, c);
                    trackCount++;
                }
            }
        }

        if (trackCount == 0) return false;

        var visited = new HashSet<(int, int)> { start };
        var stack = new Stack<(int r, int c)>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            Dir dirs = TileDirs[board[r, c]];
            foreach (Dir d in AllDirs)
            {
                if ((dirs & d) == 0) continue;
                var (dr, dc) = Delta(d);
                int nr = r + dr;
                int nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) return false;
                if (!TileDirs.TryGetValue(board[nr, nc], out Dir nbDirs)) return false;
                if ((nbDirs & Opposite(d)) == 0) return false;

                if (visited.Add((nr, nc)))
                {
                    stack.Push((nr, nc));
                }
            }
        }

        return visited.Count == trackCount;
    }

    static HashSet<char>?[,] CloneDomains(HashSet<char>?[,] src)
    {
        int rows = src.GetLength(0);
        int cols = src.GetLength(1);
        var copy = new HashSet<char>?[rows, cols];
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                copy[r, c] = src[r, c] != null ? new HashSet<char>(src[r, c]!) : null;
            }
        }
        return copy;
    }

    static long SolvePart2(string text)
    {
        var lines = ParseLines(text);
        int rows = lines.Length;
        int cols = lines[0].Length;
        var possible = BuildInitialDomains(lines);
        if (!Propagate(possible))
        {
            throw new InvalidOperationException("Contradicción inicial en Parte 2.");
        }

        int totalTracks = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (possible[r, c] != null) totalTracks++;
            }
        }

        char[,]? Dfs(HashSet<char>?[,] dom)
        {
            int bestR = -1, bestC = -1, bestLen = 10;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var cell = dom[r, c];
                    if (cell != null && cell.Count > 1 && cell.Count < bestLen)
                    {
                        bestLen = cell.Count;
                        bestR = r;
                        bestC = c;
                    }
                }
            }

            if (bestR == -1)
            {
                var board = new char[rows, cols];
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        board[r, c] = dom[r, c] == null ? '#' : dom[r, c]!.First();
                    }
                }
                return IsSingleClosedLoop(board) ? board : null;
            }

            foreach (char tile in dom[bestR, bestC]!)
            {
                var nxtDom = CloneDomains(dom);
                nxtDom[bestR, bestC] = new HashSet<char> { tile };
                if (!Propagate(nxtDom))
                {
                    continue;
                }

                int[] uf = new int[rows * cols];
                for (int i = 0; i < uf.Length; i++) uf[i] = i;

                int Find(int x)
                {
                    while (uf[x] != x)
                    {
                        uf[x] = uf[uf[x]];
                        x = uf[x];
                    }
                    return x;
                }

                bool earlySubcycle = false;
                int fixedCount = 0;

                for (int r = 0; r < rows && !earlySubcycle; r++)
                {
                    for (int c = 0; c < cols && !earlySubcycle; c++)
                    {
                        var cell = nxtDom[r, c];
                        if (cell != null && cell.Count == 1)
                        {
                            fixedCount++;
                            Dir td = TileDirs[cell.First()];
                            int uIdx = r * cols + c;

                            foreach (Dir d in new[] { Dir.Up, Dir.Left })
                            {
                                if ((td & d) == 0) continue;
                                var (dr, dc) = Delta(d);
                                int vIdx = (r + dr) * cols + (c + dc);
                                int ru = Find(uIdx);
                                int rv = Find(vIdx);
                                if (ru == rv)
                                {
                                    if (fixedCount < totalTracks)
                                    {
                                        earlySubcycle = true;
                                        break;
                                    }
                                }
                                else
                                {
                                    uf[ru] = rv;
                                }
                            }
                        }
                    }
                }

                if (earlySubcycle)
                {
                    continue;
                }

                var res = Dfs(nxtDom);
                if (res != null)
                {
                    return res;
                }
            }

            return null;
        }

        var solvedBoard = Dfs(possible);
        if (solvedBoard == null)
        {
            throw new InvalidOperationException("No se encontró un ciclo único válido.");
        }

        return ComputePrintTime(solvedBoard);
    }

    static void Main()
    {
        string path = "Day09_2026.txt";
        string content = File.ReadAllText(path);

        Console.WriteLine($"Parte 1 (microsegundos): {SolvePart1(content)}");
        Console.WriteLine($"Parte 2 (microsegundos): {SolvePart2(content)}");
    }
}