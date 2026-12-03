using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

const string inputFile = "Day17_2024.txt";

string text = File.ReadAllText(inputFile);
int[] nums = Regex.Matches(text, @"\d+").Select(m => int.Parse(m.Value)).ToArray();

long initA = nums[0];
long initB = nums[1];
long initC = nums[2];
int[] program = nums.Skip(3).ToArray();

List<int> RunProgram(long regA, long regB, long regC, int[] prog)
{
    long a = regA, b = regB, c = regC;
    int ip = 0;
    var output = new List<int>();

    long Combo(int op) => op switch
    {
        <= 3 => op,
        4 => a,
        5 => b,
        6 => c,
        _ => throw new InvalidOperationException($"Invalid combo {op}")
    };

    while (ip < prog.Length - 1)
    {
        int opcode = prog[ip];
        int operand = prog[ip + 1];

        switch (opcode)
        {
            case 0: // adv
                a >>= (int)Combo(operand);
                ip += 2;
                break;
            case 1: // bxl
                b ^= operand;
                ip += 2;
                break;
            case 2: // bst
                b = Combo(operand) % 8;
                ip += 2;
                break;
            case 3: // jnz
                if (a != 0) ip = operand;
                else ip += 2;
                break;
            case 4: // bxc
                b ^= c;
                ip += 2;
                break;
            case 5: // out
                output.Add((int)(Combo(operand) % 8));
                ip += 2;
                break;
            case 6: // bdv
                b = a >> (int)Combo(operand);
                ip += 2;
                break;
            case 7: // cdv
                c = a >> (int)Combo(operand);
                ip += 2;
                break;
        }
    }

    return output;
}

string part1 = string.Join(",", RunProgram(initA, initB, initC, program));

long? FindQuineA(int idx, long curA)
{
    if (idx < 0) return curA;
    int[] suffix = program.Skip(idx).ToArray();

    for (int low3 = 0; low3 < 8; low3++)
    {
        long candA = (curA << 3) | (uint)low3;
        if (RunProgram(candA, initB, initC, program).SequenceEqual(suffix))
        {
            long? res = FindQuineA(idx - 1, candA);
            if (res.HasValue) return res.Value;
        }
    }
    return null;
}

long? part2 = FindQuineA(program.Length - 1, 0);

Console.WriteLine($"Part 1: {part1}");
Console.WriteLine($"Part 2: {part2}");