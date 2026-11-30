var cmds = File.ReadAllLines("Day12_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => (act: l[0], val: int.Parse(l[1..])))
    .ToArray();

(int dx, int dy)[] stepDir = [(1, 0), (0, -1), (-1, 0), (0, 1)];
int x = 0, y = 0, facing = 0;

foreach (var (act, val) in cmds)
{
    switch (act)
    {
        case 'N': y += val; break;
        case 'S': y -= val; break;
        case 'E': x += val; break;
        case 'W': x -= val; break;
        case 'L': facing = (facing - val / 90 % 4 + 4) % 4; break;
        case 'R': facing = (facing + val / 90) % 4; break;
        case 'F': x += stepDir[facing].dx * val; y += stepDir[facing].dy * val; break;
    }
}

long sx = 0, sy = 0, wx = 10, wy = 1;
foreach (var (act, val) in cmds)
{
    switch (act)
    {
        case 'N': wy += val; break;
        case 'S': wy -= val; break;
        case 'E': wx += val; break;
        case 'W': wx -= val; break;
        case 'R':
            for (int i = 0; i < val / 90 % 4; i++) (wx, wy) = (wy, -wx);
            break;
        case 'L':
            for (int i = 0; i < val / 90 % 4; i++) (wx, wy) = (-wy, wx);
            break;
        case 'F':
            sx += wx * val;
            sy += wy * val;
            break;
    }
}

Console.WriteLine($"Parte 1: {Math.Abs(x) + Math.Abs(y)}");
Console.WriteLine($"Parte 2: {Math.Abs(sx) + Math.Abs(sy)}");