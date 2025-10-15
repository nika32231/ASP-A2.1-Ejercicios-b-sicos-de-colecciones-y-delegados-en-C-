using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear el conjunto de números enteros
        HashSet<int> numeros = new HashSet<int>();

        // Añadir los números 1, 2, 2, 3, 4, 4, 5
        numeros.Add(1);
        numeros.Add(2);
        numeros.Add(2); // Duplicado, no se añadirá
        numeros.Add(3);
        numeros.Add(4);
        numeros.Add(4); // Duplicado, no se añadirá
        numeros.Add(5);

        // Mostrar todos los elementos del conjunto
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }
    }
}