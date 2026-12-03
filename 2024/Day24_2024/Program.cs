using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

const string inputFile = "Day24_2024.txt";

string raw = File.ReadAllText(inputFile).Replace("\r\n", "\n").Trim();
var blocks = raw.Split("\n\n");

var initialValues = new Dictionary<string, int>();
foreach (var line in blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var parts = line.Split(':', 2);
    initialValues[parts[0].Trim()] = int.Parse(parts[1].Trim());
}

var gates = new List<(string In1, string Op, string In2, string Out)>();
foreach (var line in blocks[1].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var parts = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length == 5)
    {
        gates.Add((parts[0], parts[1], parts[2], parts[4]));
    }
}

Dictionary<string, int> EvalCircuit(Dictionary<string, int> init, List<(string In1, string Op, string In2, string Out)> gateList)
{
    var env = new Dictionary<string, int>(init);
    var pending = new List<(string In1, string Op, string In2, string Out)>(gateList);

    while (pending.Count > 0)
    {
        var next = new List<(string In1, string Op, string In2, string Out)>();
        bool progressed = false;

        foreach (var g in pending)
        {
            if (env.TryGetValue(g.In1, out int a) && env.TryGetValue(g.In2, out int b))
            {
                env[g.Out] = g.Op switch
                {
                    "AND" => a & b,
                    "OR" => a | b,
                    "XOR" => a ^ b,
                    _ => 0
                };
                progressed = true;
            }
            else
            {
                next.Add(g);
            }
        }

        if (!progressed) break;
        pending = next;
    }

    return env;
}

var evaluated = EvalCircuit(initialValues, gates);
var zWires = evaluated.Keys
    .Where(k => k.StartsWith('z'))
    .OrderByDescending(k => k, StringComparer.Ordinal)
    .ToList();

string binaryStr = string.Concat(zWires.Select(w => evaluated[w].ToString()));
long part1 = Convert.ToInt64(binaryStr, 2);

int maxZNum = zWires.Max(w => int.Parse(w[1..]));
string lastZ = $"z{maxZNum:D2}";
var swapped = new HashSet<string>();

foreach (var g in gates)
{
    if (g.Out.StartsWith('z') && g.Out != lastZ && g.Op != "XOR")
    {
        swapped.Add(g.Out);
    }

    if (g.Op == "XOR" && !g.Out.StartsWith('z'))
    {
        bool hasXy = (g.In1[0] is 'x' or 'y') && (g.In2[0] is 'x' or 'y');
        if (!hasXy) swapped.Add(g.Out);
    }

    bool isFirstPair = (g.In1 == "x00" && g.In2 == "y00") || (g.In1 == "y00" && g.In2 == "x00");

    if (g.Op == "AND" && !isFirstPair)
    {
        bool feedsOr = gates.Any(other => other.Op == "OR" && (other.In1 == g.Out || other.In2 == g.Out));
        if (!feedsOr) swapped.Add(g.Out);
    }

    if (g.Op == "XOR" && (g.In1[0] is 'x' or 'y') && (g.In2[0] is 'x' or 'y') && !isFirstPair)
    {
        bool feedsXor = gates.Any(other => other.Op == "XOR" && (other.In1 == g.Out || other.In2 == g.Out));
        if (!feedsXor) swapped.Add(g.Out);
    }
}

string part2 = string.Join(",", swapped.OrderBy(s => s, StringComparer.Ordinal));

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");