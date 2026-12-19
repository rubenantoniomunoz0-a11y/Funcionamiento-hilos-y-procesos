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