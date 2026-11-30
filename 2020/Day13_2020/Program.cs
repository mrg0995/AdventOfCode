var lines = File.ReadAllLines("Day13_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
long t0 = long.Parse(lines[0]);
var parts = lines[1].Split(',');

var buses = new List<(long idx, long id)>();
for (int i = 0; i < parts.Length; i++)
    if (parts[i] != "x") buses.Add((i, long.Parse(parts[i])));

var best = buses.MinBy(b => (-t0 % b.id + b.id) % b.id);
long wait = (-t0 % best.id + best.id) % best.id;

long t = 0, step = 1;
foreach (var (idx, id) in buses)
{
    while ((t + idx) % id != 0)
        t += step;
    step *= id;
}

Console.WriteLine($"Parte 1: {best.id * wait}");
Console.WriteLine($"Parte 2: {t}");