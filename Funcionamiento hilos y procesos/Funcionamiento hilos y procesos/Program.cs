using System;
using System.Threading;

class Transaccion
{
    public int Origen { get; set; }
    public int Destino { get; set; }
    public int Cantidad { get; set; }

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }
}

class CuentaBancaria
{
    public int Saldo { get; private set; }

    public CuentaBancaria(int saldoInicial)
    {
        Saldo = saldoInicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}

class Banco
{
    public CuentaBancaria[] Cuentas { get; }
    public int Rechazadas { get; private set; }
    private readonly object cerrojo = new object();

    public Banco()
    {
        Cuentas = new CuentaBancaria[5];
        for (int i = 0; i < 5; i++)
            Cuentas[i] = new CuentaBancaria(1000);
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            if (Cuentas[t.Origen].Saldo >= t.Cantidad)
            {
                Cuentas[t.Origen].Reintegro(t.Cantidad);
                Cuentas[t.Destino].Ingreso(t.Cantidad);
            }
            else
            {
                Rechazadas++;
            }
        }
    }
}

class BufferTransacciones
{
    private readonly Transaccion[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public BufferTransacciones(int tam)
    {
        datos = new Transaccion[tam];
    }

    public void Almacenar(Transaccion t)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);
            datos[sigEnt] = t;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo);
        }
    }

    public Transaccion Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)
                Monitor.Wait(cerrojo);
            Transaccion t = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length;
            ocupados--;
            Monitor.PulseAll(cerrojo);
            return t;
        }
    }
}

class Program
{
    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(10);
        Random rnd = new Random();

        Thread lector = new Thread(() =>
        {
            for (int i = 0; i < 200; i++)
            {
                int origen = rnd.Next(0, 5);
                int destino;
                do
                {
                    destino = rnd.Next(0, 5);
                } while (destino == origen);

                int cantidad = rnd.Next(1, 601);
                buffer.Almacenar(new Transaccion(origen, destino, cantidad));
            }
            for (int i = 0; i < 3; i++)
                buffer.Almacenar(null);
        });

        Thread[] trabajadores = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            trabajadores[i] = new Thread(() =>
            {
                while (true)
                {
                    Transaccion t = buffer.Extraer();
                    if (t == null) break;
                    banco.Transferir(t);
                }
            });
        }

        lector.Start();
        foreach (Thread t in trabajadores) t.Start();
        lector.Join();
        foreach (Thread t in trabajadores) t.Join();

        int sumaSaldos = 0;
        for (int i = 0; i < 5; i++)
            sumaSaldos += banco.Cuentas[i].Saldo;

        Console.WriteLine($"Suma saldos: {sumaSaldos} (esperado 5000)");
        Console.WriteLine($"Aplicadas: {200 - banco.Rechazadas}  Rechazadas: {banco.Rechazadas}  Total: 200");
    }
}