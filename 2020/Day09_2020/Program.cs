var nums = File.ReadAllLines("Day09_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(long.Parse)
    .ToArray();

const int win = 25;

static bool ValidSum(ReadOnlySpan<long> window, long target)
{
    var seen = new HashSet<long>(window.Length);
    foreach (var x in window)
    {
        if (seen.Contains(target - x) && target - x != x) return true;
        seen.Add(x);
    }
    return false;
}

long p1 = 0;
for (int i = win; i < nums.Length; i++)
{
    if (!ValidSum(nums.AsSpan(i - win, win), nums[i]))
    {
        p1 = nums[i];
        break;
    }
}

long p2 = 0, acc = 0;
int start = 0;
for (int end = 0; end < nums.Length; end++)
{
    acc += nums[end];
    while (acc > p1 && start <= end)
    {
        acc -= nums[start++];
    }
    if (acc == p1 && end > start)
    {
        var span = nums.AsSpan(start, end - start + 1);
        long min = long.MaxValue, max = long.MinValue;
        foreach (var v in span) { if (v < min) min = v; if (v > max) max = v; }
        p2 = min + max;
        break;
    }
}

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");