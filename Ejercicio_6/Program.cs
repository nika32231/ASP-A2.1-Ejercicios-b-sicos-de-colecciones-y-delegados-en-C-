using System;

class Program
{
    // Declarar el delegado que recibe dos enteros y devuelve un entero
    delegate int Operacion(int a, int b);

    // Método que suma dos números
    static int Sumar(int x, int y)
    {
        return x + y;
    }

    static void Main()
    {
        // Asignar el método al delegado
        Operacion miOperacion = Sumar;

        // Usar el delegado para sumar 3 y 4
        int resultado = miOperacion(3, 4);

        // Mostrar el resultado
        Console.WriteLine("La suma de 3 y 4 es: " + resultado);
    }
}