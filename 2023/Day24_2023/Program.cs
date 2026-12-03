using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

string inputPath = "Day24_2023.txt";
string[] lines = File.ReadAllLines(inputPath).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

var hail = lines.Select(line =>
{
    var pv = line.Split('@');
    var p = pv[0].Split(',').Select(s => double.Parse(s.Trim())).ToArray();
    var v = pv[1].Split(',').Select(s => double.Parse(s.Trim())).ToArray();
    return (Px: p[0], Py: p[1], Pz: p[2], Vx: v[0], Vy: v[1], Vz: v[2]);
}).ToList();

const double LO = 200_000_000_000_000.0;
const double HI = 400_000_000_000_000.0;

int part1 = 0;
for (int i = 0; i < hail.Count; i++)
{
    var h1 = hail[i];
    for (int j = i + 1; j < hail.Count; j++)
    {
        var h2 = hail[j];
        double det = h1.Vx * h2.Vy - h1.Vy * h2.Vx;
        if (det == 0) continue;

        double dx = h2.Px - h1.Px;
        double dy = h2.Py - h1.Py;
        double t1 = (dx * h2.Vy - dy * h2.Vx) / det;
        double t2 = (dx * h1.Vy - dy * h1.Vx) / det;

        if (t1 >= 0 && t2 >= 0)
        {
            double ix = h1.Px + t1 * h1.Vx;
            double iy = h1.Py + t1 * h1.Vy;
            if (ix >= LO && ix <= HI && iy >= LO && iy <= HI)
                part1++;
        }
    }
}

double[] SolveLinearSystem(double[][] m)
{
    int n = m.Length;
    for (int col = 0; col < n; col++)
    {
        int pivot = col;
        for (int r = col + 1; r < n; r++)
            if (Math.Abs(m[r][col]) > Math.Abs(m[pivot][col])) pivot = r;

        (m[col], m[pivot]) = (m[pivot], m[col]);
        double div = m[col][col];
        for (int c = col; c <= n; c++) m[col][c] /= div;

        for (int r = 0; r < n; r++)
        {
            if (r == col) continue;
            double factor = m[r][col];
            for (int c = col; c <= n; c++) m[r][c] -= factor * m[col][c];
        }
    }
    return Enumerable.Range(0, n).Select(i => m[i][n]).ToArray();
}

var eqs = new List<double[]>();
var h0 = hail[0];
for (int i = 1; i <= 3; i++)
{
    var hi = hail[i];
    eqs.Add(new[]
    {
        hi.Vy - h0.Vy, h0.Vx - hi.Vx, 0.0,
        h0.Py - hi.Py, hi.Px - h0.Px, 0.0,
        hi.Px * hi.Vy - hi.Py * hi.Vx - h0.Px * h0.Vy + h0.Py * h0.Vx
    });
    eqs.Add(new[]
    {
        hi.Vz - h0.Vz, 0.0, h0.Vx - hi.Vx,
        h0.Pz - hi.Pz, 0.0, hi.Px - h0.Px,
        hi.Px * hi.Vz - hi.Pz * hi.Vx - h0.Px * h0.Vz + h0.Pz * h0.Vx
    });
}

var sol = SolveLinearSystem(eqs.ToArray());
long part2 = (long)Math.Round(sol[0]) + (long)Math.Round(sol[1]) + (long)Math.Round(sol[2]);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");