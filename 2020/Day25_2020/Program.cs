using System.Numerics;

var lines = File.ReadAllLines("Day25_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).Select(long.Parse).ToArray();
long cardPub = lines[0], doorPub = lines[1];
const long Mod = 20201227;

static int FindLoopSize(long target, long subject = 7)
{
    long val = 1;
    int loops = 0;
    while (val != target)
    {
        val = (val * subject) % Mod;
        loops++;
    }
    return loops;
}

int cardLoops = FindLoopSize(cardPub);
long encryptionKey = (long)BigInteger.ModPow(doorPub, cardLoops, Mod);

Console.WriteLine($"Clave de cifrado: {encryptionKey}");