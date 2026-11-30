using System.Text.RegularExpressions;

var blocks = File.ReadAllText("Day04_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");
string[] req = ["byr", "iyr", "eyr", "hgt", "hcl", "ecl", "pid"];
HashSet<string> validEcl = ["amb", "blu", "brn", "gry", "grn", "hzl", "oth"];

var passports = blocks.Select(b =>
    b.Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries)
     .Select(kv => kv.Split(':'))
     .ToDictionary(a => a[0], a => a[1])
).ToList();

bool HasReq(Dictionary<string, string> d) => req.All(d.ContainsKey);

bool IsValid(Dictionary<string, string> d)
{
    if (!HasReq(d)) return false;
    if (!int.TryParse(d["byr"], out int byr) || byr < 1920 || byr > 2002) return false;
    if (!int.TryParse(d["iyr"], out int iyr) || iyr < 2010 || iyr > 2020) return false;
    if (!int.TryParse(d["eyr"], out int eyr) || eyr < 2020 || eyr > 2030) return false;

    string hgt = d["hgt"];
    if (hgt.EndsWith("cm") && (!int.TryParse(hgt[..^2], out int cm) || cm < 150 || cm > 193)) return false;
    else if (hgt.EndsWith("in") && (!int.TryParse(hgt[..^2], out int inch) || inch < 59 || inch > 76)) return false;
    else if (!hgt.EndsWith("cm") && !hgt.EndsWith("in")) return false;

    if (!Regex.IsMatch(d["hcl"], @"^#[0-9a-f]{6}$")) return false;
    if (!validEcl.Contains(d["ecl"])) return false;
    if (!Regex.IsMatch(d["pid"], @"^\d{9}$")) return false;
    return true;
}

Console.WriteLine($"Parte 1: {passports.Count(HasReq)}");
Console.WriteLine($"Parte 2: {passports.Count(IsValid)}");