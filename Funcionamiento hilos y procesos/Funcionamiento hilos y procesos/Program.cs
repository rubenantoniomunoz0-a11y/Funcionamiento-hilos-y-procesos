using System;
using System.Threading;

class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));

        Console.WriteLine(t.ThreadState); // (1)
        
        Console.WriteLine(t.IsAlive);   

        t.Start();
        Console.WriteLine(t.ThreadState); // (2)
        
        Thread.Sleep(100);
        Console.WriteLine(t.ThreadState); // (3)
        
        t.Join();
        Console.WriteLine(t.ThreadState); // (4)
        
        Console.WriteLine(t.IsAlive);     // (5)
    }
}