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
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo -= cantidad;
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(10000);
        Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
        Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });

        ing.Start();
        ret.Start();
        ing.Join();
        ret.Join();

        Console.WriteLine($"Saldo final: {c.Saldo} (esperado 10000)");
    }
}