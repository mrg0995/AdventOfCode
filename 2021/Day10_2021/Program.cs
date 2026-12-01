using System.IO;

var lines = File.ReadAllLines("Day10_2021.txt")
    .Select(l => l.Trim())
    .Where(l => l.Length > 0)
    .ToArray();

var pairs = new Dictionary<char, char>
{
    ['('] = ')',
    ['['] = ']',
    ['{'] = '}',
    ['<'] = '>'
};

var syntaxPoints = new Dictionary<char, int>
{
    [')'] = 3,
    [']'] = 57,
    ['}'] = 1197,
    ['>'] = 25137
};

var autoPoints = new Dictionary<char, long>
{
    [')'] = 1,
    [']'] = 2,
    ['}'] = 3,
    ['>'] = 4
};

long corruptedScore = 0;
var completionScores = new List<long>();

foreach (var line in lines)
{
    var stack = new Stack<char>();
    bool corrupted = false;

    foreach (char ch in line)
    {
        if (pairs.TryGetValue(ch, out char closing))
        {
            stack.Push(closing);
        }
        else
        {
            if (stack.Count == 0 || stack.Peek() != ch)
            {
                corruptedScore += syntaxPoints[ch];
                corrupted = true;
                break;
            }
            stack.Pop();
        }
    }

    if (!corrupted && stack.Count > 0)
    {
        long score = 0;
        while (stack.Count > 0)
        {
            score = score * 5 + autoPoints[stack.Pop()];
        }
        completionScores.Add(score);
    }
}

completionScores.Sort();
long middleScore = completionScores[completionScores.Count / 2];

Console.WriteLine($"Day 10 - Part 1: {corruptedScore}");
Console.WriteLine($"Day 10 - Part 2: {middleScore}");