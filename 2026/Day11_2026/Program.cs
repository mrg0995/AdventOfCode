using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    readonly record struct Instruccion(bool EsSuma, long X, char CondOp, long Y);
    readonly record struct Intervalo(long Low, long High);

    static void Main()
    {
        string rutaTxt = "Day11_2026.txt";

        try
        {
            var instrucciones = CargarInstrucciones(rutaTxt);

            long parte1 = ResolverParte1(instrucciones, 2026);
            long parte2 = ResolverParte2(instrucciones, 2026);

            Console.WriteLine($"Parte 1 - ID de ubicación: {parte1}");
            Console.WriteLine($"Parte 2 - Total de IDs válidos: {parte2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static List<Instruccion> CargarInstrucciones(string rutaArchivo)
    {
        var patron = new Regex(@"^acc = (acc \+ -?\d+|-?\d+ - acc)(?: if acc ([<>]) (-?\d+))?$", RegexOptions.Compiled);
        var lista = new List<Instruccion>();

        foreach (string lineaCruda in File.ReadLines(rutaArchivo))
        {
            string linea = lineaCruda.Trim();
            if (string.IsNullOrEmpty(linea)) continue;

            Match m = patron.Match(linea);
            if (!m.Success)
                throw new FormatException($"Instrucción no reconocida: {linea}");

            string op = m.Groups[1].Value;
            char condOp = m.Groups[2].Success ? m.Groups[2].Value[0] : '\0';
            long y = m.Groups[3].Success ? long.Parse(m.Groups[3].Value) : 0;

            if (op.StartsWith("acc + "))
                lista.Add(new Instruccion(true, long.Parse(op.AsSpan(6)), condOp, y));
            else
                lista.Add(new Instruccion(false, long.Parse(op.AsSpan(0, op.IndexOf(' '))), condOp, y));
        }

        return lista;
    }

    static long ResolverParte1(List<Instruccion> instrucciones, long accInicial)
    {
        long acc = accInicial;
        foreach (var inst in instrucciones)
        {
            if (inst.CondOp == '<' && !(acc < inst.Y)) continue;
            if (inst.CondOp == '>' && !(acc > inst.Y)) continue;

            acc = inst.EsSuma ? (acc + inst.X) : (inst.X - acc);
        }
        return acc;
    }

    static long ResolverParte2(List<Instruccion> instrucciones, long accObjetivo)
    {
        const long INF = 1_000_000_000_000_000L;
        var intervalos = new List<Intervalo> { new(accObjetivo, accObjetivo) };

        for (int i = instrucciones.Count - 1; i >= 0; i--)
        {
            var inst = instrucciones[i];
            var siguientes = new List<Intervalo>(intervalos.Count * 2);

            foreach (var iv in intervalos)
            {
                long prevLow = inst.EsSuma ? iv.Low - inst.X : inst.X - iv.High;
                long prevHigh = inst.EsSuma ? iv.High - inst.X : inst.X - iv.Low;

                if (inst.CondOp == '\0')
                {
                    siguientes.Add(new Intervalo(prevLow, prevHigh));
                }
                else if (inst.CondOp == '<')
                {
                    long lo = Math.Max(prevLow, -INF), hi = Math.Min(prevHigh, inst.Y - 1);
                    if (lo <= hi) siguientes.Add(new Intervalo(lo, hi));
                }
                else if (inst.CondOp == '>')
                {
                    long lo = Math.Max(prevLow, inst.Y + 1), hi = Math.Min(prevHigh, INF);
                    if (lo <= hi) siguientes.Add(new Intervalo(lo, hi));
                }

                if (inst.CondOp == '<')
                {
                    long lo = Math.Max(iv.Low, inst.Y), hi = Math.Min(iv.High, INF);
                    if (lo <= hi) siguientes.Add(new Intervalo(lo, hi));
                }
                else if (inst.CondOp == '>')
                {
                    long lo = Math.Max(iv.Low, -INF), hi = Math.Min(iv.High, inst.Y);
                    if (lo <= hi) siguientes.Add(new Intervalo(lo, hi));
                }
            }

            if (siguientes.Count == 0) return 0;

            siguientes.Sort((a, b) => a.Low != b.Low ? a.Low.CompareTo(b.Low) : a.High.CompareTo(b.High));

            var fusionados = new List<Intervalo>(siguientes.Count) { siguientes[0] };
            for (int j = 1; j < siguientes.Count; j++)
            {
                var last = fusionados[^1];
                var cur = siguientes[j];
                if (cur.Low <= last.High + 1)
                    fusionados[^1] = new Intervalo(last.Low, Math.Max(last.High, cur.High));
                else
                    fusionados.Add(cur);
            }

            intervalos = fusionados;
        }

        long total = 0;
        foreach (var iv in intervalos)
            total += iv.High - iv.Low + 1;

        return total;
    }
}