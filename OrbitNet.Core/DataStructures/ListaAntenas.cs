using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class NodoAntena
{
    public Antena Datos { get; set; }
    public NodoAntena? Siguiente { get; set; }

    public NodoAntena(Antena datos)
    {
        Datos = datos;
        Siguiente = null;
    }
}

public class ListaAntenas
{
    public NodoAntena? Primero { get; private set; }
    public int Cuenta { get; private set; }

    public ListaAntenas()
    {
        Primero = null;
        Cuenta = 0;
    }

    public void InsertarAlFinal(Antena antena)
    {
        NodoAntena nuevo = new NodoAntena(antena);
        if (Primero == null)
        {
            Primero = nuevo;
        }
        else
        {
            NodoAntena actual = Primero;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
        Cuenta++;
    }
}

