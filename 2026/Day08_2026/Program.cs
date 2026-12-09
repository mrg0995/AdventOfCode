using System;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static readonly BigInteger Part2Offset = BigInteger.Parse("100000000000000");

    static (string seed, BigInteger start, int length) ParseInput(string text)
    {
        var seedM = Regex.Match(text, @"Seed:\s*(\S+)");
        var startM = Regex.Match(text, @"Password start:\s*(\d+)");
        var lenM = Regex.Match(text, @"Password length:\s*(\d+)");

        if (!seedM.Success || !startM.Success || !lenM.Success)
        {
            throw new FormatException("Formato de entrada no reconocido.");
        }

        return (
            seedM.Groups[1].Value,
            BigInteger.Parse(startM.Groups[1].Value),
            int.Parse(lenM.Groups[1].Value)
        );
    }

    static BigInteger ISqrt(BigInteger n)
    {
        if (n < 0) throw new ArgumentException("Raíz de número negativo.");
        if (n < 2) return n;

        BigInteger low = 1;
        BigInteger high = n >> 1;
        while (low <= high)
        {
            BigInteger mid = (low + high) >> 1;
            BigInteger sq = mid * mid;
            if (sq == n) return mid;
            if (sq < n) low = mid + 1;
            else high = mid - 1;
        }
        return high;
    }

    static BigInteger FindStepForPos(BigInteger l0, BigInteger pos)
    {
        BigInteger needed = pos - l0;
        BigInteger twoNeeded = needed * 2;
        BigInteger s = ISqrt(twoNeeded);

        while (s * (s + 1) < twoNeeded)
        {
            s += 1;
        }
        while (s > 1 && (s - 1) * s >= twoNeeded)
        {
            s -= 1;
        }
        return s;
    }

    static char GetCharAt(string seed, BigInteger targetPos1Based)
    {
        BigInteger l0 = seed.Length;
        BigInteger pos = targetPos1Based;

        while (pos > l0)
        {
            BigInteger step = FindStepForPos(l0, pos);
            BigInteger prevLen = l0 + (step - 1) * step / 2;
            BigInteger offset = pos - prevLen;
            pos = 2 * step - offset;
        }

        return seed[(int)(pos - 1)];
    }

    static string Solve(string text, BigInteger startOffset)
    {
        var (seed, start, length) = ParseInput(text);
        BigInteger actualStart = start + startOffset;
        var sb = new StringBuilder(length);

        for (int i = 0; i < length; i++)
        {
            sb.Append(GetCharAt(seed, actualStart + i));
        }
        return sb.ToString();
    }

    static void Main()
    {
        string path = "Day08_2026.txt";
        string content = File.ReadAllText(path);

        Console.WriteLine($"Parte 1: {Solve(content, BigInteger.Zero)}");
        Console.WriteLine($"Parte 2: {Solve(content, Part2Offset)}");
    }
}
