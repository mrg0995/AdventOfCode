var exprs = File.ReadAllLines("Day18_2020.txt").Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();

static long EvalFlat(List<string> tokens, bool plusFirst)
{
    var list = new List<string>(tokens);
    if (plusFirst)
    {
        for (int i = 1; i < list.Count - 1; i++)
        {
            if (list[i] == "+")
            {
                long sum = long.Parse(list[i - 1]) + long.Parse(list[i + 1]);
                list[i - 1] = sum.ToString();
                list.RemoveAt(i);
                list.RemoveAt(i);
                i--;
            }
        }
    }
    long acc = long.Parse(list[0]);
    for (int i = 1; i < list.Count; i += 2)
    {
        long rhs = long.Parse(list[i + 1]);
        acc = list[i] == "+" ? acc + rhs : acc * rhs;
    }
    return acc;
}

static long EvalExpr(string expr, bool plusFirst)
{
    var spaced = expr.Replace("(", " ( ").Replace(")", " ) ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var stack = new Stack<List<string>>();
    stack.Push([]);

    foreach (var tok in spaced)
    {
        if (tok == "(") stack.Push([]);
        else if (tok == ")")
        {
            long val = EvalFlat(stack.Pop(), plusFirst);
            stack.Peek().Add(val.ToString());
        }
        else stack.Peek().Add(tok);
    }
    return EvalFlat(stack.Pop(), plusFirst);
}

Console.WriteLine($"Parte 1: {exprs.Sum(e => EvalExpr(e, false))}");
Console.WriteLine($"Parte 2: {exprs.Sum(e => EvalExpr(e, true))}");