using System;
using System.Collections.Generic;
using System.IO;

const string inputFile = "Day09_2024.txt";

string diskMap = File.ReadAllText(inputFile).Trim();

var blocks = new List<int>();
int fileId = 0;
for (int i = 0; i < diskMap.Length; i++)
{
    int len = diskMap[i] - '0';
    if (i % 2 == 0)
    {
        for (int k = 0; k < len; k++) blocks.Add(fileId);
        fileId++;
    }
    else
    {
        for (int k = 0; k < len; k++) blocks.Add(-1);
    }
}

int l = 0, r = blocks.Count - 1;
while (l < r)
{
    while (l < r && blocks[l] != -1) l++;
    while (l < r && blocks[r] == -1) r--;
    if (l < r)
    {
        blocks[l] = blocks[r];
        blocks[r] = -1;
        l++;
        r--;
    }
}

long part1 = 0;
for (int i = 0; i < blocks.Count; i++)
{
    if (blocks[i] != -1) part1 += (long)i * blocks[i];
}

var files = new List<(int Pos, int Len, int Id)>();
var gaps = new List<(int Pos, int Len)>();
int pos = 0;
int fid = 0;

for (int i = 0; i < diskMap.Length; i++)
{
    int len = diskMap[i] - '0';
    if (i % 2 == 0)
    {
        files.Add((pos, len, fid));
        fid++;
    }
    else if (len > 0)
    {
        gaps.Add((pos, len));
    }
    pos += len;
}

for (int fi = files.Count - 1; fi >= 0; fi--)
{
    var file = files[fi];
    for (int gi = 0; gi < gaps.Count; gi++)
    {
        var gap = gaps[gi];
        if (gap.Pos >= file.Pos) break;
        if (gap.Len >= file.Len)
        {
            files[fi] = (gap.Pos, file.Len, file.Id);
            gaps[gi] = (gap.Pos + file.Len, gap.Len - file.Len);
            break;
        }
    }
}

long part2 = 0;
foreach (var file in files)
{
    for (int p = file.Pos; p < file.Pos + file.Len; p++)
    {
        part2 += (long)p * file.Id;
    }
}

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");