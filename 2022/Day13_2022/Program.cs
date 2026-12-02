using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

static int CompareElements(JsonElement left, JsonElement right)
{
    bool lNum = left.ValueKind == JsonValueKind.Number;
    bool rNum = right.ValueKind == JsonValueKind.Number;

    if (lNum && rNum)
    {
        int a = left.GetInt32();
        int b = right.GetInt32();
        return a.CompareTo(b);
    }

    if (lNum)
    {
        using var wrapped = JsonDocument.Parse($"[{left.GetRawText()}]");
        return CompareElements(wrapped.RootElement[0], right);
    }

    if (rNum)
    {
        using var wrapped = JsonDocument.Parse($"[{right.GetRawText()}]");
        return CompareElements(left, wrapped.RootElement[0]);
    }

    int lenL = left.GetArrayLength();
    int lenR = right.GetArrayLength();
    int minLen = Math.Min(lenL, lenR);

    for (int i = 0; i < minLen; i++)
    {
        int cmp = CompareElements(left[i], right[i]);
        if (cmp != 0) return cmp;
    }

    return lenL.CompareTo(lenR);
}

var raw = File.ReadAllText("Day13_2022.txt").Replace("\r\n", "\n");
var blocks = raw.Trim().Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

int part1 = 0;
var allRawPackets = new List<string>();

for (int i = 0; i < blocks.Length; i++)
{
    var pair = blocks[i].Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    allRawPackets.Add(pair[0]);
    allRawPackets.Add(pair[1]);

    using var docL = JsonDocument.Parse(pair[0]);
    using var docR = JsonDocument.Parse(pair[1]);
    if (CompareElements(docL.RootElement, docR.RootElement) < 0)
        part1 += i + 1;
}

const string div1 = "[[2]]";
const string div2 = "[[6]]";
allRawPackets.Add(div1);
allRawPackets.Add(div2);

var docs = allRawPackets.Select(JsonDocument.Parse).ToList();
docs.Sort((a, b) => CompareElements(a.RootElement, b.RootElement));

int idx1 = 0, idx2 = 0;
for (int i = 0; i < docs.Count; i++)
{
    string txt = docs[i].RootElement.GetRawText();
    if (txt == div1) idx1 = i + 1;
    if (txt == div2) idx2 = i + 1;
}

foreach (var d in docs) d.Dispose();

Console.WriteLine($"Part 1: {part1} | Part 2: {idx1 * idx2}");