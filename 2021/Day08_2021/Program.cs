using System.IO;

var entries = File.ReadAllLines("Day08_2021.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l =>
    {
        var parts = l.Split(" | ");
        var patterns = parts[0].Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.ToHashSet())
            .ToArray();
        var outputs = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.ToHashSet())
            .ToArray();
        return (Patterns: patterns, Outputs: outputs);
    })
    .ToArray();

var uniqueLengths = new HashSet<int> { 2, 3, 4, 7 };
int part1 = entries.Sum(e => e.Outputs.Count(o => uniqueLengths.Contains(o.Count)));

int DecodeEntry(HashSet<char>[] patterns, HashSet<char>[] outputs)
{
    var d1 = patterns.First(p => p.Count == 2);
    var d4 = patterns.First(p => p.Count == 4);
    var d7 = patterns.First(p => p.Count == 3);

    var len6 = patterns.Where(p => p.Count == 6).ToArray();
    var d6 = len6.First(p => !d1.IsSubsetOf(p));
    var d9 = len6.First(p => d4.IsSubsetOf(p));
    var d0 = len6.First(p => !p.SetEquals(d6) && !p.SetEquals(d9));

    var len5 = patterns.Where(p => p.Count == 5).ToArray();
    var d3 = len5.First(p => d1.IsSubsetOf(p));
    var d5 = len5.First(p => p.IsSubsetOf(d6));
    var d2 = len5.First(p => !p.SetEquals(d3) && !p.SetEquals(d5));

    var digits = new[]
    {
        (Set: d0, Digit: '0'),
        (Set: d1, Digit: '1'),
        (Set: d2, Digit: '2'),
        (Set: d3, Digit: '3'),
        (Set: d4, Digit: '4'),
        (Set: d5, Digit: '5'),
        (Set: d6, Digit: '6'),
        (Set: d7, Digit: '7'),
        (Set: d8_Fallback(), Digit: '8'),
        (Set: d9, Digit: '9'),
    };

    HashSet<char> d8_Fallback() => patterns.First(p => p.Count == 7);

    char Match(HashSet<char> target) => digits.First(x => x.Set.SetEquals(target)).Digit;

    return int.Parse(new string(outputs.Select(Match).ToArray()));
}

int part2 = entries.Sum(e => DecodeEntry(e.Patterns, e.Outputs));

Console.WriteLine($"Day 8 - Part 1: {part1}");
Console.WriteLine($"Day 8 - Part 2: {part2}");