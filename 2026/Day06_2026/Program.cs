using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static readonly (int dx, int dy)[] Dirs =
    {
        (1, 0), (-1, 0), (0, 1), (0, -1)
    };

    static Dictionary<int, HashSet<int>> ParseGraph(string text)
    {
        var adj = new Dictionary<int, HashSet<int>>();

        void EnsureNode(int n)
        {
            if (!adj.ContainsKey(n))
            {
                adj[n] = new HashSet<int>();
            }
        }

        foreach (string rawLine in text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || !line.Contains("-"))
            {
                continue;
            }

            int dashIdx = line.IndexOf('-');
            int u = int.Parse(line.Substring(0, dashIdx).Trim());
            EnsureNode(u);

            string right = line.Substring(dashIdx + 1);
            foreach (string part in right.Split(','))
            {
                string trimmed = part.Trim();
                if (string.IsNullOrEmpty(trimmed))
                {
                    continue;
                }
                int v = int.Parse(trimmed);
                EnsureNode(v);
                adj[u].Add(v);
                adj[v].Add(u);
            }
        }

        return adj;
    }

    static int MaxDistanceFrom(int start, Dictionary<int, HashSet<int>> adj)
    {
        var dist = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        int maxDist = 0;

        while (queue.Count > 0)
        {
            int curr = queue.Dequeue();
            int d = dist[curr];
            if (d > maxDist)
            {
                maxDist = d;
            }

            foreach (int nxt in adj[curr])
            {
                if (!dist.ContainsKey(nxt))
                {
                    dist[nxt] = d + 1;
                    queue.Enqueue(nxt);
                }
            }
        }

        return maxDist;
    }

    static int SolvePart1(Dictionary<int, HashSet<int>> adj)
    {
        if (adj.Count == 0)
        {
            throw new ArgumentException("No se encontraron conexiones en el manual.");
        }

        int bestNode = 0;
        int bestEccentricity = int.MaxValue;

        foreach (int node in adj.Keys)
        {
            int ecc = MaxDistanceFrom(node, adj);
            if (ecc < bestEccentricity)
            {
                bestEccentricity = ecc;
                bestNode = node;
            }
        }

        return bestNode;
    }

    static bool IsValidPosition(
        (int x, int y) cand,
        int node,
        Dictionary<int, HashSet<int>> adj,
        Dictionary<int, (int x, int y)> coords,
        Dictionary<(int x, int y), int> occupied)
    {
        if (occupied.ContainsKey(cand))
        {
            return false;
        }

        int cx = cand.x;
        int cy = cand.y;

        foreach (int nb in adj[node])
        {
            if (coords.TryGetValue(nb, out var nbPos))
            {
                if (Math.Abs(cx - nbPos.x) + Math.Abs(cy - nbPos.y) != 1)
                {
                    return false;
                }
            }
        }

        foreach (var (dx, dy) in Dirs)
        {
            var adjPos = (cx + dx, cy + dy);
            if (occupied.TryGetValue(adjPos, out int other))
            {
                if (!adj[node].Contains(other))
                {
                    return false;
                }
            }
        }

        return true;
    }

    static int? NextUnplacedNode(
        Dictionary<int, HashSet<int>> adj,
        Dictionary<int, (int x, int y)> coords)
    {
        int? bestNode = null;
        int bestCount = -1;

        foreach (int node in adj.Keys)
        {
            if (coords.ContainsKey(node))
            {
                continue;
            }

            int placedCount = 0;
            foreach (int nb in adj[node])
            {
                if (coords.ContainsKey(nb))
                {
                    placedCount++;
                }
            }

            if (placedCount > 0 && placedCount > bestCount)
            {
                bestCount = placedCount;
                bestNode = node;
            }
        }

        if (bestNode.HasValue)
        {
            return bestNode.Value;
        }

        foreach (int node in adj.Keys)
        {
            if (!coords.ContainsKey(node))
            {
                return node;
            }
        }

        return null;
    }

    static List<(int x, int y)> GetCandidatePositions(
        int node,
        Dictionary<int, HashSet<int>> adj,
        Dictionary<int, (int x, int y)> coords,
        Dictionary<(int x, int y), int> occupied)
    {
        var candidates = new List<(int x, int y)>();
        int? firstPlacedNb = null;

        foreach (int nb in adj[node])
        {
            if (coords.ContainsKey(nb))
            {
                firstPlacedNb = nb;
                break;
            }
        }

        if (!firstPlacedNb.HasValue)
        {
            return candidates;
        }

        var (fx, fy) = coords[firstPlacedNb.Value];
        foreach (var (dx, dy) in Dirs)
        {
            var cand = (fx + dx, fy + dy);
            if (IsValidPosition(cand, node, adj, coords, occupied))
            {
                candidates.Add(cand);
            }
        }

        return candidates;
    }

    static Dictionary<int, (int x, int y)> ReconstructGrid(Dictionary<int, HashSet<int>> adj)
    {
        int start = 0;
        int minDegree = int.MaxValue;
        foreach (var kvp in adj)
        {
            if (kvp.Value.Count < minDegree)
            {
                minDegree = kvp.Value.Count;
                start = kvp.Key;
            }
        }

        var coords = new Dictionary<int, (int x, int y)> { [start] = (0, 0) };
        var occupied = new Dictionary<(int x, int y), int> { [(0, 0)] = start };

        int? firstNode = NextUnplacedNode(adj, coords);
        if (!firstNode.HasValue)
        {
            return coords;
        }

        var stack = new Stack<(int node, List<(int x, int y)> cands, int idx)>();
        stack.Push((
            firstNode.Value,
            GetCandidatePositions(firstNode.Value, adj, coords, occupied),
            0
        ));

        while (stack.Count > 0)
        {
            var (node, cands, idx) = stack.Pop();

            if (coords.TryGetValue(node, out var oldPos))
            {
                coords.Remove(node);
                occupied.Remove(oldPos);
            }

            bool placed = false;
            while (idx < cands.Count)
            {
                var cand = cands[idx];
                idx++;
                if (IsValidPosition(cand, node, adj, coords, occupied))
                {
                    coords[node] = cand;
                    occupied[cand] = node;
                    stack.Push((node, cands, idx));
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                continue;
            }

            int? nxtNode = NextUnplacedNode(adj, coords);
            if (!nxtNode.HasValue)
            {
                return coords;
            }

            stack.Push((
                nxtNode.Value,
                GetCandidatePositions(nxtNode.Value, adj, coords, occupied),
                0
            ));
        }

        throw new InvalidOperationException("No se pudo reconstruir una cuadrícula válida para el grafo.");
    }

    static (int x, int y) ApplySymmetry((int x, int y) pt, int symId)
    {
        int x = pt.x, y = pt.y;
        return symId switch
        {
            0 => (x, y),
            1 => (y, -x),
            2 => (-x, -y),
            3 => (-y, x),
            4 => (-x, y),
            5 => (x, -y),
            6 => (y, x),
            7 => (-y, -x),
            _ => throw new ArgumentOutOfRangeException(nameof(symId))
        };
    }

    static (int x, int y) SolvePart2(
        Dictionary<int, HashSet<int>> adj,
        Dictionary<int, (int x, int y)> targets,
        int queryId)
    {
        var grid = ReconstructGrid(adj);
        if (!grid.ContainsKey(queryId))
        {
            throw new KeyNotFoundException($"El ID de luz {queryId} no existe en la cuadrícula.");
        }

        int anchorId = 0;
        foreach (int k in targets.Keys)
        {
            anchorId = k;
            break;
        }

        for (int symId = 0; symId < 8; symId++)
        {
            var (tx0, ty0) = targets[anchorId];
            var (sx0, sy0) = ApplySymmetry(grid[anchorId], symId);
            int dx = tx0 - sx0;
            int dy = ty0 - sy0;

            bool valid = true;
            foreach (var kvp in targets)
            {
                if (!grid.ContainsKey(kvp.Key))
                {
                    valid = false;
                    break;
                }
                var (sx, sy) = ApplySymmetry(grid[kvp.Key], symId);
                if ((sx + dx, sy + dy) != kvp.Value)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
            {
                var (qx, qy) = ApplySymmetry(grid[queryId], symId);
                return (qx + dx, qy + dy);
            }
        }

        throw new InvalidOperationException("Ninguna simetría coincide con las coordenadas de referencia.");
    }

    static void Main()
    {
        string path = "Day06_2026.txt";
        string content = File.ReadAllText(path);
        var realAdj = ParseGraph(content);

        int centerId = SolvePart1(realAdj);
        var pos2026 = SolvePart2(
            realAdj,
            new Dictionary<int, (int x, int y)> { [1] = (47, 30), [2] = (29, 59), [3] = (56, 35) },
            queryId: 2026
        );

        Console.WriteLine($"Parte 1 (luz central): {centerId}");
        Console.WriteLine($"Parte 2 (luz 2026): {pos2026.x},{pos2026.y}");
    }
}

