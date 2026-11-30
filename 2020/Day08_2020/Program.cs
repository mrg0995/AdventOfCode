var prog = File.ReadAllLines("Day08_2020.txt")
    .Where(l => !string.IsNullOrWhiteSpace(l))
    .Select(l => (op: l[..3], arg: int.Parse(l[4..])))
    .ToArray();

(bool terminated, int acc) Run((string op, int arg)[] code)
{
    int ip = 0, acc = 0;
    var visited = new HashSet<int>();
    while (ip >= 0 && ip < code.Length)
    {
        if (!visited.Add(ip)) return (false, acc);
        var (op, arg) = code[ip];
        if (op == "acc") { acc += arg; ip++; }
        else if (op == "jmp") { ip += arg; }
        else { ip++; }
    }
    return (ip == code.Length, acc);
}

Console.WriteLine($"Parte 1: {Run(prog).acc}");

for (int i = 0; i < prog.Length; i++)
{
    if (prog[i].op is "jmp" or "nop")
    {
        var orig = prog[i];
        prog[i] = (orig.op == "jmp" ? "nop" : "jmp", orig.arg);
        var (terminated, acc) = Run(prog);
        prog[i] = orig;
        if (terminated)
        {
            Console.WriteLine($"Parte 2: {acc}");
            break;
        }
    }
}