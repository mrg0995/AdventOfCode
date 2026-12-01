using System.IO;
using System.Text;

string hexStr = File.ReadAllText("Day16_2021.txt").Trim();
var sb = new StringBuilder(hexStr.Length * 4);
foreach (char ch in hexStr)
{
    int val = Convert.ToInt32(ch.ToString(), 16);
    sb.Append(Convert.ToString(val, 2).PadLeft(4, '0'));
}
string bits = sb.ToString();

int ReadBits(int pos, int len) => Convert.ToInt32(bits.Substring(pos, len), 2);

(long Value, long VerSum, int NextPos) ParsePacket(int pos)
{
    int version = ReadBits(pos, 3);
    int typeId = ReadBits(pos + 3, 3);
    pos += 6;
    long verSum = version;

    if (typeId == 4)
    {
        var numBits = new StringBuilder();
        while (true)
        {
            char flag = bits[pos];
            numBits.Append(bits, pos + 1, 4);
            pos += 5;
            if (flag == '0') break;
        }
        long literal = Convert.ToInt64(numBits.ToString(), 2);
        return (literal, verSum, pos);
    }

    char lengthType = bits[pos];
    pos += 1;
    var subValues = new List<long>();

    if (lengthType == '0')
    {
        int subLen = ReadBits(pos, 15);
        pos += 15;
        int endPos = pos + subLen;
        while (pos < endPos)
        {
            var res = ParsePacket(pos);
            verSum += res.VerSum;
            subValues.Add(res.Value);
            pos = res.NextPos;
        }
    }
    else
    {
        int numSubs = ReadBits(pos, 11);
        pos += 11;
        for (int i = 0; i < numSubs; i++)
        {
            var res = ParsePacket(pos);
            verSum += res.VerSum;
            subValues.Add(res.Value);
            pos = res.NextPos;
        }
    }

    long value = typeId switch
    {
        0 => subValues.Sum(),
        1 => subValues.Aggregate(1L, (acc, x) => acc * x),
        2 => subValues.Min(),
        3 => subValues.Max(),
        5 => subValues[0] > subValues[1] ? 1L : 0L,
        6 => subValues[0] < subValues[1] ? 1L : 0L,
        7 => subValues[0] == subValues[1] ? 1L : 0L,
        _ => throw new InvalidOperationException($"Unknown typeId {typeId}")
    };

    return (value, verSum, pos);
}

var root = ParsePacket(0);

Console.WriteLine($"Day 16 - Part 1: {root.VerSum}");
Console.WriteLine($"Day 16 - Part 2: {root.Value}");