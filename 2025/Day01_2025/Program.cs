using System;
using System.IO;

var rotaciones = File.ReadAllLines("Day01_2025");
int pos = 50;
int parte1 = 0;
int parte2 = 0;

foreach (var raw in rotaciones)
{
    var rot = raw.Trim();
    if (string.IsNullOrEmpty(rot)) continue;

    char dir = rot[0];
    int pasos = int.Parse(rot[1..]);
    int pasoDir = dir == 'L' ? -1 : 1;

    for (int i = 0; i < pasos; i++)
    {
        pos = ((pos + pasoDir) % 100 + 100) % 100;
        if (pos == 0) parte2++;
    }

    if (pos == 0) parte1++;
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");