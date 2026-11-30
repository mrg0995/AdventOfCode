var lines = File.ReadAllLines("Day21_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
var possible = new Dictionary<string, HashSet<string>>();
var ingCounts = new Dictionary<string, int>();

foreach (var line in lines)
{
    var parts = line.TrimEnd(')').Split(" (contains ");
    var ings = parts[0].Split(' ').ToHashSet();
    var allergens = parts[1].Split(", ");
    foreach (var ing in ings) ingCounts[ing] = ingCounts.GetValueOrDefault(ing) + 1;

    foreach (var a in allergens)
    {
        if (!possible.TryGetValue(a, out var set))
            possible[a] = [.. ings];
        else
            set.IntersectWith(ings);
    }
}

var mapped = new Dictionary<string, string>();
while (mapped.Count < possible.Count)
{
    foreach (var (a, cands) in possible)
    {
        var rem = cands.Where(x => !mapped.ContainsValue(x)).ToList();
        if (rem.Count == 1) mapped[a] = rem[0];
    }
}

var dangerous = mapped.Values.ToHashSet();
int p1 = ingCounts.Where(kv => !dangerous.Contains(kv.Key)).Sum(kv => kv.Value);
string p2 = string.Join(",", mapped.OrderBy(kv => kv.Key).Select(kv => kv.Value));

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");