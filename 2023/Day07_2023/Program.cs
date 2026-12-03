using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day07_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var rankP1 = new Dictionary<char, int>
{
    ['2'] = 2,
    ['3'] = 3,
    ['4'] = 4,
    ['5'] = 5,
    ['6'] = 6,
    ['7'] = 7,
    ['8'] = 8,
    ['9'] = 9,
    ['T'] = 10,
    ['J'] = 11,
    ['Q'] = 12,
    ['K'] = 13,
    ['A'] = 14
};

var rankP2 = new Dictionary<char, int>
{
    ['J'] = 1,
    ['2'] = 2,
    ['3'] = 3,
    ['4'] = 4,
    ['5'] = 5,
    ['6'] = 6,
    ['7'] = 7,
    ['8'] = 8,
    ['9'] = 9,
    ['T'] = 10,
    ['Q'] = 12,
    ['K'] = 13,
    ['A'] = 14
};

int[] GetStrength(string hand, bool useJokers)
{
    var map = useJokers ? rankP2 : rankP1;
    var countsDict = new Dictionary<char, int>();
    int jokers = 0;

    foreach (char c in hand)
    {
        if (useJokers && c == 'J')
        {
            jokers++;
        }
        else
        {
            countsDict[c] = countsDict.GetValueOrDefault(c) + 1;
        }
    }

    var counts = countsDict.Values.OrderByDescending(v => v).ToList();
    if (useJokers)
    {
        if (counts.Count > 0) counts[0] += jokers;
        else counts.Add(jokers);
    }

    var key = new List<int>(10);
    for (int i = 0; i < 5; i++)
        key.Add(i < counts.Count ? counts[i] : 0);
    foreach (char c in hand)
        key.Add(map[c]);

    return key.ToArray();
}

int CompareKeys(int[] a, int[] b)
{
    for (int i = 0; i < a.Length; i++)
    {
        int cmp = a[i].CompareTo(b[i]);
        if (cmp != 0) return cmp;
    }
    return 0;
}

var hands = lines.Select(l =>
{
    var p = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return (Hand: p[0], Bid: long.Parse(p[1]));
}).ToList();

var sorted1 = hands.Select(h => (h.Bid, Key: GetStrength(h.Hand, false)))
                   .OrderBy(x => x.Key, Comparer<int[]>.Create(CompareKeys))
                   .ToList();
long part1 = sorted1.Select((x, idx) => (idx + 1) * x.Bid).Sum();

var sorted2 = hands.Select(h => (h.Bid, Key: GetStrength(h.Hand, true)))
                   .OrderBy(x => x.Key, Comparer<int[]>.Create(CompareKeys))
                   .ToList();
long part2 = sorted2.Select((x, idx) => (idx + 1) * x.Bid).Sum();

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");