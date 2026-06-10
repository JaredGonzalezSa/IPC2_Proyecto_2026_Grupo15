namespace OrbitNet.Core;

public class Cabecera
{
    public double Valor { get; set; }
    public Cabecera? Siguiente { get; set; }
    public Cabecera? Anterior { get; set; }
    public NodoMatriz? AccesoInterno { get; set; }

    public Cabecera(double valor)
    {
        Valor = valor;
    }
}
