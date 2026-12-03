using System;
using System.Collections.Generic;
using System.IO;

string inputPath = "Day02_2023.txt";
string[] lines = File.ReadAllLines(inputPath);

var games = new List<(int Id, int Red, int Green, int Blue)>();

foreach (var line in lines)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var parts = line.Split(':', 2);
    int id = int.Parse(parts[0].Split(' ', StringSplitOptions.RemoveEmptyEntries)[1]);
    int maxR = 0, maxG = 0, maxB = 0;

    foreach (var draw in parts[1].Split(';'))
    {
        foreach (var item in draw.Split(','))
        {
            var tokens = item.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int count = int.Parse(tokens[0]);
            switch (tokens[1])
            {
                case "red": if (count > maxR) maxR = count; break;
                case "green": if (count > maxG) maxG = count; break;
                case "blue": if (count > maxB) maxB = count; break;
            }
        }
    }
    games.Add((id, maxR, maxG, maxB));
}

int part1 = 0;
long part2 = 0;

foreach (var g in games)
{
    if (g.Red <= 12 && g.Green <= 13 && g.Blue <= 14)
        part1 += g.Id;
    part2 += (long)g.Red * g.Green * g.Blue;
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");