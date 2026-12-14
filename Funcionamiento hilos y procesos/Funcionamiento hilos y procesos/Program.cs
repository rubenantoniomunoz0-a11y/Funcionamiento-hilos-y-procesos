class Cuenta
{
    private int saldo;

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        saldo += cantidad;
    }

    public void Retirar(int cantidad)
    {
        saldo -= cantidad;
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
