using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear la pila de caracteres
        Stack<char> letras = new Stack<char>();

        // Añadir las letras 'A', 'B' y 'C'
        letras.Push('A');
        letras.Push('B');
        letras.Push('C');

        // Extraer y mostrar cada letra hasta que la pila esté vacía
        while (letras.Count > 0)
        {
            char letra = letras.Pop();
            Console.WriteLine(letra);
        }
    }
}