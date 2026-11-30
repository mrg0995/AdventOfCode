using System.Text.RegularExpressions;

var blocks = File.ReadAllText("Day16_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");
var rangeRegex = new Regex(@"(\d+)-(\d+)");

var rules = new List<(string name, (int lo, int hi)[] ranges)>();
foreach (var line in blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var parts = line.Split(": ");
    var ranges = rangeRegex.Matches(parts[1])
        .Select(m => (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)))
        .ToArray();
    rules.Add((parts[0], ranges));
}

bool FitsRule(int v, (int lo, int hi)[] ranges) => ranges.Any(r => v >= r.lo && v <= r.hi);
bool FitsAny(int v) => rules.Any(r => FitsRule(v, r.ranges));

var myTicket = blocks[1].Split('\n')[1].Split(',').Select(int.Parse).ToArray();
var nearby = blocks[2].Split('\n', StringSplitOptions.RemoveEmptyEntries)
    .Skip(1)
    .Select(l => l.Split(',').Select(int.Parse).ToArray())
    .ToList();

long p1 = nearby.SelectMany(t => t).Where(v => !FitsAny(v)).Sum(v => (long)v);
var validTickets = nearby.Where(t => t.All(FitsAny)).ToList();

int nFields = myTicket.Length;
var candidates = new HashSet<string>[nFields];
for (int col = 0; col < nFields; col++)
{
    candidates[col] = rules
        .Where(r => validTickets.All(t => FitsRule(t[col], r.ranges)))
        .Select(r => r.name)
        .ToHashSet();
}

var assigned = new Dictionary<int, string>();
while (assigned.Count < nFields)
{
    for (int col = 0; col < nFields; col++)
    {
        if (!assigned.ContainsKey(col) && candidates[col].Count == 1)
        {
            string chosen = candidates[col].First();
            assigned[col] = chosen;
            for (int j = 0; j < nFields; j++)
                candidates[j].Remove(chosen);
        }
    }
}

long p2 = assigned
    .Where(kv => kv.Value.StartsWith("departure"))
    .Aggregate(1L, (acc, kv) => acc * myTicket[kv.Key]);

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");