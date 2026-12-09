using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    const long MaxFourDigits = 9999;

    static long ApplyButton(long val, string btn, long? maxVal)
    {
        string inner = btn.Substring(1, btn.Length - 2);
        long nxt;

        if (inner == "oct")
        {
            nxt = long.Parse(Convert.ToString(val, 8));
        }
        else if (inner == "bksp")
        {
            string s = val.ToString();
            nxt = s.Length <= 1 ? 0 : long.Parse(s.Substring(0, s.Length - 1));
        }
        else if (inner.Contains("->"))
        {
            string[] parts = inner.Split(new[] { "->" }, StringSplitOptions.None);
            nxt = long.Parse(val.ToString().Replace(parts[0], parts[1]));
        }
        else if (inner.StartsWith("*"))
        {
            nxt = val * long.Parse(inner.Substring(1));
        }
        else if (inner.StartsWith("/"))
        {
            long divisor = long.Parse(inner.Substring(1));
            nxt = val / divisor;
        }
        else
        {
            nxt = val == 0 ? long.Parse(inner) : long.Parse(val.ToString() + inner);
        }

        if (maxVal.HasValue && nxt > maxVal.Value)
        {
            return val;
        }
        return nxt;
    }

    static long Solve(string text, int? maxPresses, long? maxVal)
    {
        var buttons = new List<string>();
        foreach (Match match in Regex.Matches(text, @"\[[^\]]+\]"))
        {
            buttons.Add(match.Value);
        }

        if (buttons.Count == 0)
        {
            throw new ArgumentException("No se encontraron botones con formato [A] en el input.");
        }

        var reachable = new HashSet<long> { 0 };
        var frontier = new HashSet<long> { 0 };
        int steps = 0;

        while (frontier.Count > 0 && (!maxPresses.HasValue || steps < maxPresses.Value))
        {
            var nextFrontier = new HashSet<long>();
            foreach (long val in frontier)
            {
                foreach (string btn in buttons)
                {
                    long nxt = ApplyButton(val, btn, maxVal);
                    if (reachable.Add(nxt))
                    {
                        nextFrontier.Add(nxt);
                    }
                }
            }
            frontier = nextFrontier;
            steps++;
        }

        long sum = 0;
        foreach (long n in reachable)
        {
            sum += n;
        }
        return sum;
    }

    static long SolvePart1(string text) => Solve(text, maxPresses: 3, maxVal: null);

    static long SolvePart2(string text) => Solve(text, maxPresses: null, maxVal: MaxFourDigits);

    static void Main()
    {
        string path = "Day05_2026.txt";
        string content = File.ReadAllText(path);

        Console.WriteLine($"Parte 1: {SolvePart1(content)}");
        Console.WriteLine($"Parte 2: {SolvePart2(content)}");
    }
}
