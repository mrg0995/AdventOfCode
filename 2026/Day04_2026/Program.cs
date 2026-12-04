using System;
using System.IO;
using System.Linq;

static int MinInstructions(ReadOnlySpan<char> barcode)
{
    int n = barcode.Length;
    for (int length = 1; length <= n; length++)
    {
        bool valid = true;
        for (int offset = 0; offset < length; offset++)
        {
            char expected = '\0';
            for (int i = offset; i < n; i += length)
            {
                char ch = barcode[i];
                if (ch != '?')
                {
                    if (expected == '\0')
                        expected = ch;
                    else if (ch != expected)
                    {
                        valid = false;
                        break;
                    }
                }
            }
            if (!valid)
                break;
        }
        if (valid)
            return length;
    }
    return n;
}

static long SolvePart1(string[] lines) =>
    lines.Sum(line => (long)MinInstructions(line));

static int SolvePart2(string[] lines) =>
    MinInstructions(string.Concat(lines));

var lines = File.ReadAllLines("input.txt")
        .Select(l => l.Trim())
        .Where(l => l.Length > 0)
        .ToArray();
    Console.WriteLine($"Part 1: {SolvePart1(lines)}");
    Console.WriteLine($"Part 2: {SolvePart2(lines)}");