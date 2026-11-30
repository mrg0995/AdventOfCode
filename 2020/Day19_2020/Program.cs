using System.Text.RegularExpressions;

var blocks = File.ReadAllText("Day19_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");
var rules = new Dictionary<int, List<List<string>>>();

foreach (var line in blocks[0].Split('\n', StringSplitOptions.RemoveEmptyEntries))
{
    var parts = line.Split(": ");
    int id = int.Parse(parts[0]);
    var alts = new List<List<string>>();
    foreach (var alt in parts[1].Split(" | "))
    {
        alts.Add(alt.Split(' ').Select(t => t.Trim('"')).ToList());
    }
    rules[id] = alts;
}

var msgs = blocks[1].Split('\n', StringSplitOptions.RemoveEmptyEntries);

bool MatchSeq(string s, int pos, List<string> seq)
{
    if (seq.Count == 0) return pos == s.Length;
    if (pos >= s.Length) return false;

    string head = seq[0];
    var rest = seq.Skip(1).ToList();

    if (head.Length == 1 && !char.IsDigit(head[0]))
        return s[pos] == head[0] && MatchSeq(s, pos + 1, rest);

    int rid = int.Parse(head);
    foreach (var alt in rules[rid])
    {
        var combined = new List<string>(alt);
        combined.AddRange(rest);
        if (MatchSeq(s, pos, combined)) return true;
    }
    return false;
}

string ExpandRegex(int rid, int depth)
{
    if (depth > 20) return "(?!)";
    var branches = rules[rid].Select(alt =>
        string.Concat(alt.Select(tok =>
            tok.Length == 1 && !char.IsDigit(tok[0])
                ? Regex.Escape(tok)
                : ExpandRegex(int.Parse(tok), depth + 1))));
    return "(?:" + string.Join("|", branches) + ")";
}

int p1 = msgs.Count(m => MatchSeq(m, 0, ["0"]));

string r42 = ExpandRegex(42, 0);
string r31 = ExpandRegex(31, 0);
int p2 = msgs.Count(m =>
{
    for (int n = 1; n < 10; n++)
        for (int k = n + 1; k < 12; k++)
            if (Regex.IsMatch(m, $"^(?:{r42}){{{k}}}(?:{r31}){{{n}}}$"))
                return true;
    return false;
});

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");