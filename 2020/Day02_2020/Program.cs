using System.Text.RegularExpressions;

var regex = new Regex(@"(\d+)-(\d+) ([a-z]): ([a-z]+)");
int p1 = 0, p2 = 0;

foreach (var line in File.ReadAllLines("Day02_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)))
{
    var m = regex.Match(line);
    int lo = int.Parse(m.Groups[1].Value);
    int hi = int.Parse(m.Groups[2].Value);
    char ch = m.Groups[3].Value[0];
    string pw = m.Groups[4].Value;

    int count = pw.Count(c => c == ch);
    if (count >= lo && count <= hi) p1++;
    if ((pw[lo - 1] == ch) ^ (pw[hi - 1] == ch)) p2++;
}

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");