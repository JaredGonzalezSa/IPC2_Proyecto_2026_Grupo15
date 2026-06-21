using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class ListaCabeceras
{
    public Cabecera? Primero { get; private set; }

    public Cabecera InsertarOrdenado(double valor)
    {
        Cabecera nuevaCabecera = new Cabecera(valor);

        if (Primero == null)
        {
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        if (valor == Primero.Valor)
        {
            return Primero;
        }

        if (valor < Primero.Valor)
        {
            nuevaCabecera.Siguiente = Primero;
            Primero.Anterior = nuevaCabecera;
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        Cabecera actual = Primero;

        while (actual.Siguiente != null && actual.Siguiente.Valor < valor)
        {
            actual = actual.Siguiente;
        }

        if (actual.Siguiente != null && actual.Siguiente.Valor == valor)
        {
            return actual.Siguiente;
        }

        // Inserta entre dos nodos o al final, conservando el orden ascendente.
        nuevaCabecera.Siguiente = actual.Siguiente;
        nuevaCabecera.Anterior = actual;

        if (actual.Siguiente != null)
        {
            actual.Siguiente.Anterior = nuevaCabecera;
        }

        actual.Siguiente = nuevaCabecera;

        return nuevaCabecera;
    }
}

