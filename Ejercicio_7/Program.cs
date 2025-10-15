using System;

class Alarma
{
    // Declarar el evento
    public event EventHandler AlarmaActivada;

    // Método para activar la alarma
    public void Activar()
    {
        Console.WriteLine("¡La alarma está sonando!");
        // Disparar el evento si hay suscriptores
        AlarmaActivada?.Invoke(this, EventArgs.Empty);
    }
}

class Program
{
    static void Main()
    {
        Alarma miAlarma = new Alarma();

        // Suscripción al evento
        miAlarma.AlarmaActivada += (sender, e) =>
        {
            Console.WriteLine("¡Atención! La alarma ha sido activada.");
        };

        // Activar la alarma
        miAlarma.Activar();
    }
}