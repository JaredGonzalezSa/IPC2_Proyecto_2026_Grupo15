namespace OrbitNet.Core;

public class MatrizDispersa
{
    public ListaCabeceras Filas { get; set; }
    public ListaCabeceras Columnas { get; set; }

    public MatrizDispersa()
    {
        Filas = new ListaCabeceras();
        Columnas = new ListaCabeceras();
    }

    public void Insertar(string id, double latitud, double longitud)
    {
        Cabecera fila = Filas.InsertarOrdenado(latitud);
        Cabecera columna = Columnas.InsertarOrdenado(longitud);

        NodoMatriz nuevoNodo = new NodoMatriz();
        nuevoNodo.IdElemento = id;
        nuevoNodo.Latitud = latitud;
        nuevoNodo.Longitud = longitud;

        InsertarEnFila(fila, nuevoNodo);
    }

    private void InsertarEnFila(Cabecera fila, NodoMatriz nuevoNodo)
    {
        if (fila.AccesoInterno == null)
        {
            fila.AccesoInterno = nuevoNodo;
            return;
        }

        NodoMatriz actual = fila.AccesoInterno;

        if (nuevoNodo.Longitud < actual.Longitud)
        {
            nuevoNodo.Derecha = actual;
            actual.Izquierda = nuevoNodo;
            fila.AccesoInterno = nuevoNodo;
            return;
        }

        while (actual.Derecha != null && actual.Derecha.Longitud < nuevoNodo.Longitud)
        {
            actual = actual.Derecha;
        }

        nuevoNodo.Derecha = actual.Derecha;
        nuevoNodo.Izquierda = actual;

        if (actual.Derecha != null)
        {
            actual.Derecha.Izquierda = nuevoNodo;
        }

        actual.Derecha = nuevoNodo;
    }
}
