using System;
using System.Collections.Generic;
using System.IO;

var monkeys = new Dictionary<string, string>();
foreach (var rawLine in File.ReadAllLines("Day21_2022.txt"))
{
    var line = rawLine.Trim();
    if (string.IsNullOrEmpty(line)) continue;
    var idx = line.IndexOf(':');
    monkeys[line[..idx].Trim()] = line[(idx + 1)..].Trim();
}

long Eval(string name, long? humnOverride = null)
{
    if (name == "humn" && humnOverride.HasValue) return humnOverride.Value;
    var parts = monkeys[name].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 1) return long.Parse(parts[0]);

    long a = Eval(parts[0], humnOverride);
    long b = Eval(parts[2], humnOverride);
    return parts[1] switch
    {
        "+" => a + b,
        "-" => a - b,
        "*" => a * b,
        "/" => a / b,
        _ => throw new ArgumentException()
    };
}

bool DependsOnHumn(string name)
{
    if (name == "humn") return true;
    var parts = monkeys[name].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 1) return false;
    return DependsOnHumn(parts[0]) || DependsOnHumn(parts[2]);
}

long SolveForHumn(string name, long target)
{
    if (name == "humn") return target;
    var parts = monkeys[name].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string a = parts[0], op = parts[1], b = parts[2];

    if (DependsOnHumn(a))
    {
        long rhs = Eval(b);
        long nextTarget = op switch
        {
            "+" => target - rhs,
            "-" => target + rhs,
            "*" => target / rhs,
            "/" => target * rhs,
            _ => throw new ArgumentException()
        };
        return SolveForHumn(a, nextTarget);
    }
    else
    {
        long lhs = Eval(a);
        long nextTarget = op switch
        {
            "+" => target - lhs,
            "-" => lhs - target,
            "*" => target / lhs,
            "/" => lhs / target,
            _ => throw new ArgumentException()
        };
        return SolveForHumn(b, nextTarget);
    }
}

long part1 = Eval("root");
var rootParts = monkeys["root"].Split(' ', StringSplitOptions.RemoveEmptyEntries);
long part2 = DependsOnHumn(rootParts[0])
    ? SolveForHumn(rootParts[0], Eval(rootParts[2]))
    : SolveForHumn(rootParts[2], Eval(rootParts[0]));

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");