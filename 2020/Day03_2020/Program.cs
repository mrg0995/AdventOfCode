var grid = File.ReadAllLines("Day03_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
int w = grid[0].Length, h = grid.Length;

long CountTrees(int dx, int dy)
{
    long trees = 0;
    for (int y = 0, step = 0; y < h; y += dy, step++)
        if (grid[y][(step * dx) % w] == '#') trees++;
    return trees;
}

(int dx, int dy)[] slopes = [(1, 1), (3, 1), (5, 1), (7, 1), (1, 2)];
Console.WriteLine($"Parte 1: {CountTrees(3, 1)}");
Console.WriteLine($"Parte 2: {slopes.Aggregate(1L, (acc, s) => acc * CountTrees(s.dx, s.dy))}");