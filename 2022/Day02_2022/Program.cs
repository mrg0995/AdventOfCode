using System;
using System.IO;

var lines = File.ReadAllLines("Day02_2022.txt");
int part1 = 0;
int part2 = 0;

static int ShapeScore(char c) => c switch
{
    'A' or 'X' => 1,
    'B' or 'Y' => 2,
    'C' or 'Z' => 3,
    _ => throw new ArgumentException($"Invalid move: {c}")
};

static char WinAgainst(char opp) => opp switch
{
    'A' => 'B',
    'B' => 'C',
    'C' => 'A',
    _ => throw new ArgumentException()
};

static char LoseAgainst(char opp) => opp switch
{
    'A' => 'C',
    'B' => 'A',
    'C' => 'B',
    _ => throw new ArgumentException()
};

static int RoundScore(char opp, char me)
{
    int oppS = ShapeScore(opp);
    int meS = ShapeScore(me);
    int outcome = oppS == meS ? 3 : (WinAgainst(opp) == me ? 6 : 0);
    return meS + outcome;
}

foreach (var line in lines)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    char opp = parts[0][0];
    char second = parts[1][0];

    part1 += RoundScore(opp, second);

    part2 += second switch
    {
        'X' => ShapeScore(LoseAgainst(opp)) + 0,
        'Y' => ShapeScore(opp) + 3,
        'Z' => ShapeScore(WinAgainst(opp)) + 6,
        _ => throw new ArgumentException()
    };
}

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");