using System;
using System.IO;
using System.Text.RegularExpressions;

const string inputFile = "Day03_2024.txt";

string data = File.ReadAllText(inputFile);

long part1 = 0;
foreach (Match m in Regex.Matches(data, @"mul\((\d{1,3}),(\d{1,3})\)"))
{
    part1 += long.Parse(m.Groups[1].Value) * long.Parse(m.Groups[2].Value);
}

bool enabled = true;
long part2 = 0;
foreach (Match m in Regex.Matches(data, @"mul\((\d{1,3}),(\d{1,3})\)|do\(\)|don't\(\)"))
{
    string tok = m.Value;
    if (tok == "do()") enabled = true;
    else if (tok == "don't()") enabled = false;
    else if (enabled)
    {
        part2 += long.Parse(m.Groups[1].Value) * long.Parse(m.Groups[2].Value);
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");