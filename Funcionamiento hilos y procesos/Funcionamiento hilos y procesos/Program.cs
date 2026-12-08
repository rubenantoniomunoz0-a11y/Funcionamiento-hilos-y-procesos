using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        Thread hiloAna = new Thread(a.Run);
        Thread hiloBeto = new Thread(b.Run);

        hiloAna.Start();
        hiloBeto.Start();

        hiloAna.Join();
        hiloBeto.Join();

        Console.WriteLine("Fin de Main");
    }
}