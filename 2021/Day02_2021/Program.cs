using System.IO;

var commands = File.ReadAllLines("Day02_2021.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries))
    .Select(p => (Cmd: p[0], Val: int.Parse(p[1])))
    .ToArray();

long pos1 = 0, depth1 = 0;
foreach (var (cmd, val) in commands)
{
    switch (cmd)
    {
        case "forward": pos1 += val; break;
        case "down": depth1 += val; break;
        case "up": depth1 -= val; break;
    }
}

long pos2 = 0, depth2 = 0, aim = 0;
foreach (var (cmd, val) in commands)
{
    switch (cmd)
    {
        case "down": aim += val; break;
        case "up": aim -= val; break;
        case "forward":
            pos2 += val;
            depth2 += aim * val;
            break;
    }
}

Console.WriteLine($"Day 2 - Part 1: {pos1 * depth1}");
Console.WriteLine($"Day 2 - Part 2: {pos2 * depth2}");