using System.IO;

string raw = File.ReadAllText("Day13_2021.txt").Replace("\r\n", "\n").Trim();
string[] blocks = raw.Split("\n\n");

var dots = new HashSet<(int X, int Y)>();
foreach (var line in blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var p = line.Trim().Split(',');
    dots.Add((int.Parse(p[0]), int.Parse(p[1])));
}

var folds = new List<(string Axis, int Val)>();
foreach (var line in blocks[1].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var trimmed = line.Trim().Replace("fold along ", "");
    var p = trimmed.Split('=');
    folds.Add((p[0], int.Parse(p[1])));
}

HashSet<(int X, int Y)> FoldDots(HashSet<(int X, int Y)> current, string axis, int lineVal)
{
    var next = new HashSet<(int X, int Y)>();
    foreach (var (x, y) in current)
    {
        int nx = (axis == "x" && x > lineVal) ? 2 * lineVal - x : x;
        int ny = (axis == "y" && y > lineVal) ? 2 * lineVal - y : y;
        next.Add((nx, ny));
    }
    return next;
}

int part1 = FoldDots(dots, folds[0].Axis, folds[0].Val).Count;

var current = new HashSet<(int X, int Y)>(dots);
foreach (var (axis, val) in folds)
    current = FoldDots(current, axis, val);

int maxX = current.Max(p => p.X);
int maxY = current.Max(p => p.Y);

Console.WriteLine($"Day 13 - Part 1: {part1}");
Console.WriteLine("Day 13 - Part 2:");
for (int y = 0; y <= maxY; y++)
{
    char[] row = new char[maxX + 1];
    for (int x = 0; x <= maxX; x++)
        row[x] = current.Contains((x, y)) ? '#' : '.';
    Console.WriteLine(new string(row));
}