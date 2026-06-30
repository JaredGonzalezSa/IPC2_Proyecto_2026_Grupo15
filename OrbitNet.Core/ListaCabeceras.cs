namespace OrbitNet.Core;

/// <summary>
/// Lista enlazada doblemente enlazada de cabeceras, ordenada ascendentemente por Index.
/// Cada cabecera representa una fila o columna en la Matriz Dispersa.
/// No utiliza System.Collections.Generic.
/// </summary>
public class ListaCabeceras
{
    public Cabecera? Primero { get; private set; }

    /// <summary>
    /// Inserta una cabecera en orden ascendente por índice entero.
    /// Si ya existe una cabecera con el mismo índice, retorna la existente (sin duplicar).
    /// </summary>
    public Cabecera InsertarOrdenado(int index)
    {
        Cabecera nuevaCabecera = new Cabecera(index);

        if (Primero == null)
        {
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        // Duplicado: retornar la existente
        if (index == Primero.Index)
        {
            return Primero;
        }

        // Insertar al inicio si es menor
        if (index < Primero.Index)
        {
            nuevaCabecera.Siguiente = Primero;
            Primero.Anterior = nuevaCabecera;
            Primero = nuevaCabecera;
            return nuevaCabecera;
        }

        Cabecera actual = Primero;

        while (actual.Siguiente != null && actual.Siguiente.Index < index)
        {
            actual = actual.Siguiente;
        }

        // Duplicado encontrado en medio de la lista
        if (actual.Siguiente != null && actual.Siguiente.Index == index)
        {
            return actual.Siguiente;
        }

        // Insertar entre dos nodos o al final, conservando el orden ascendente
        nuevaCabecera.Siguiente = actual.Siguiente;
        nuevaCabecera.Anterior = actual;

        if (actual.Siguiente != null)
        {
            actual.Siguiente.Anterior = nuevaCabecera;
        }

        actual.Siguiente = nuevaCabecera;

        return nuevaCabecera;
    }

    /// <summary>
    /// Busca una cabecera por su índice. Retorna null si no existe.
    /// </summary>
    public Cabecera? Buscar(int index)
    {
        Cabecera? actual = Primero;
        while (actual != null)
        {
            if (actual.Index == index) return actual;
            actual = actual.Siguiente;
        }
        return null;
    }

    /// <summary>
    /// Elimina una cabecera de la lista (reconecta enlaces dobles).
    /// </summary>
    public void Eliminar(Cabecera cabecera)
    {
        if (cabecera == Primero)
        {
            Primero = cabecera.Siguiente;
            if (Primero != null) Primero.Anterior = null;
            return;
        }

        if (cabecera.Anterior != null)
        {
            cabecera.Anterior.Siguiente = cabecera.Siguiente;
        }
        if (cabecera.Siguiente != null)
        {
            cabecera.Siguiente.Anterior = cabecera.Anterior;
        }
    }
}
