using System.IO;
using System.Text.RegularExpressions;

string text = File.ReadAllText("Day17_2021.txt").Trim();
var match = Regex.Match(text, @"x=(-?\d+)\.\.(-?\d+),\s*y=(-?\d+)\.\.(-?\d+)");
if (!match.Success) throw new FormatException($"Invalid input: {text}");

int xMin = int.Parse(match.Groups[1].Value);
int xMax = int.Parse(match.Groups[2].Value);
int yMin = int.Parse(match.Groups[3].Value);
int yMax = int.Parse(match.Groups[4].Value);

(bool Hit, int PeakY) SimulateHit(int vx, int vy)
{
    int x = 0, y = 0, peakY = 0;
    while (x <= xMax && y >= yMin)
    {
        x += vx;
        y += vy;
        if (y > peakY) peakY = y;
        if (x >= xMin && x <= xMax && y >= yMin && y <= yMax)
            return (true, peakY);

        if (vx > 0) vx--;
        else if (vx < 0) vx++;
        vy--;
    }
    return (false, peakY);
}

int bestY = 0;
int hits = 0;

int vxLo = xMin <= 0 ? 0 : 1;
int vxHi = Math.Max(Math.Abs(xMin), Math.Abs(xMax));
int vyLo = yMin;
int vyHi = Math.Max(Math.Abs(yMin), Math.Abs(yMax)) + 1;

for (int vx = vxLo; vx <= vxHi; vx++)
{
    for (int vy = vyLo; vy <= vyHi; vy++)
    {
        var res = SimulateHit(vx, vy);
        if (res.Hit)
        {
            hits++;
            if (res.PeakY > bestY) bestY = res.PeakY;
        }
    }
}

Console.WriteLine($"Day 17 - Part 1: {bestY}");
Console.WriteLine($"Day 17 - Part 2: {hits}");
