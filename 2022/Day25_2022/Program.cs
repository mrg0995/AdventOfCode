using System;
using System.Collections.Generic;
using System.IO;

static long SnafuToLong(string s)
{
    long total = 0;
    foreach (char ch in s.Trim())
    {
        long digit = ch switch
        {
            '2' => 2,
            '1' => 1,
            '0' => 0,
            '-' => -1,
            '=' => -2,
            _ => throw new ArgumentException($"Invalid SNAFU digit: {ch}")
        };
        total = total * 5 + digit;
    }
    return total;
}

static string LongToSnafu(long n)
{
    if (n == 0) return "0";
    var chars = new List<char>();
    while (n > 0)
    {
        int rem = (int)(n % 5);
        chars.Add(rem switch
        {
            0 => '0',
            1 => '1',
            2 => '2',
            3 => '=',
            4 => '-',
            _ => throw new ArgumentException()
        });
        n = (n + 2) / 5;
    }
    chars.Reverse();
    return new string(chars.ToArray());
}

long sum = 0;
foreach (var line in File.ReadAllLines("Day25_2022.txt"))
{
    if (!string.IsNullOrWhiteSpace(line))
        sum += SnafuToLong(line);
}

Console.WriteLine($"Part 1: {LongToSnafu(sum)}");