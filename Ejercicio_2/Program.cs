using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear la cola de cadenas
        Queue<string> nombres = new Queue<string>();

        // Añadir tres nombres
        nombres.Enqueue("Ana");
        nombres.Enqueue("Luis");
        nombres.Enqueue("Carlos");

        // Eliminar y mostrar cada nombre hasta que la cola esté vacía
        while (nombres.Count > 0)
        {
            string nombre = nombres.Dequeue();
            Console.WriteLine(nombre);
        }
    }
}