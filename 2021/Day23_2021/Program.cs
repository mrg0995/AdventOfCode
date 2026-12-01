using System.IO;

var lines = File.ReadAllLines("Day23_2021.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .ToArray();

char[] topRoom = [lines[2][3], lines[2][5], lines[2][7], lines[2][9]];
char[] botRoom = [lines[3][3], lines[3][5], lines[3][7], lines[3][9]];

int StepCost(char pod) => pod switch
{
    'A' => 1,
    'B' => 10,
    'C' => 100,
    'D' => 1000,
    _ => throw new ArgumentException($"Invalid pod: {pod}")
};

int TargetCol(char pod) => pod - 'A';
int[] roomHallPos = [2, 4, 6, 8];
int[] hallStops = [0, 1, 3, 5, 7, 9, 10];

string EncodeState(char[] hall, char[][] rooms)
{
    return $"{new string(hall)}|{string.Join("|", rooms.Select(r => new string(r)))}";
}

(char[] Hall, char[][] Rooms) DecodeState(string key, int depth)
{
    var parts = key.Split('|');
    var hall = parts[0].ToCharArray();
    var rooms = new char[4][];
    for (int i = 0; i < 4; i++)
        rooms[i] = parts[i + 1].ToCharArray();
    return (hall, rooms);
}

int SolveBurrow(char[][] initialRooms)
{
    int depth = initialRooms[0].Length;
    string goalKey = $"...........|{"ABCD"[0].ToString().Repeat(depth)}|{"ABCD"[1].ToString().Repeat(depth)}|{"ABCD"[2].ToString().Repeat(depth)}|{"ABCD"[3].ToString().Repeat(depth)}";
    string startKey = EncodeState("...........".ToCharArray(), initialRooms);

    var pq = new PriorityQueue<string, int>();
    var best = new Dictionary<string, int> { [startKey] = 0 };
    pq.Enqueue(startKey, 0);

    while (pq.Count > 0)
    {
        pq.TryDequeue(out string? key, out int cost);
        if (key is null) break;
        if (key == goalKey) return cost;
        if (best.TryGetValue(key, out int known) && cost > known) continue;

        var (hall, rooms) = DecodeState(key, depth);

        for (int h = 0; h < 11; h++)
        {
            char pod = hall[h];
            if (pod == '.') continue;
            int rIdx = TargetCol(pod);
            char[] rm = rooms[rIdx];
            if (rm.Any(ch => ch != '.' && ch != pod)) continue;

            int entry = roomHallPos[rIdx];
            int lo = h < entry ? h + 1 : entry;
            int hi = h < entry ? entry : h - 1;
            bool blocked = false;
            for (int k = lo; k <= hi; k++)
                if (hall[k] != '.') { blocked = true; break; }
            if (blocked) continue;

            int deepest = -1;
            for (int d = 0; d < depth; d++)
                if (rm[d] == '.') deepest = d;
            if (deepest == -1) continue;

            int dist = Math.Abs(h - entry) + (deepest + 1);
            int ncost = cost + dist * StepCost(pod);

            var nhall = (char[])hall.Clone();
            nhall[h] = '.';
            var nrooms = rooms.Select(r => (char[])r.Clone()).ToArray();
            nrooms[rIdx][deepest] = pod;

            string nkey = EncodeState(nhall, nrooms);
            if (!best.TryGetValue(nkey, out int prevBest) || ncost < prevBest)
            {
                best[nkey] = ncost;
                pq.Enqueue(nkey, ncost);
            }
        }

        for (int rIdx = 0; rIdx < 4; rIdx++)
        {
            char[] rm = rooms[rIdx];
            if (rm.All(ch => ch == '.' || TargetCol(ch) == rIdx)) continue;

            int topD = -1;
            for (int d = 0; d < depth; d++)
                if (rm[d] != '.') { topD = d; break; }
            if (topD == -1) continue;

            char pod = rm[topD];
            int entry = roomHallPos[rIdx];

            foreach (int stop in hallStops)
            {
                int lo = stop < entry ? stop : entry;
                int hi = stop < entry ? entry : stop;
                bool blocked = false;
                for (int k = lo; k <= hi; k++)
                    if (hall[k] != '.') { blocked = true; break; }
                if (blocked) continue;

                int dist = (topD + 1) + Math.Abs(stop - entry);
                int ncost = cost + dist * StepCost(pod);

                var nhall = (char[])hall.Clone();
                nhall[stop] = pod;
                var nrooms = rooms.Select(r => (char[])r.Clone()).ToArray();
                nrooms[rIdx][topD] = '.';

                string nkey = EncodeState(nhall, nrooms);
                if (!best.TryGetValue(nkey, out int prevBest) || ncost < prevBest)
                {
                    best[nkey] = ncost;
                    pq.Enqueue(nkey, ncost);
                }
            }
        }
    }

    return -1;
}

var roomsP1 = Enumerable.Range(0, 4).Select(i => new[] { topRoom[i], botRoom[i] }).ToArray();
char[] extra1 = ['D', 'C', 'B', 'A'];
char[] extra2 = ['D', 'B', 'A', 'C'];
var roomsP2 = Enumerable.Range(0, 4).Select(i => new[] { topRoom[i], extra1[i], extra2[i], botRoom[i] }).ToArray();

Console.WriteLine($"Day 23 - Part 1: {SolveBurrow(roomsP1)}");
Console.WriteLine($"Day 23 - Part 2: {SolveBurrow(roomsP2)}");

static class StringExt
{
    public static string Repeat(this string s, int count) => string.Concat(Enumerable.Repeat(s, count));
}