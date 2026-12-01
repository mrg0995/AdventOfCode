using System.IO;
using System.Text.RegularExpressions;

string text = File.ReadAllText("Day21_2021.txt");
var matches = Regex.Matches(text, @"starting position:\s*(\d+)");
int p1Start = int.Parse(matches[0].Groups[1].Value);
int p2Start = int.Parse(matches[1].Groups[1].Value);

int pos1 = p1Start, pos2 = p2Start;
int score1 = 0, score2 = 0;
int die = 1, rolls = 0, turn = 0;

while (score1 < 1000 && score2 < 1000)
{
    int move = 0;
    for (int i = 0; i < 3; i++)
    {
        move += die;
        die = die == 100 ? 1 : die + 1;
        rolls++;
    }
    if (turn % 2 == 0)
    {
        pos1 = ((pos1 + move - 1) % 10) + 1;
        score1 += pos1;
    }
    else
    {
        pos2 = ((pos2 + move - 1) % 10) + 1;
        score2 += pos2;
    }
    turn++;
}

long part1 = (long)Math.Min(score1, score2) * rolls;

(int Move, long Ways)[] rollCounts =
[
    (3, 1),
    (4, 3),
    (5, 6),
    (6, 7),
    (7, 6),
    (8, 3),
    (9, 1)
];

var memo = new Dictionary<(int P1, int S1, int P2, int S2), (long W1, long W2)>();

(long W1, long W2) CountWins(int p1, int s1, int p2, int s2)
{
    if (s1 >= 21) return (1, 0);
    if (s2 >= 21) return (0, 1);

    var key = (p1, s1, p2, s2);
    if (memo.TryGetValue(key, out var cached)) return cached;

    long w1Total = 0, w2Total = 0;
    foreach (var (mv, ways) in rollCounts)
    {
        int np1 = ((p1 + mv - 1) % 10) + 1;
        int ns1 = s1 + np1;
        var sub = CountWins(p2, s2, np1, ns1);
        w1Total += ways * sub.W2;
        w2Total += ways * sub.W1;
    }

    var result = (w1Total, w2Total);
    memo[key] = result;
    return result;
}

var wins = CountWins(p1Start, 0, p2Start, 0);
long part2 = Math.Max(wins.W1, wins.W2);

Console.WriteLine($"Day 21 - Part 1: {part1}");
Console.WriteLine($"Day 21 - Part 2: {part2}");