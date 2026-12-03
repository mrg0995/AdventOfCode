using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day08_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

string instructions = lines[0].Trim();
var network = new Dictionary<string, (string Left, string Right)>();

foreach (var line in lines.Skip(1))
{
    var eqSplit = line.Split('=', 2);
    string node = eqSplit[0].Trim();
    var lr = eqSplit[1].Trim().Trim('(', ')').Split(',', 2);
    network[node] = (lr[0].Trim(), lr[1].Trim());
}

long StepsUntil(string start, Func<string, bool> isGoal)
{
    string cur = start;
    long steps = 0;
    int len = instructions.Length;
    while (!isGoal(cur))
    {
        char move = instructions[(int)(steps % len)];
        cur = move == 'L' ? network[cur].Left : network[cur].Right;
        steps++;
    }
    return steps;
}

long Gcd(long a, long b)
{
    while (b != 0)
    {
        long t = b;
        b = a % b;
        a = t;
    }
    return a;
}

long Lcm(long a, long b) => (a / Gcd(a, b)) * b;

long part1 = StepsUntil("AAA", n => n == "ZZZ");

var starts = network.Keys.Where(k => k.EndsWith('A')).ToList();
long part2 = starts.Select(s => StepsUntil(s, n => n.EndsWith('Z'))).Aggregate(Lcm);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");