using System;
using System.Collections.Generic;
using System.IO;

static int FindMarker(string stream, int length)
{
    for (int i = length; i <= stream.Length; i++)
    {
        var window = new HashSet<char>(stream[(i - length)..i]);
        if (window.Count == length)
            return i;
    }
    return -1;
}

string stream = File.ReadAllText("Day06_2022.txt").Trim();
Console.WriteLine($"Part 1: {FindMarker(stream, 4)} | Part 2: {FindMarker(stream, 14)}");