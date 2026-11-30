var seed = File.ReadAllText("Day23_2020.txt").Trim().Select(ch => ch - '0').ToArray();

static int[] RunCups(int[] seedArr, int totalCups, int moves)
{
    var nxt = new int[totalCups + 1];
    int prev = seedArr[0];
    for (int i = 1; i < seedArr.Length; i++)
    {
        nxt[prev] = seedArr[i];
        prev = seedArr[i];
    }
    for (int v = seedArr.Length + 1; v <= totalCups; v++)
    {
        nxt[prev] = v;
        prev = v;
    }
    nxt[prev] = seedArr[0];

    int cur = seedArr[0];
    for (int m = 0; m < moves; m++)
    {
        int p1 = nxt[cur];
        int p2 = nxt[p1];
        int p3 = nxt[p2];
        nxt[cur] = nxt[p3];

        int dest = cur > 1 ? cur - 1 : totalCups;
        while (dest == p1 || dest == p2 || dest == p3)
            dest = dest > 1 ? dest - 1 : totalCups;

        nxt[p3] = nxt[dest];
        nxt[dest] = p1;
        cur = nxt[cur];
    }
    return nxt;
}

var nxt1 = RunCups(seed, seed.Length, 100);
var sb = new System.Text.StringBuilder();
for (int cur = nxt1[1]; cur != 1; cur = nxt1[cur]) sb.Append(cur);

var nxt2 = RunCups(seed, 1_000_000, 10_000_000);
long cA = nxt2[1];
long cB = nxt2[(int)cA];

Console.WriteLine($"Parte 1: {sb}");
Console.WriteLine($"Parte 2: {cA * cB}");