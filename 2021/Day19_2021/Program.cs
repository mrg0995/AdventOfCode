using System.IO;

string raw = File.ReadAllText("Day19_2021.txt").Replace("\r\n", "\n").Trim();
string[] blocks = raw.Split("\n\n");

var scanners = new List<List<(int X, int Y, int Z)>>();
foreach (var block in blocks)
{
    var pts = new List<(int X, int Y, int Z)>();
    foreach (var line in block.Split('\n').Skip(1))
    {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var p = line.Trim().Split(',');
        pts.Add((int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2])));
    }
    scanners.Add(pts);
}

(int X, int Y, int Z) Orient((int X, int Y, int Z) p, int rot)
{
    int x = p.X, y = p.Y, z = p.Z;
    return rot switch
    {
        0 => (x, y, z),
        1 => (x, -z, y),
        2 => (x, -y, -z),
        3 => (x, z, -y),

        4 => (-x, -y, z),
        5 => (-x, -z, -y),
        6 => (-x, y, -z),
        7 => (-x, z, y),

        8 => (y, z, x),
        9 => (y, -x, z),
        10 => (y, -z, -x),
        11 => (y, x, -z),

        12 => (-y, -z, x),
        13 => (-y, x, z),
        14 => (-y, z, -x),
        15 => (-y, -x, -z),

        16 => (z, x, y),
        17 => (z, -y, x),
        18 => (z, -x, -y),
        19 => (z, y, -x),

        20 => (-z, -x, y),
        21 => (-z, y, x),
        22 => (-z, x, -y),
        23 => (-z, -y, -x),
        _ => throw new ArgumentOutOfRangeException(nameof(rot))
    };
}

var alignedBeacons = new HashSet<(int X, int Y, int Z)>(scanners[0]);
var scannerPos = new List<(int X, int Y, int Z)> { (0, 0, 0) };
var remaining = scanners.Skip(1).ToList();

while (remaining.Count > 0)
{
    int matchedIdx = -1;
    for (int i = 0; i < remaining.Count; i++)
    {
        bool found = false;
        for (int rot = 0; rot < 24; rot++)
        {
            var rotPts = remaining[i].Select(p => Orient(p, rot)).ToArray();
            var shifts = new Dictionary<(int X, int Y, int Z), int>();

            foreach (var a in alignedBeacons)
            {
                foreach (var b in rotPts)
                {
                    var d = (a.X - b.X, a.Y - b.Y, a.Z - b.Z);
                    int cnt = shifts.GetValueOrDefault(d) + 1;
                    shifts[d] = cnt;
                    if (cnt >= 12)
                    {
                        scannerPos.Add(d);
                        foreach (var pt in rotPts)
                            alignedBeacons.Add((pt.X + d.Item1, pt.Y + d.Item2, pt.Z + d.Item3));
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }
            if (found) break;
        }
        if (found)
        {
            matchedIdx = i;
            break;
        }
    }

    if (matchedIdx == -1) throw new InvalidOperationException("No matching scanner found.");
    remaining.RemoveAt(matchedIdx);
}

int maxManhattan = 0;
for (int i = 0; i < scannerPos.Count; i++)
{
    for (int j = i + 1; j < scannerPos.Count; j++)
    {
        int dist = Math.Abs(scannerPos[i].X - scannerPos[j].X)
                 + Math.Abs(scannerPos[i].Y - scannerPos[j].Y)
                 + Math.Abs(scannerPos[i].Z - scannerPos[j].Z);
        if (dist > maxManhattan) maxManhattan = dist;
    }
}

Console.WriteLine($"Day 19 - Part 1: {alignedBeacons.Count}");
Console.WriteLine($"Day 19 - Part 2: {maxManhattan}");
