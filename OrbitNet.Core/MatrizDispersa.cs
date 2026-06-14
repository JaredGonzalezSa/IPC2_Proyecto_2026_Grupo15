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
        InsertarEnColumna(columna, nuevoNodo);
    }

    public NodoMatriz[] ObtenerNodos()
    {
        int cantidad = ContarNodos();
        NodoMatriz[] nodos = new NodoMatriz[cantidad];
        int indice = 0;

        Cabecera? filaActual = Filas.Primero;
        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;
            while (nodoActual != null)
            {
                nodos[indice] = nodoActual;
                indice++;
                nodoActual = nodoActual.Derecha;
            }

            filaActual = filaActual.Siguiente;
        }

        return nodos;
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
    private void InsertarEnColumna(Cabecera columna, NodoMatriz nuevoNodo)
{
    if (columna.AccesoInterno == null)
    {
        columna.AccesoInterno = nuevoNodo;
        return;
    }

    NodoMatriz actual = columna.AccesoInterno;

    if (nuevoNodo.Latitud < actual.Latitud)
    {
        nuevoNodo.Abajo = actual;
        actual.Arriba = nuevoNodo;
        columna.AccesoInterno = nuevoNodo;
        return;
    }

    while (actual.Abajo != null &&
           actual.Abajo.Latitud < nuevoNodo.Latitud)
    {
        actual = actual.Abajo;
    }

    nuevoNodo.Abajo = actual.Abajo;
    nuevoNodo.Arriba = actual;

    if (actual.Abajo != null)
    {
        actual.Abajo.Arriba = nuevoNodo;
    }

    actual.Abajo = nuevoNodo;
}

    private int ContarNodos()
    {
        int cantidad = 0;
        Cabecera? filaActual = Filas.Primero;

        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;
            while (nodoActual != null)
            {
                cantidad++;
                nodoActual = nodoActual.Derecha;
            }

            filaActual = filaActual.Siguiente;
        }

        return cantidad;
    }
}
