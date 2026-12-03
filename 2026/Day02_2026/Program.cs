string inputPath = ResolveInputPath("Day02_2026");
string input = File.ReadAllText(inputPath);

var (part1, part2) = SolveDay2(input);
Console.WriteLine($"Día 2 -> Parte 1: {part1}, Parte 2: {part2}");

static string ResolveInputPath(string fileName)
{
    string inBaseDir = Path.Combine(AppContext.BaseDirectory, fileName);
    if (File.Exists(inBaseDir))
        return inBaseDir;

    string inCurrentDir = Path.Combine(Environment.CurrentDirectory, fileName);
    if (File.Exists(inCurrentDir))
        return inCurrentDir;

    throw new FileNotFoundException($"No se encontró '{fileName}' en '{AppContext.BaseDirectory}' ni en '{Environment.CurrentDirectory}'.");
}

static int StepDistance(int currentPos, int targetPos)
{
    int dist = (targetPos + 6 - currentPos) % 6;
    return dist == 0 ? 6 : dist;
}

static (long Part1, long Part2) SolveDay2(string input)
{
    const string cycle = "roygbv";
    var colorIndex = new Dictionary<char, int>(6);
    for (int i = 0; i < cycle.Length; i++)
        colorIndex[cycle[i]] = i;

    var instructions = input
        .Where(c => colorIndex.ContainsKey(c))
        .ToList();

    int pos = 0;
    long part1 = 0;
    foreach (char c in instructions)
    {
        int target = colorIndex[c];
        part1 += StepDistance(pos, target);
        pos = target;
    }

    var remaining = new int[6];
    foreach (char c in instructions)
        remaining[colorIndex[c]]++;

    pos = 0;
    long part2 = 0;
    int totalSteps = instructions.Count;

    for (int step = 0; step < totalSteps; step++)
    {
        int bestTarget = -1;
        int bestDist = -1;

        for (int candidate = 0; candidate < 6; candidate++)
        {
            if (remaining[candidate] <= 0)
                continue;

            int dist = StepDistance(pos, candidate);
            if (dist > bestDist)
            {
                bestDist = dist;
                bestTarget = candidate;
            }
        }

        part2 += bestDist;
        remaining[bestTarget]--;
        pos = bestTarget;
    }

    return (part1, part2);
}