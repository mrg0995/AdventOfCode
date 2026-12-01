using System.IO;
using System.Text.Json;

var lines = File.ReadAllLines("Day18_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

SNode ParseElement(JsonElement el)
{
    if (el.ValueKind == JsonValueKind.Number)
        return new SNode { Value = el.GetInt32() };
    return new SNode
    {
        Left = ParseElement(el[0]),
        Right = ParseElement(el[1])
    };
}

SNode ParseSnail(string s)
{
    using var doc = JsonDocument.Parse(s);
    return ParseElement(doc.RootElement);
}

SNode CloneNode(SNode n) => n.IsLeaf
    ? new SNode { Value = n.Value }
    : new SNode { Left = CloneNode(n.Left!), Right = CloneNode(n.Right!) };

void AddLeft(SNode? n, int? add)
{
    if (n is null || add is null) return;
    if (n.IsLeaf) { n.Value += add.Value; return; }
    AddLeft(n.Left, add);
}

void AddRight(SNode? n, int? add)
{
    if (n is null || add is null) return;
    if (n.IsLeaf) { n.Value += add.Value; return; }
    AddRight(n.Right, add);
}

(bool Exploded, int? LeftAdd, int? RightAdd) Explode(SNode n, int depth)
{
    if (n.IsLeaf) return (false, null, null);
    if (depth >= 4 && n.Left!.IsLeaf && n.Right!.IsLeaf)
    {
        int lVal = n.Left.Value;
        int rVal = n.Right.Value;
        n.Left = null;
        n.Right = null;
        n.Value = 0;
        return (true, lVal, rVal);
    }

    var lRes = Explode(n.Left!, depth + 1);
    if (lRes.Exploded)
    {
        AddLeft(n.Right, lRes.RightAdd);
        return (true, lRes.LeftAdd, null);
    }

    var rRes = Explode(n.Right!, depth + 1);
    if (rRes.Exploded)
    {
        AddRight(n.Left, rRes.LeftAdd);
        return (true, null, rRes.RightAdd);
    }

    return (false, null, null);
}

bool Split(SNode n)
{
    if (n.IsLeaf)
    {
        if (n.Value >= 10)
        {
            int half = n.Value / 2;
            n.Left = new SNode { Value = half };
            n.Right = new SNode { Value = n.Value - half };
            n.Value = 0;
            return true;
        }
        return false;
    }
    return Split(n.Left!) || Split(n.Right!);
}

SNode Reduce(SNode n)
{
    var curr = CloneNode(n);
    while (true)
    {
        if (Explode(curr, 0).Exploded) continue;
        if (!Split(curr)) return curr;
    }
}

SNode SnailAdd(SNode a, SNode b) => Reduce(new SNode { Left = CloneNode(a), Right = CloneNode(b) });

long Magnitude(SNode n) => n.IsLeaf
    ? n.Value
    : 3L * Magnitude(n.Left!) + 2L * Magnitude(n.Right!);

var parsed = lines.Select(ParseSnail).ToArray();
var sum = parsed[0];
for (int i = 1; i < parsed.Length; i++)
    sum = SnailAdd(sum, parsed[i]);

long part1 = Magnitude(sum);
long part2 = 0;

for (int i = 0; i < parsed.Length; i++)
{
    for (int j = 0; j < parsed.Length; j++)
    {
        if (i == j) continue;
        long mag = Magnitude(SnailAdd(parsed[i], parsed[j]));
        if (mag > part2) part2 = mag;
    }
}

Console.WriteLine($"Day 18 - Part 1: {part1}");
Console.WriteLine($"Day 18 - Part 2: {part2}");

sealed class SNode
{
    public int Value { get; set; }
    public SNode? Left { get; set; }
    public SNode? Right { get; set; }
    public bool IsLeaf => Left is null && Right is null;
}
