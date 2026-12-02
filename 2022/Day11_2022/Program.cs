using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

static List<Monkey> ParseMonkeys(string raw)
{
    var list = new List<Monkey>();
    foreach (var block in raw.Trim().Split("\n\n"))
    {
        var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var items = Regex.Matches(lines[1], @"\d+").Select(m => long.Parse(m.Value)).ToList();

        var opExpr = lines[2].Split('=', 2)[1].Trim();
        Func<long, long> op;
        if (opExpr == "old * old")
        {
            op = old => old * old;
        }
        else if (opExpr.Contains('+'))
        {
            long addVal = long.Parse(opExpr.Split('+')[1].Trim());
            op = old => old + addVal;
        }
        else
        {
            long mulVal = long.Parse(opExpr.Split('*')[1].Trim());
            op = old => old * mulVal;
        }

        long div = long.Parse(Regex.Match(lines[3], @"\d+").Value);
        int tTarget = int.Parse(Regex.Match(lines[4], @"\d+").Value);
        int fTarget = int.Parse(Regex.Match(lines[5], @"\d+").Value);

        list.Add(new Monkey(items, op, div, tTarget, fTarget));
    }
    return list;
}

static long RunRounds(string raw, int rounds, bool reliefDiv3)
{
    var monkeys = ParseMonkeys(raw);
    long mod = 1;
    foreach (var m in monkeys) mod *= m.Div;

    for (int r = 0; r < rounds; r++)
    {
        foreach (var m in monkeys)
        {
            while (m.Items.Count > 0)
            {
                m.Inspections++;
                long worry = m.Op(m.Items.Dequeue());
                if (reliefDiv3)
                    worry /= 3;
                else
                    worry %= mod;

                int target = worry % m.Div == 0 ? m.TrueTarget : m.FalseTarget;
                monkeys[target].Items.Enqueue(worry);
            }
        }
    }

    var top2 = monkeys.Select(m => m.Inspections).OrderByDescending(v => v).Take(2).ToArray();
    return top2[0] * top2[1];
}

var raw = File.ReadAllText("Day11_2022.txt").Replace("\r\n", "\n");
Console.WriteLine($"Part 1: {RunRounds(raw, 20, true)} | Part 2: {RunRounds(raw, 10_000, false)}");

sealed class Monkey(List<long> items, Func<long, long> op, long div, int trueTarget, int falseTarget)
{
    public Queue<long> Items { get; } = new(items);
    public Func<long, long> Op { get; } = op;
    public long Div { get; } = div;
    public int TrueTarget { get; } = trueTarget;
    public int FalseTarget { get; } = falseTarget;
    public long Inspections { get; set; }
}