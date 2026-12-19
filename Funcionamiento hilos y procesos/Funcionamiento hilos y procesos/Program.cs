using System;
using System.Threading;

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