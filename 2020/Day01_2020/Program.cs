var nums = File.ReadAllLines("Day01_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).Select(long.Parse).ToArray();
var seen = new HashSet<long>();

foreach (var n in nums)
{
    if (seen.Contains(2020 - n))
    {
        Console.WriteLine($"Parte 1: {n * (2020 - n)}");
        break;
    }
    seen.Add(n);
}

for (int i = 0; i < nums.Length; i++)
{
    long target = 2020 - nums[i];
    var s = new HashSet<long>();
    for (int j = i + 1; j < nums.Length; j++)
    {
        if (s.Contains(target - nums[j]))
        {
            Console.WriteLine($"Parte 2: {nums[i] * nums[j] * (target - nums[j])}");
            return;
        }
        s.Add(nums[j]);
    }
}