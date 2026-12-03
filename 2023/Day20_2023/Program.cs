using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day20_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var types = new Dictionary<string, char>();
var outputs = new Dictionary<string, string[]>();
var inputs = new Dictionary<string, List<string>>();

foreach (var line in lines)
{
    var lr = line.Split(" -> ", 2);
    string lhs = lr[0];
    var dests = lr[1].Split(',', StringSplitOptions.TrimEntries);

    string name;
    char mtype;
    if (lhs == "broadcaster")
    {
        name = "broadcaster";
        mtype = 'B';
    }
    else
    {
        mtype = lhs[0];
        name = lhs[1..];
    }

    types[name] = mtype;
    outputs[name] = dests;
    foreach (var d in dests)
    {
        if (!inputs.TryGetValue(d, out var list))
        {
            list = new List<string>();
            inputs[d] = list;
        }
        list.Add(name);
    }
}

long Gcd(long a, long b)
{
    while (b != 0) { long t = b; b = a % b; a = t; }
    return a;
}
long Lcm(long a, long b) => (a / Gcd(a, b)) * b;

var ffState = types.Where(kv => kv.Value == '%').ToDictionary(kv => kv.Key, _ => false);
var conjMem = types.Where(kv => kv.Value == '&')
    .ToDictionary(kv => kv.Key, kv => inputs.GetValueOrDefault(kv.Key, new List<string>()).ToDictionary(s => s, _ => false));

long lowTotal = 0, highTotal = 0;
string? rxFeeder = inputs.TryGetValue("rx", out var rxIn) && rxIn.Count > 0 ? rxIn[0] : null;
var watchSources = rxFeeder != null ? inputs.GetValueOrDefault(rxFeeder, new List<string>()).ToHashSet() : new HashSet<string>();
var firstHigh = new Dictionary<string, long>();

long presses = 0;
while (true)
{
    presses++;
    var q = new Queue<(string Src, string Dst, bool High)>();
    q.Enqueue(("button", "broadcaster", false));

    while (q.Count > 0)
    {
        var (src, dst, high) = q.Dequeue();
        if (presses <= 1000)
        {
            if (high) highTotal++;
            else lowTotal++;
        }

        if (rxFeeder != null && dst == rxFeeder && high && watchSources.Contains(src) && !firstHigh.ContainsKey(src))
            firstHigh[src] = presses;

        if (!types.TryGetValue(dst, out char mtype)) continue;

        if (mtype == 'B')
        {
            foreach (var nxt in outputs[dst]) q.Enqueue((dst, nxt, high));
        }
        else if (mtype == '%')
        {
            if (!high)
            {
                ffState[dst] = !ffState[dst];
                bool outP = ffState[dst];
                foreach (var nxt in outputs[dst]) q.Enqueue((dst, nxt, outP));
            }
        }
        else if (mtype == '&')
        {
            conjMem[dst][src] = high;
            bool outP = !conjMem[dst].Values.All(v => v);
            foreach (var nxt in outputs[dst]) q.Enqueue((dst, nxt, outP));
        }
    }

    if (presses >= 1000 && (watchSources.Count == 0 || firstHigh.Count == watchSources.Count))
        break;
}

long part1 = lowTotal * highTotal;
long part2 = watchSources.Count > 0 ? firstHigh.Values.Aggregate(Lcm) : 0;

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");