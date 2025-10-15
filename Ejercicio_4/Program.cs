using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear el diccionario de países y capitales
        Dictionary<string, string> paisesCapitales = new Dictionary<string, string>();

        // Añadir al menos tres pares país-capital
        paisesCapitales.Add("España", "Madrid");
        paisesCapitales.Add("Francia", "París");
        paisesCapitales.Add("Italia", "Roma");

        // Mostrar todas las capitales
        foreach (var capital in paisesCapitales.Values)
        {
            Console.WriteLine(capital);
        }
    }
}