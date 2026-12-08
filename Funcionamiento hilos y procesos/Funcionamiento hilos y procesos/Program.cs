using System;
using System.Threading;

class Ejercicio2
{
    static void Imprimir(bool esPar)
    {
        int inicio = esPar ? 0 : 1;
        int limite = esPar ? 1000 : 999;
        string nombre = Thread.CurrentThread.Name;

        for (int i = inicio; i <= limite; i += 2)
        {
            Console.WriteLine($"{nombre}: {i}");
        }
    }

    static void Main()
    {
        Thread hiloPares = new Thread(() => Imprimir(true));
        hiloPares.Name = "pares";

        Thread hiloImpares = new Thread(() => Imprimir(false));
        hiloImpares.Name = "impares";

        hiloPares.Start();
        hiloImpares.Start();

        hiloPares.Join();
        hiloImpares.Join();

        Console.WriteLine("Fin");
    }
}