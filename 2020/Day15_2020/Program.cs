var seeds = File.ReadAllText("Day15_2020.txt")
    .Trim()
    .Split(',', StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray();

int Play(int targetTurn)
{
    var lastTurn = new int[targetTurn];
    Array.Fill(lastTurn, -1);

    for (int i = 0; i < seeds.Length - 1; i++)
        lastTurn[seeds[i]] = i + 1;

    int spoken = seeds[^1];
    for (int turn = seeds.Length; turn < targetTurn; turn++)
    {
        int prev = lastTurn[spoken];
        lastTurn[spoken] = turn;
        spoken = prev == -1 ? 0 : turn - prev;
    }
    return spoken;
}

Console.WriteLine($"Parte 1: {Play(2020)}");
Console.WriteLine($"Parte 2: {Play(30_000_000)}");