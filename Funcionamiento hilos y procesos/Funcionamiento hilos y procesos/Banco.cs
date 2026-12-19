using System.Threading;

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