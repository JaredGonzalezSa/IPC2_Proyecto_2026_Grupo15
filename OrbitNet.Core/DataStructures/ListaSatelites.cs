using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class NodoSatelite
{
    public Satelite Datos { get; set; }
    public NodoSatelite? Siguiente { get; set; }

    public NodoSatelite(Satelite datos)
    {
        Datos = datos;
        Siguiente = null;
    }
}

public class ListaSatelites
{
    public NodoSatelite? Primero { get; private set; }
    public int Cuenta { get; private set; }

    public ListaSatelites()
    {
        Primero = null;
        Cuenta = 0;
    }

    public void InsertarAlFinal(Satelite satelite)
    {
        NodoSatelite nuevo = new NodoSatelite(satelite);
        if (Primero == null)
        {
            Primero = nuevo;
        }
        else
        {
            NodoSatelite actual = Primero;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
        }
        Cuenta++;
    }
}

