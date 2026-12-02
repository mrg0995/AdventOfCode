using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

var blueprints = new List<Blueprint>();
foreach (var line in File.ReadAllLines("Day19_2022.txt"))
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    var n = Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToArray();
    blueprints.Add(new Blueprint(n[0], n[1], n[2], n[3], n[4], n[5], n[6]));
}

static int MaxGeodes(Blueprint bp, int minutes)
{
    int maxOre = Math.Max(Math.Max(bp.OreOre, bp.ClayOre), Math.Max(bp.ObsOre, bp.GeoOre));
    int best = 0;
    var visited = new Dictionary<(int T, int Ore, int Clay, int Obs, int ROre, int RClay, int RObs, int RGeo), int>();

    void Dfs(int t, int ore, int clay, int obs, int geodes, int rOre, int rClay, int rObs, int rGeo)
    {
        if (t == 0)
        {
            if (geodes > best) best = geodes;
            return;
        }

        int optimistic = geodes + rGeo * t + (t * (t - 1)) / 2;
        if (optimistic <= best) return;

        int cOre = rOre < maxOre ? Math.Min(ore, t * maxOre - rOre * (t - 1)) : ore;
        int cClay = rClay < bp.ObsClay ? Math.Min(clay, t * bp.ObsClay - rClay * (t - 1)) : clay;
        int cObs = rObs < bp.GeoObs ? Math.Min(obs, t * bp.GeoObs - rObs * (t - 1)) : obs;

        var key = (t, cOre, cClay, cObs, rOre, rClay, rObs, rGeo);
        if (visited.TryGetValue(key, out int prev) && prev >= geodes) return;
        visited[key] = geodes;

        if (ore >= bp.GeoOre && obs >= bp.GeoObs)
        {
            Dfs(t - 1, ore + rOre - bp.GeoOre, clay + rClay, obs + rObs - bp.GeoObs, geodes + rGeo, rOre, rClay, rObs, rGeo + 1);
            return;
        }

        if (ore >= bp.ObsOre && clay >= bp.ObsClay && rObs < bp.GeoObs)
            Dfs(t - 1, ore + rOre - bp.ObsOre, clay + rClay - bp.ObsClay, obs + rObs, geodes + rGeo, rOre, rClay, rObs + 1, rGeo);

        if (ore >= bp.ClayOre && rClay < bp.ObsClay)
            Dfs(t - 1, ore + rOre - bp.ClayOre, clay + rClay, obs + rObs, geodes + rGeo, rOre, rClay + 1, rObs, rGeo);

        if (ore >= bp.OreOre && rOre < maxOre)
            Dfs(t - 1, ore + rOre - bp.OreOre, clay + rClay, obs + rObs, geodes + rGeo, rOre + 1, rClay, rObs, rGeo);

        Dfs(t - 1, ore + rOre, clay + rClay, obs + rObs, geodes + rGeo, rOre, rClay, rObs, rGeo);
    }

    Dfs(minutes, 0, 0, 0, 0, 1, 0, 0, 0);
    return best;
}

int part1 = blueprints.Sum(bp => bp.Id * MaxGeodes(bp, 24));
long part2 = 1;
foreach (var bp in blueprints.Take(3))
    part2 *= MaxGeodes(bp, 32);

Console.WriteLine($"Part 1: {part1} | Part 2: {part2}");

readonly record struct Blueprint(int Id, int OreOre, int ClayOre, int ObsOre, int ObsClay, int GeoOre, int GeoObs);