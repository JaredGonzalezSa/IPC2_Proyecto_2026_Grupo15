using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class NodoMatriz
{
    public string IdElemento { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }

    // Punteros ortogonales para conectar nodos dentro de la matriz.
    public NodoMatriz? Arriba { get; set; }
    public NodoMatriz? Abajo { get; set; }
    public NodoMatriz? Izquierda { get; set; }
    public NodoMatriz? Derecha { get; set; }

    public NodoMatriz()
    {
        IdElemento = string.Empty;
    }
}

