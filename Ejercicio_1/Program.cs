using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear la lista de enteros
        List<int> numeros = new List<int>();

        // Añadir los números del 1 al 5
        for (int i = 1; i <= 5; i++)
        {
            numeros.Add(i);
        }

        // Mostrar todos los elementos por consola
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }
    }
}