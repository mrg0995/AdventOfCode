using System;
using System.Collections.Generic;
using System.IO;

var rawLines = File.ReadAllLines("Day06_2025");
var lines = new List<string>();
foreach (var l in rawLines)
{
    var trimmedEnd = l.TrimEnd('\r');
    if (trimmedEnd.Length > 0) lines.Add(trimmedEnd);
}

int alto = lines.Count;
int ancho = 0;
foreach (var l in lines) if (l.Length > ancho) ancho = l.Length;

var grid = new char[alto, ancho];
for (int r = 0; r < alto; r++)
{
    for (int c = 0; c < ancho; c++)
        grid[r, c] = c < lines[r].Length ? lines[r][c] : ' ';
}

var filasNums = new List<string[]>();
for (int r = 0; r < alto - 1; r++)
{
    string rowStr = new string(Enumerable.Range(0, ancho).Select(c => grid[r, c]).ToArray());
    filasNums.Add(rowStr.Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
string opRowStr = new string(Enumerable.Range(0, ancho).Select(c => grid[alto - 1, c]).ToArray());
var opsP1 = opRowStr.Split(' ', StringSplitOptions.RemoveEmptyEntries);

long parte1 = 0;
for (int col = 0; col < opsP1.Length; col++)
{
    string op = opsP1[col];
    long acc = op == "+" ? 0 : 1;
    for (int r = 0; r < filasNums.Count; r++)
    {
        long v = long.Parse(filasNums[r][col]);
        acc = op == "+" ? acc + v : acc * v;
    }
    parte1 += acc;
}

var bloques = new List<List<char[]>>();
var bloqueActual = new List<char[]>();

for (int c = 0; c < ancho; c++)
{
    var colChars = new char[alto];
    bool allSpace = true;
    for (int r = 0; r < alto; r++)
    {
        colChars[r] = grid[r, c];
        if (colChars[r] != ' ') allSpace = false;
    }

    if (allSpace)
    {
        if (bloqueActual.Count > 0)
        {
            bloques.Add(bloqueActual);
            bloqueActual = new List<char[]>();
        }
    }
    else
    {
        bloqueActual.Add(colChars);
    }
}
if (bloqueActual.Count > 0) bloques.Add(bloqueActual);

long parte2 = 0;
for (int b = bloques.Count - 1; b >= 0; b--)
{
    var bloque = bloques[b];
    char op = ' ';
    foreach (var col in bloque)
    {
        if (col[alto - 1] == '+' || col[alto - 1] == '*')
            op = col[alto - 1];
    }

    var nums = new List<long>();
    for (int i = bloque.Count - 1; i >= 0; i--)
    {
        var col = bloque[i];
        string digs = new string(col[..(alto - 1)].Where(char.IsDigit).ToArray());
        if (!string.IsNullOrEmpty(digs)) nums.Add(long.Parse(digs));
    }

    long acc = op == '+' ? 0 : 1;
    foreach (var v in nums) acc = op == '+' ? acc + v : acc * v;
    parte2 += acc;
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");