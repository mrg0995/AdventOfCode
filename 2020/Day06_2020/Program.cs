var groups = File.ReadAllText("Day06_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");
int p1 = 0, p2 = 0;

foreach (var g in groups)
{
    var sets = g.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.ToHashSet()).ToList();
    p1 += sets.SelectMany(s => s).Distinct().Count();
    p2 += sets.Skip(1).Aggregate(new HashSet<char>(sets[0]), (acc, s) => { acc.IntersectWith(s); return acc; }).Count;
}

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");