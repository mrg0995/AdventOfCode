var blocks = File.ReadAllText("Day22_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");
var p1Init = blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(int.Parse).ToList();
var p2Init = blocks[1].Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(int.Parse).ToList();

static long Score(IReadOnlyList<int> deck)
{
    long sum = 0;
    for (int i = 0; i < deck.Count; i++)
        sum += (long)deck[i] * (deck.Count - i);
    return sum;
}

static long Combat(List<int> d1, List<int> d2)
{
    var q1 = new Queue<int>(d1);
    var q2 = new Queue<int>(d2);
    while (q1.Count > 0 && q2.Count > 0)
    {
        int c1 = q1.Dequeue(), c2 = q2.Dequeue();
        if (c1 > c2) { q1.Enqueue(c1); q1.Enqueue(c2); }
        else { q2.Enqueue(c2); q2.Enqueue(c1); }
    }
    return Score(q1.Count > 0 ? q1.ToList() : q2.ToList());
}

static (int winner, List<int> deck) RecursiveCombat(List<int> d1, List<int> d2)
{
    var q1 = new Queue<int>(d1);
    var q2 = new Queue<int>(d2);
    var seen = new HashSet<string>();

    while (q1.Count > 0 && q2.Count > 0)
    {
        string key = $"{string.Join(',', q1)}|{string.Join(',', q2)}";
        if (!seen.Add(key)) return (1, q1.ToList());

        int c1 = q1.Dequeue(), c2 = q2.Dequeue();
        int winner;
        if (q1.Count >= c1 && q2.Count >= c2)
            (winner, _) = RecursiveCombat(q1.Take(c1).ToList(), q2.Take(c2).ToList());
        else
            winner = c1 > c2 ? 1 : 2;

        if (winner == 1) { q1.Enqueue(c1); q1.Enqueue(c2); }
        else { q2.Enqueue(c2); q2.Enqueue(c1); }
    }
    return q1.Count > 0 ? (1, q1.ToList()) : (2, q2.ToList());
}

Console.WriteLine($"Parte 1: {Combat(p1Init, p2Init)}");
var (_, winDeck) = RecursiveCombat(p1Init, p2Init);
Console.WriteLine($"Parte 2: {Score(winDeck)}");