using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Text.RegularExpressions;

readonly struct Frac : IEquatable<Frac>
{
    public readonly BigInteger Num;
    public readonly BigInteger Den;

    public static readonly Frac Zero = new(0, 1);
    public static readonly Frac One = new(1, 1);

    public Frac(BigInteger num, BigInteger den)
    {
        if (den.IsZero)
        {
            throw new DivideByZeroException();
        }
        if (den.Sign < 0)
        {
            num = -num;
            den = -den;
        }
        if (num.IsZero)
        {
            Num = BigInteger.Zero;
            Den = BigInteger.One;
        }
        else
        {
            BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(num), den);
            Num = num / g;
            Den = den / g;
        }
    }

    public static Frac FromInt(long v) => new(v, 1);
    public bool IsZero => Num.IsZero;
    public bool IsInteger => Den.IsOne;

    public static Frac operator +(Frac a, Frac b) => new(a.Num * b.Den + b.Num * a.Den, a.Den * b.Den);
    public static Frac operator -(Frac a, Frac b) => new(a.Num * b.Den - b.Num * a.Den, a.Den * b.Den);
    public static Frac operator *(Frac a, Frac b) => new(a.Num * b.Num, a.Den * b.Den);
    public static Frac operator /(Frac a, Frac b) => new(a.Num * b.Den, a.Den * b.Num);

    public bool Equals(Frac other) => Num == other.Num && Den == other.Den;
    public override bool Equals(object? obj) => obj is Frac other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Num, Den);
    public static bool operator ==(Frac a, Frac b) => a.Equals(b);
    public static bool operator !=(Frac a, Frac b) => !a.Equals(b);
}

class Program
{
    record Equation(Dictionary<string, Frac> Coeffs, Frac RhsX, Frac RhsY);

    static void AddCoeff(Dictionary<string, Frac> dict, string key, Frac delta)
    {
        dict[key] = dict.TryGetValue(key, out var cur) ? cur + delta : delta;
    }

    static List<Equation> ParseEquations(string text)
    {
        var patAt = new Regex(@"^([A-Z]+) is at (-?\d+),(-?\d+)$");
        var patFrom = new Regex(@"^([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)$");
        var patBetween = new Regex(@"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$");

        var equations = new List<Equation>();

        foreach (string rawLine in text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
        {
            string line = rawLine.Trim();
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            Match m;
            if ((m = patAt.Match(line)).Success)
            {
                string name = m.Groups[1].Value;
                long x = long.Parse(m.Groups[2].Value);
                long y = long.Parse(m.Groups[3].Value);
                equations.Add(new Equation(
                    new Dictionary<string, Frac> { [name] = Frac.One },
                    Frac.FromInt(x),
                    Frac.FromInt(y)
                ));
            }
            else if ((m = patFrom.Match(line)).Success)
            {
                string name = m.Groups[1].Value;
                long dx = long.Parse(m.Groups[2].Value);
                long dy = long.Parse(m.Groups[3].Value);
                string baseLoc = m.Groups[4].Value;

                var c = new Dictionary<string, Frac>();
                AddCoeff(c, name, Frac.One);
                AddCoeff(c, baseLoc, -Frac.One);
                equations.Add(new Equation(c, Frac.FromInt(dx), Frac.FromInt(dy)));
            }
            else if ((m = patBetween.Match(line)).Success)
            {
                string name = m.Groups[1].Value;
                string a = m.Groups[2].Value;
                string b = m.Groups[3].Value;

                var c = new Dictionary<string, Frac>();
                AddCoeff(c, name, Frac.FromInt(2));
                AddCoeff(c, a, -Frac.One);
                AddCoeff(c, b, -Frac.One);
                equations.Add(new Equation(c, Frac.Zero, Frac.Zero));
            }
            else
            {
                throw new FormatException($"Instrucción no reconocida: {line}");
            }
        }

        return equations;
    }

    static Dictionary<string, (BigInteger x, BigInteger y)> SolveLinearSystem(List<Equation> equations)
    {
        var variables = new List<string>();
        var varIndex = new Dictionary<string, int>();

        foreach (var eq in equations)
        {
            foreach (var key in eq.Coeffs.Keys)
            {
                if (!varIndex.ContainsKey(key))
                {
                    varIndex[key] = variables.Count;
                    variables.Add(key);
                }
            }
        }

        int nVars = variables.Count;
        var rows = new List<Frac[]>();

        foreach (var eq in equations)
        {
            var row = new Frac[nVars + 2];
            for (int i = 0; i < row.Length; i++)
            {
                row[i] = Frac.Zero;
            }

            foreach (var kvp in eq.Coeffs)
            {
                row[varIndex[kvp.Key]] += kvp.Value;
            }
            row[nVars] = eq.RhsX;
            row[nVars + 1] = eq.RhsY;

            bool anyNonZero = false;
            for (int i = 0; i < row.Length; i++)
            {
                if (!row[i].IsZero)
                {
                    anyNonZero = true;
                    break;
                }
            }
            if (anyNonZero)
            {
                rows.Add(row);
            }
        }

        int pivotRow = 0;
        var pivots = new List<(int row, int col)>();

        for (int col = 0; col < nVars && pivotRow < rows.Count; col++)
        {
            int? sel = null;
            for (int r = pivotRow; r < rows.Count; r++)
            {
                if (!rows[r][col].IsZero)
                {
                    sel = r;
                    break;
                }
            }

            if (!sel.HasValue)
            {
                continue;
            }

            (rows[pivotRow], rows[sel.Value]) = (rows[sel.Value], rows[pivotRow]);
            Frac pivotVal = rows[pivotRow][col];
            for (int c = 0; c < nVars + 2; c++)
            {
                rows[pivotRow][c] = rows[pivotRow][c] / pivotVal;
            }

            for (int r = 0; r < rows.Count; r++)
            {
                if (r != pivotRow && !rows[r][col].IsZero)
                {
                    Frac factor = rows[r][col];
                    for (int c = 0; c < nVars + 2; c++)
                    {
                        rows[r][c] = rows[r][c] - factor * rows[pivotRow][c];
                    }
                }
            }

            pivots.Add((pivotRow, col));
            pivotRow++;
        }

        var solved = new Dictionary<string, (BigInteger x, BigInteger y)>();
        foreach (var (r, col) in pivots)
        {
            bool hasOther = false;
            for (int c = 0; c < nVars; c++)
            {
                if (c != col && !rows[r][c].IsZero)
                {
                    hasOther = true;
                    break;
                }
            }

            if (!hasOther)
            {
                Frac vx = rows[r][nVars];
                Frac vy = rows[r][nVars + 1];
                if (vx.IsInteger && vy.IsInteger)
                {
                    solved[variables[col]] = (vx.Num, vy.Num);
                }
            }
        }

        return solved;
    }

    static void Main()
    {
        string path = "Day07_2026.txt";
        string content = File.ReadAllText(path);
        var solved = SolveLinearSystem(ParseEquations(content));

        Console.WriteLine(solved.TryGetValue("SHOVEL", out var sh)
            ? $"Parte 1 (SHOVEL): {sh.x},{sh.y}"
            : "Parte 1 (SHOVEL): No resuelto");

        Console.WriteLine(solved.TryGetValue("X", out var xv)
            ? $"Parte 2 (X): {xv.x},{xv.y}"
            : "Parte 2 (X): No resuelto");
    }
}
