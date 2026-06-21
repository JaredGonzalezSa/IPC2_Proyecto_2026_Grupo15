using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class Cabecera
{
    public double Valor { get; set; }
    public Cabecera? Siguiente { get; set; }
    public Cabecera? Anterior { get; set; }
    // Este puntero enlazará la cabecera con los nodos internos en el ticket B2.
    public NodoMatriz? AccesoInterno { get; set; }

    public Cabecera(double valor)
    {
        Valor = valor;
    }
}

