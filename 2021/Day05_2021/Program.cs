using System.IO;

var lines = File.ReadAllLines("Day05_2021.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l =>
    {
        var parts = l.Split(" -> ");
        var p1 = parts[0].Split(',');
        var p2 = parts[1].Split(',');
        return (
            X1: int.Parse(p1[0]),
            Y1: int.Parse(p1[1]),
            X2: int.Parse(p2[0]),
            Y2: int.Parse(p2[1])
        );
    })
    .ToArray();

int Step(int a, int b) => a == b ? 0 : (b > a ? 1 : -1);

int CountOverlaps(bool includeDiagonals)
{
    var counts = new Dictionary<(int X, int Y), int>();
    foreach (var (x1, y1, x2, y2) in lines)
    {
        int dx = Step(x1, x2);
        int dy = Step(y1, y2);
        if (!includeDiagonals && dx != 0 && dy != 0) continue;

        int steps = Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
        for (int i = 0; i <= steps; i++)
        {
            var pt = (x1 + i * dx, y1 + i * dy);
            counts[pt] = counts.GetValueOrDefault(pt) + 1;
        }
    }
    return counts.Values.Count(v => v >= 2);
}

Console.WriteLine($"Day 5 - Part 1: {CountOverlaps(false)}");
Console.WriteLine($"Day 5 - Part 2: {CountOverlaps(true)}");