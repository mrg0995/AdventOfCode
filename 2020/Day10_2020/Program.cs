var adapters = File.ReadAllLines("Day10_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(int.Parse)
    .OrderBy(x => x)
    .ToArray();

int[] chain = [0, .. adapters, adapters[^1] + 3];
int d1 = 0, d3 = 0;
for (int i = 1; i < chain.Length; i++)
{
    int diff = chain[i] - chain[i - 1];
    if (diff == 1) d1++;
    else if (diff == 3) d3++;
}

var ways = new Dictionary<int, long> { [chain[0]] = 1 };
for (int i = 1; i < chain.Length; i++)
{
    int j = chain[i];
    long sum = 0;
    for (int k = 1; k <= 3; k++)
        if (ways.TryGetValue(j - k, out long prev)) sum += prev;
    ways[j] = sum;
}

Console.WriteLine($"Parte 1: {(long)d1 * d3}");
Console.WriteLine($"Parte 2: {ways[chain[^1]]}");