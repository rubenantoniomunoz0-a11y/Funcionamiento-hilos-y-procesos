using System;
using System.Threading;

class Contador
{
    public int Valor;
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static void Main()
    {
        Contador c = new Contador();
        Thread[] t = new Thread[HILOS];

        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c.Incrementar();
            });
            t[i].Start();
        }

        foreach (Thread h in t)
            h.Join();

        Console.WriteLine($"Esperado: {HILOS * VUELTAS}  Obtenido: {c.Valor}");
    }
}