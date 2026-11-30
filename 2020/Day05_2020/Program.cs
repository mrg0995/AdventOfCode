var ids = File.ReadAllLines("Day05_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => Convert.ToInt32(l.Replace('F', '0').Replace('B', '1').Replace('L', '0').Replace('R', '1'), 2))
    .ToHashSet();

int lo = ids.Min(), hi = ids.Max();
Console.WriteLine($"Parte 1: {hi}");
Console.WriteLine($"Parte 2: {Enumerable.Range(lo, hi - lo + 1).First(id => !ids.Contains(id))}");