using System.IO;

string raw = File.ReadAllText("Day14_2021.txt").Replace("\r\n", "\n").Trim();
string[] blocks = raw.Split("\n\n");
string template = blocks[0].Trim();

var rules = new Dictionary<string, char>();
foreach (var line in blocks[1].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var p = line.Trim().Split(" -> ");
    rules[p[0]] = p[1][0];
}

long PolymerDiff(int steps)
{
    var pairCounts = new Dictionary<string, long>();
    for (int i = 0; i < template.Length - 1; i++)
    {
        string pair = template.Substring(i, 2);
        pairCounts[pair] = pairCounts.GetValueOrDefault(pair) + 1;
    }

    var charCounts = new Dictionary<char, long>();
    foreach (char ch in template)
        charCounts[ch] = charCounts.GetValueOrDefault(ch) + 1;

    for (int s = 0; s < steps; s++)
    {
        var nextPairs = new Dictionary<string, long>();
        foreach (var (pair, cnt) in pairCounts)
        {
            if (rules.TryGetValue(pair, out char ins))
            {
                string left = $"{pair[0]}{ins}";
                string right = $"{ins}{pair[1]}";
                nextPairs[left] = nextPairs.GetValueOrDefault(left) + cnt;
                nextPairs[right] = nextPairs.GetValueOrDefault(right) + cnt;
                charCounts[ins] = charCounts.GetValueOrDefault(ins) + cnt;
            }
            else
            {
                nextPairs[pair] = nextPairs.GetValueOrDefault(pair) + cnt;
            }
        }
        pairCounts = nextPairs;
    }

    long most = charCounts.Values.Max();
    long least = charCounts.Values.Min();
    return most - least;
}

Console.WriteLine($"Day 14 - Part 1: {PolymerDiff(10)}");
Console.WriteLine($"Day 14 - Part 2: {PolymerDiff(40)}");