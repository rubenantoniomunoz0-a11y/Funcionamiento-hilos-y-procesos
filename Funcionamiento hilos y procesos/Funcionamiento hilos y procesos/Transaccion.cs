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