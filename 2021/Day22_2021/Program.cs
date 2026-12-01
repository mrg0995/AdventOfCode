using System.IO;
using System.Text.RegularExpressions;

var regex = new Regex(@"^(on|off)\s+x=(-?\d+)\.\.(-?\d+),y=(-?\d+)\.\.(-?\d+),z=(-?\d+)\.\.(-?\d+)$");
var steps = new List<(bool IsOn, Box Box)>();

foreach (var rawLine in File.ReadAllLines("Day22_2021.txt"))
{
    if (string.IsNullOrWhiteSpace(rawLine)) continue;
    var m = regex.Match(rawLine.Trim());
    if (!m.Success) throw new FormatException($"Invalid line: {rawLine}");

    bool isOn = m.Groups[1].Value == "on";
    var box = new Box(
        long.Parse(m.Groups[2].Value),
        long.Parse(m.Groups[3].Value),
        long.Parse(m.Groups[4].Value),
        long.Parse(m.Groups[5].Value),
        long.Parse(m.Groups[6].Value),
        long.Parse(m.Groups[7].Value)
    );
    steps.Add((isOn, box));
}

Box? Intersect(Box a, Box b)
{
    long x1 = Math.Max(a.X1, b.X1);
    long x2 = Math.Min(a.X2, b.X2);
    long y1 = Math.Max(a.Y1, b.Y1);
    long y2 = Math.Min(a.Y2, b.Y2);
    long z1 = Math.Max(a.Z1, b.Z1);
    long z2 = Math.Min(a.Z2, b.Z2);
    return (x1 <= x2 && y1 <= y2 && z1 <= z2) ? new Box(x1, x2, y1, y2, z1, z2) : null;
}

List<Box> Subtract(Box baseBox, Box cutBox)
{
    var inter = Intersect(baseBox, cutBox);
    if (inter is null) return [baseBox];

    var c = inter.Value;
    var pieces = new List<Box>();

    if (baseBox.X1 <= c.X1 - 1) pieces.Add(new Box(baseBox.X1, c.X1 - 1, baseBox.Y1, baseBox.Y2, baseBox.Z1, baseBox.Z2));
    if (c.X2 + 1 <= baseBox.X2) pieces.Add(new Box(c.X2 + 1, baseBox.X2, baseBox.Y1, baseBox.Y2, baseBox.Z1, baseBox.Z2));
    if (baseBox.Y1 <= c.Y1 - 1) pieces.Add(new Box(c.X1, c.X2, baseBox.Y1, c.Y1 - 1, baseBox.Z1, baseBox.Z2));
    if (c.Y2 + 1 <= baseBox.Y2) pieces.Add(new Box(c.X1, c.X2, c.Y2 + 1, baseBox.Y2, baseBox.Z1, baseBox.Z2));
    if (baseBox.Z1 <= c.Z1 - 1) pieces.Add(new Box(c.X1, c.X2, c.Y1, c.Y2, baseBox.Z1, c.Z1 - 1));
    if (c.Z2 + 1 <= baseBox.Z2) pieces.Add(new Box(c.X1, c.X2, c.Y1, c.Y2, c.Z2 + 1, baseBox.Z2));

    return pieces;
}

long RunReboot(IEnumerable<(bool IsOn, Box Box)> boxSteps)
{
    var active = new List<Box>();
    foreach (var (isOn, box) in boxSteps)
    {
        var next = new List<Box>();
        foreach (var cur in active)
            next.AddRange(Subtract(cur, box));
        if (isOn) next.Add(box);
        active = next;
    }
    return active.Sum(b => b.Volume());
}

var initBounds = new Box(-50, 50, -50, 50, -50, 50);
var initSteps = new List<(bool IsOn, Box Box)>();
foreach (var (isOn, box) in steps)
{
    var clipped = Intersect(box, initBounds);
    if (clipped is not null) initSteps.Add((isOn, clipped.Value));
}

Console.WriteLine($"Day 22 - Part 1: {RunReboot(initSteps)}");
Console.WriteLine($"Day 22 - Part 2: {RunReboot(steps)}");

readonly record struct Box(long X1, long X2, long Y1, long Y2, long Z1, long Z2)
{
    public long Volume() => (X2 - X1 + 1) * (Y2 - Y1 + 1) * (Z2 - Z1 + 1);
}