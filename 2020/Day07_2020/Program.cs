using System.Text.RegularExpressions;

var contains = new Dictionary<string, List<(int count, string color)>>();
var containedBy = new Dictionary<string, List<string>>();
var itemRegex = new Regex(@"(\d+) ([a-z]+ [a-z]+) bag");

foreach (var line in File.ReadAllLines("Day07_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)))
{
    var parts = line.Split(" bags contain ");
    string outer = parts[0];
    contains.TryAdd(outer, []);
    foreach (Match m in itemRegex.Matches(parts[1]))
    {
        int n = int.Parse(m.Groups[1].Value);
        string inner = m.Groups[2].Value;
        contains[outer].Add((n, inner));
        containedBy.TryAdd(inner, []);
        containedBy[inner].Add(outer);
    }
}

var seen = new HashSet<string>();
var queue = new Queue<string>(["shiny gold"]);
while (queue.Count > 0)
{
    var curr = queue.Dequeue();
    if (!containedBy.TryGetValue(curr, out var parents)) continue;
    foreach (var p in parents)
        if (seen.Add(p)) queue.Enqueue(p);
}

var memo = new Dictionary<string, long>();
long CountInside(string bag)
{
    if (memo.TryGetValue(bag, out long val)) return val;
    long total = contains.GetValueOrDefault(bag, []).Sum(x => x.count * (1 + CountInside(x.color)));
    return memo[bag] = total;
}

Console.WriteLine($"Parte 1: {seen.Count}");
Console.WriteLine($"Parte 2: {CountInside("shiny gold")}");
