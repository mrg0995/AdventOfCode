var lines = File.ReadAllLines("Day17_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var offsets3 = new List<(int dx, int dy, int dz)>();
for (int dx = -1; dx <= 1; dx++)
    for (int dy = -1; dy <= 1; dy++)
        for (int dz = -1; dz <= 1; dz++)
            if (dx != 0 || dy != 0 || dz != 0) offsets3.Add((dx, dy, dz));

var offsets4 = new List<(int dx, int dy, int dz, int dw)>();
for (int dx = -1; dx <= 1; dx++)
    for (int dy = -1; dy <= 1; dy++)
        for (int dz = -1; dz <= 1; dz++)
            for (int dw = -1; dw <= 1; dw++)
                if (dx != 0 || dy != 0 || dz != 0 || dw != 0) offsets4.Add((dx, dy, dz, dw));

HashSet<(int x, int y, int z)> Step3(HashSet<(int x, int y, int z)> active)
{
    var counts = new Dictionary<(int, int, int), int>();
    foreach (var (x, y, z) in active)
        foreach (var (dx, dy, dz) in offsets3)
        {
            var nb = (x + dx, y + dy, z + dz);
            counts[nb] = counts.GetValueOrDefault(nb) + 1;
        }
    return counts.Where(kv => kv.Value == 3 || (kv.Value == 2 && active.Contains(kv.Key)))
                 .Select(kv => kv.Key).ToHashSet();
}

HashSet<(int x, int y, int z, int w)> Step4(HashSet<(int x, int y, int z, int w)> active)
{
    var counts = new Dictionary<(int, int, int, int), int>();
    foreach (var (x, y, z, w) in active)
        foreach (var (dx, dy, dz, dw) in offsets4)
        {
            var nb = (x + dx, y + dy, z + dz, w + dw);
            counts[nb] = counts.GetValueOrDefault(nb) + 1;
        }
    return counts.Where(kv => kv.Value == 3 || (kv.Value == 2 && active.Contains(kv.Key)))
                 .Select(kv => kv.Key).ToHashSet();
}

var grid3 = new HashSet<(int, int, int)>();
var grid4 = new HashSet<(int, int, int, int)>();
for (int y = 0; y < lines.Length; y++)
    for (int x = 0; x < lines[y].Length; x++)
        if (lines[y][x] == '#') { grid3.Add((x, y, 0)); grid4.Add((x, y, 0, 0)); }

for (int i = 0; i < 6; i++) { grid3 = Step3(grid3); grid4 = Step4(grid4); }

Console.WriteLine($"Parte 1: {grid3.Count}");
Console.WriteLine($"Parte 2: {grid4.Count}");