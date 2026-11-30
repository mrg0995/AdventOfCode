var lines = File.ReadAllLines("Day24_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
var dirs = new Dictionary<string, (int dq, int dr)>
{
    ["e"] = (1, 0),
    ["se"] = (0, 1),
    ["sw"] = (-1, 1),
    ["w"] = (-1, 0),
    ["nw"] = (0, -1),
    ["ne"] = (1, -1)
};

var black = new HashSet<(int q, int r)>();
foreach (var line in lines)
{
    int q = 0, r = 0, i = 0;
    while (i < line.Length)
    {
        string step = (line[i] == 'n' || line[i] == 's') ? line.Substring(i, 2) : line.Substring(i, 1);
        i += step.Length;
        var (dq, dr) = dirs[step];
        q += dq;
        r += dr;
    }
    var pos = (q, r);
    if (!black.Remove(pos)) black.Add(pos);
}

int p1 = black.Count;

for (int day = 0; day < 100; day++)
{
    var counts = new Dictionary<(int q, int r), int>();
    foreach (var (q, r) in black)
        foreach (var (dq, dr) in dirs.Values)
        {
            var nb = (q + dq, r + dr);
            counts[nb] = counts.GetValueOrDefault(nb) + 1;
        }

    black = counts
        .Where(kv => kv.Value == 2 || (kv.Value == 1 && black.Contains(kv.Key)))
        .Select(kv => kv.Key)
        .ToHashSet();
}

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {black.Count}");