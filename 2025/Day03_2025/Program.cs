using System;
using System.IO;
using System.Text;

var lineas = File.ReadAllLines("Day03_2025");

long MaxSubsecuencia(string digitos, int k)
{
    int n = digitos.Length;
    int inicio = 0;
    var sb = new StringBuilder(k);

    for (int restantes = k; restantes >= 1; restantes--)
    {
        int finBusqueda = n - restantes;
        char mejorDigito = '0';
        int mejorIdx = inicio;

        for (int idx = inicio; idx <= finBusqueda; idx++)
        {
            if (digitos[idx] > mejorDigito)
            {
                mejorDigito = digitos[idx];
                mejorIdx = idx;
                if (mejorDigito == '9') break;
            }
        }

        sb.Append(mejorDigito);
        inicio = mejorIdx + 1;
    }

    return long.Parse(sb.ToString());
}

long parte1 = 0;
long parte2 = 0;

foreach (var raw in lineas)
{
    var b = raw.Trim();
    if (string.IsNullOrEmpty(b)) continue;
    parte1 += MaxSubsecuencia(b, 2);
    parte2 += MaxSubsecuencia(b, 12);
}

Console.WriteLine($"Parte 1: {parte1}");
Console.WriteLine($"Parte 2: {parte2}");