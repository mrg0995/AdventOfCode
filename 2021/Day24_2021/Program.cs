using System.IO;

var lines = File.ReadAllLines("Day24_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

var blocks = new List<(int DivZ, int AddX, int AddY)>();
for (int i = 0; i < lines.Length; i += 18)
{
    int divZ = int.Parse(lines[i + 4].Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);
    int addX = int.Parse(lines[i + 5].Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);
    int addY = int.Parse(lines[i + 15].Split(' ', StringSplitOptions.RemoveEmptyEntries)[2]);
    blocks.Add((divZ, addX, addY));
}

var constraints = new List<(int I, int J, int Offset)>();
var stack = new Stack<(int Idx, int AddY)>();

for (int idx = 0; idx < blocks.Count; idx++)
{
    var (divZ, addX, addY) = blocks[idx];
    if (divZ == 1)
    {
        stack.Push((idx, addY));
    }
    else if (divZ == 26)
    {
        var (prevIdx, prevAddY) = stack.Pop();
        constraints.Add((prevIdx, idx, prevAddY + addX));
    }
    else
    {
        throw new InvalidOperationException($"Unexpected divZ: {divZ}");
    }
}

int[] digitsMax = new int[14];
int[] digitsMin = new int[14];

foreach (var (i, j, offset) in constraints)
{
    int bestMaxVal = -1, maxDi = 0, maxDj = 0;
    int bestMinVal = int.MaxValue, minDi = 0, minDj = 0;

    for (int di = 1; di <= 9; di++)
    {
        int dj = di + offset;
        if (dj >= 1 && dj <= 9)
        {
            int pairVal = di * 10 + dj;
            if (pairVal > bestMaxVal) { bestMaxVal = pairVal; maxDi = di; maxDj = dj; }
            if (pairVal < bestMinVal) { bestMinVal = pairVal; minDi = di; minDj = dj; }
        }
    }

    digitsMax[i] = maxDi;
    digitsMax[j] = maxDj;
    digitsMin[i] = minDi;
    digitsMin[j] = minDj;
}

Console.WriteLine($"Day 24 - Part 1: {string.Concat(digitsMax)}");
Console.WriteLine($"Day 24 - Part 2: {string.Concat(digitsMin)}");