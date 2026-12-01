using System.IO;

var nums = File.ReadAllLines("Day03_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

int width = nums[0].Length;

char[] gammaChars = new char[width];
char[] epsilonChars = new char[width];

for (int col = 0; col < width; col++)
{
    int ones = nums.Count(n => n[col] == '1');
    int zeros = nums.Length - ones;
    if (ones >= zeros)
    {
        gammaChars[col] = '1';
        epsilonChars[col] = '0';
    }
    else
    {
        gammaChars[col] = '0';
        epsilonChars[col] = '1';
    }
}

int gamma = Convert.ToInt32(new string(gammaChars), 2);
int epsilon = Convert.ToInt32(new string(epsilonChars), 2);

int FilterRating(string[] source, bool mostCommon)
{
    var pool = source.ToList();
    for (int col = 0; col < width && pool.Count > 1; col++)
    {
        int ones = pool.Count(n => n[col] == '1');
        int zeros = pool.Count - ones;
        char keep = mostCommon
            ? (ones >= zeros ? '1' : '0')
            : (zeros <= ones ? '0' : '1');
        pool = pool.Where(n => n[col] == keep).ToList();
    }
    return Convert.ToInt32(pool[0], 2);
}

int oxygen = FilterRating(nums, true);
int co2 = FilterRating(nums, false);

Console.WriteLine($"Day 3 - Part 1: {gamma * epsilon}");
Console.WriteLine($"Day 3 - Part 2: {oxygen * co2}");