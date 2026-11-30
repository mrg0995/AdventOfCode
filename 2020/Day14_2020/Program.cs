using System.Text.RegularExpressions;

var lines = File.ReadAllLines("Day14_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
var memRegex = new Regex(@"mem\[(\d+)\] = (\d+)");
var mem1 = new Dictionary<long, long>();
var mem2 = new Dictionary<long, long>();
string mask = "";

static IEnumerable<long> ExpandFloating(long baseAddr, List<int> xBits)
{
    int count = 1 << xBits.Count;
    long clearMask = 0;
    foreach (int b in xBits) clearMask |= 1L << b;
    long fixedAddr = baseAddr & ~clearMask;

    for (int m = 0; m < count; m++)
    {
        long addr = fixedAddr;
        for (int i = 0; i < xBits.Count; i++)
            if (((m >> i) & 1) == 1) addr |= 1L << xBits[i];
        yield return addr;
    }
}

foreach (var line in lines)
{
    if (line.StartsWith("mask = "))
    {
        mask = line["mask = ".Length..];
    }
    else
    {
        var match = memRegex.Match(line);
        long addr = long.Parse(match.Groups[1].Value);
        long val = long.Parse(match.Groups[2].Value);

        long orMask = Convert.ToInt64(mask.Replace('X', '0'), 2);
        long andMask = Convert.ToInt64(mask.Replace('X', '1'), 2);
        mem1[addr] = (val | orMask) & andMask;

        var xBits = new List<int>();
        for (int i = 0; i < mask.Length; i++)
            if (mask[i] == 'X') xBits.Add(35 - i);

        foreach (long a in ExpandFloating(addr | orMask, xBits))
            mem2[a] = val;
    }
}

Console.WriteLine($"Parte 1: {mem1.Values.Sum()}");
Console.WriteLine($"Parte 2: {mem2.Values.Sum()}");