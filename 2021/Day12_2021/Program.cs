nausing System.IO;

var adj = new Dictionary<string, List<string>>();

void AddEdge(string a, string b)
{
    if (!adj.TryGetValue(a, out var list))
    {
        list = new List<string>();
        adj[a] = list;
    }
    list.Add(b);
}

foreach (var raw in File.ReadAllLines("Day12_2021.txt"))
{
    if (string.IsNullOrWhiteSpace(raw)) continue;
    var parts = raw.Trim().Split('-');
    AddEdge(parts[0], parts[1]);
    AddEdge(parts[1], parts[0]);
}

long CountPaths(bool allowOneTwice)
{
    long Dfs(string node, HashSet<string> visitedSmall, bool usedTwice)
    {
        if (node == "end") return 1;
        long total = 0;
        if (!adj.TryGetValue(node, out var neighbors)) return 0;

        foreach (var nxt in neighbors)
        {
            if (nxt == "start") continue;
            bool isSmall = nxt.All(char.IsLower);

            if (!isSmall)
            {
                total += Dfs(nxt, visitedSmall, usedTwice);
            }
            else if (!visitedSmall.Contains(nxt))
            {
                var nextSet = new HashSet<string>(visitedSmall) { nxt };
                total += Dfs(nxt, nextSet, usedTwice);
            }
            else if (allowOneTwice && !usedTwice)
            {
                total += Dfs(nxt, visitedSmall, true);
            }
        }
        return total;
    }

    return Dfs("start", new HashSet<string> { "start" }, false);
}

Console.WriteLine($"Day 12 - Part 1: {CountPaths(false)}");
Console.WriteLine($"Day 12 - Part 2: {CountPaths(true)}");