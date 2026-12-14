using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"Ingresado {cantidad}. Saldo actual: {saldo}");
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine($"No hay saldo suficiente ({saldo}) para retirar {cantidad}. Esperando...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"Retirado {cantidad}. Saldo actual: {saldo}");
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);

        Thread ret = new Thread(() => c.Retirar(50));
        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                c.Ingresar(10);
                Thread.Sleep(100);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine($"Saldo final: {c.Saldo} (esperado 0)");
    }
}