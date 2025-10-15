using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Crear la lista de enteros del 1 al 10
        List<int> numeros = Enumerable.Range(1, 10).ToList();

        // Filtrar los números pares usando una expresión lambda
        List<int> pares = numeros.Where(n => n % 2 == 0).ToList();

        // Mostrar el resultado
        Console.WriteLine("Números pares:");
        foreach (int par in pares)
        {
            Console.WriteLine(par);
        }
    }
}