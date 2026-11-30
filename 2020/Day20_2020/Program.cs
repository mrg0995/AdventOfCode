var blocks = File.ReadAllText("Day20_2020.txt").Replace("\r\n", "\n").Trim().Split("\n\n");

static string[] RotateCw(string[] g)
{
    int n = g.Length;
    var res = new string[n];
    for (int c = 0; c < n; c++)
    {
        var chars = new char[n];
        for (int r = 0; r < n; r++) chars[r] = g[n - 1 - r][c];
        res[c] = new string(chars);
    }
    return res;
}

static string[] FlipH(string[] g) => g.Select(r => new string(r.Reverse().ToArray())).ToArray();

static List<string[]> Orientations(string[] g)
{
    var list = new List<string[]>();
    var cur = g;
    for (int i = 0; i < 4; i++)
    {
        list.Add(cur);
        list.Add(FlipH(cur));
        cur = RotateCw(cur);
    }
    return list;
}

var tiles = new Dictionary<long, string[]>();
foreach (var b in blocks)
{
    var lines = b.Split('\n', StringSplitOptions.RemoveEmptyEntries);
    long id = long.Parse(lines[0].Split(' ')[1].TrimEnd(':'));
    tiles[id] = lines.Skip(1).ToArray();
}

var allOris = tiles.ToDictionary(kv => kv.Key, kv => Orientations(kv.Value));
int n = (int)Math.Round(Math.Sqrt(tiles.Count));

static string Top(string[] g) => g[0];
static string Bot(string[] g) => g[^1];
static string Left(string[] g) => new string(g.Select(r => r[0]).ToArray());
static string Right(string[] g) => new string(g.Select(r => r[^1]).ToArray());

var placedIds = new long[n, n];
var placedGrids = new string[n, n][];
var used = new HashSet<long>();

bool Backtrack(int idx)
{
    if (idx == n * n) return true;
    int r = idx / n, c = idx % n;
    foreach (var (id, oris) in allOris)
    {
        if (!used.Add(id)) continue;
        foreach (var g in oris)
        {
            if (r > 0 && Top(g) != Bot(placedGrids[r - 1, c])) continue;
            if (c > 0 && Left(g) != Right(placedGrids[r, c - 1])) continue;
            placedIds[r, c] = id;
            placedGrids[r, c] = g;
            if (Backtrack(idx + 1)) return true;
        }
        used.Remove(id);
    }
    return false;
}

Backtrack(0);
long p1 = placedIds[0, 0] * placedIds[0, n - 1] * placedIds[n - 1, 0] * placedIds[n - 1, n - 1];

int innerSize = placedGrids[0, 0].Length - 2;
var fullImg = new string[n * innerSize];
for (int r = 0; r < n; r++)
{
    for (int ir = 1; ir <= innerSize; ir++)
    {
        var sb = new System.Text.StringBuilder();
        for (int c = 0; c < n; c++) sb.Append(placedGrids[r, c][ir][1..^1]);
        fullImg[r * innerSize + (ir - 1)] = sb.ToString();
    }
}

string[] monster =
[
    "                  # ",
    "#    ##    ##    ###",
    " #  #  #  #  #  #   "
];
var mCoords = new List<(int dr, int dc)>();
for (int r = 0; r < monster.Length; r++)
    for (int c = 0; c < monster[r].Length; c++)
        if (monster[r][c] == '#') mCoords.Add((r, c));

int p2 = 0;
foreach (var img in Orientations(fullImg))
{
    int h = img.Length, w = img[0].Length;
    var found = new HashSet<(int, int)>();
    for (int r = 0; r <= h - monster.Length; r++)
    {
        for (int c = 0; c <= w - monster[0].Length; c++)
        {
            if (mCoords.All(d => img[r + d.dr][c + d.dc] == '#'))
                foreach (var d in mCoords) found.Add((r + d.dr, c + d.dc));
        }
    }
    if (found.Count > 0)
    {
        int totalHash = img.Sum(row => row.Count(ch => ch == '#'));
        p2 = totalHash - found.Count;
        break;
    }
}

Console.WriteLine($"Parte 1: {p1}");
Console.WriteLine($"Parte 2: {p2}");