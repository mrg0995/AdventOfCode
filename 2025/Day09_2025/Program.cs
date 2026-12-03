using System;
using System.Collections.Generic;
using System.IO;

var lines = File.ReadAllLines("Day09_2025");
var pts = new List<(long x, long y)>();

foreach (var raw in lines)
{
    var l = raw.Trim();
    if (string.IsNullOrEmpty(l)) continue;
    var p = l.Split(',');
    pts.Add((long.Parse(p[0]), long.Parse(p[1])));
}

int n = pts.Count;
var edges = new List<((long x, long y) a, (long x, long y) b)>(n);
for (int i = 0; i < n; i++)
    edges.Add((pts[i], pts[(i + 1) % n]));

bool PuntoValido(double px, double py)
{
    foreach (var (a, b) in edges)
    {
        if (a.x == b.x && Math.Abs(a.x - px) < 1e-9 && py >= Math.Min(a.y, b.y) && py <= Math.Max(a.y, b.y))
            return true;
        if (a.y == b.y && Math.Abs(a.y - py) < 1e-9 && px >= Math.Min(a.x, b.x) && px <= Math.Max(a.x, b.x))
            return true;
    }

    int cruces = 0;
    foreach (var (a, b) in edges)
    {
        if (a.x == b.x)
        {
            long ymin = Math.Min(a.y, b.y);
            long ymax = Math.Max(a.y, b.y);
            if (py >= ymin && py < ymax && a.x > px)
                cruces++;
        }
    }
    return cruces % 2 == 1;
}

bool RectanguloValido(long xMin, long xMax, long yMin, long yMax)
{
    (long x, long y)[] corners = [(xMin, yMin), (xMin, yMax), (xMax, yMin), (xMax, yMax)];
    foreach (var (cx, cy) in corners)
    {
        if (!PuntoValido(cx, cy)) return false;
    }

    foreach (var (a, b) in edges)
    {
        if (a.x == b.x)
        {
            if (a.x > xMin && a.x < xMax)
            {
                long ymin = Math.Min(a.y, b.y);
                long ymax = Math.Max(a.y, b.y);
                if (Math.Max(ymin, yMin) < Math.Min(ymax, yMax)) return false;
            }
        }
        else if (a.y == b.y)
        {
            if (a.y > yMin && a.y < yMax)
            {
                long xmin = Math.Min(a.x, b.x);
                long xmax = Math.Max(a.x, b.x);
                if (Math.Max(xmin, xMin) < Math.Min(xmax, xMax)) return false;
            }
        }
    }

    if (!PuntoValido((xMin + xMax) / 2.0, (yMin + yMax) / 2.0)) return false;
    return true;
}

long parte1 = 0;
long parte2 = 0;

for (int i = 0; i < n; i++)
{
    var (x1, y1) = pts[i];
    for (int j = i + 1; j < n; j++)
    {
        var (x2, y2) = pts[j];
        long area = (Math.Abs(x1 - x2) + 1) * (Math.Abs(y1 - y2) + 1);
        if (area > parte1) parte1 = area;

        long xmin = Math.Min(x1, x2), xmax = Math.Max(x1, x2);
        long ymin = Math.Min(y1, y2), ymax = Math.Max(y1, y2);
        if (area > parte2 && RectanguloValido(xmin, xmax, ymin, ymax))
            parte2 = area;
    }
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");