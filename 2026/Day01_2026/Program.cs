using System.Globalization;

string inputPath = ResolveInputPath("Day01_2026.txt");
string input = File.ReadAllText(inputPath);

var (part1, part2) = SolveDay1(input);
Console.WriteLine($"Día 1 -> Parte 1: {part1}, Parte 2: {part2}");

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

static (long Part1, long Part2) SolveDay1(string input)
{
    var counts = new Dictionary<int, int>();

    foreach (var rawLine in input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
    {
        var token = rawLine.Trim();
        if (token.Length == 0)
            continue;

        int id = int.Parse(token, CultureInfo.InvariantCulture);
        counts[id] = counts.GetValueOrDefault(id) + 1;
    }

    var orderedByFreqDesc = counts
        .OrderByDescending(kvp => kvp.Value)
        .ThenBy(kvp => kvp.Key)
        .Select(kvp => (long)kvp.Key)
        .ToList();

    long part1 = orderedByFreqDesc.Take(3).Aggregate(1L, (acc, id) => acc * id);

    var orderedByFreqAsc = counts
        .OrderBy(kvp => kvp.Value)
        .ThenBy(kvp => kvp.Key)
        .Select(kvp => (long)kvp.Key)
        .ToList();

    long part2 = orderedByFreqAsc.Take(3).Aggregate(1L, (acc, id) => acc * id);

    return (part1, part2);
}