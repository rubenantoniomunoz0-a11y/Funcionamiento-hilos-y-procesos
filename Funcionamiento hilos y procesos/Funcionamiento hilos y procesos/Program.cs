using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
        {
            suma += datos[i];
        }
        Resultado = suma;
    }
}

class Ejercicio3
{
    static void Main()
    {
        int[] datos = new int[1000];
        for (int i = 0; i < datos.Length; i++)
        {
            datos[i] = i + 1;
        }

        int numHilos = 4;
        int tamTramo = 1000 / numHilos;

        Sumador[] sumadores = new Sumador[numHilos];
        Thread[] hilos = new Thread[numHilos];

        for (int i = 0; i < numHilos; i++)
        {
            int inicio = i * tamTramo;
            int final = inicio + tamTramo;
            
            sumadores[i] = new Sumador(datos, inicio, final);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        long total = 0;
        for (int i = 0; i < numHilos; i++)
        {
            hilos[i].Join();
            total += sumadores[i].Resultado;
        }

        Console.WriteLine($"Total: {total}");
    }
}