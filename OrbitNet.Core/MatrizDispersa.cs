using System.Text;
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
    

        while (actual.Abajo != null && actual.Abajo.Latitud < nuevoNodo.Latitud)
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
    public String GenerarDot()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("digraph Matriz{");
        sb.AppendLine("node [shape=box];");
        sb.AppendLine("rankdir=TB;");

        GenerarNodosDot(sb);
        GenerarRanksFilasDot(sb);
        GenerarConexionesHorizontalesDot(sb);
        GenerarConexionesVerticalesDot(sb);

        sb.AppendLine("}");
        return sb.ToString();
   } 
    private void GenerarNodosDot(StringBuilder sb)
    {
        Cabecera? filaActual = Filas.Primero;

        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;

            while (nodoActual != null)
            {
                string idDot = CrearIdNodoDot(nodoActual);

                sb.AppendLine($"{idDot} [label=\"{nodoActual.IdElemento}\\nLat: {nodoActual.Latitud}\\nLon: {nodoActual.Longitud}\"];"
                );

                nodoActual = nodoActual.Derecha;
            }

            filaActual = filaActual.Siguiente;
        }
    }

    private void GenerarRanksFilasDot(StringBuilder sb)
    {
        Cabecera? filaActual = Filas.Primero;

        while (filaActual != null)
        {
            sb.Append("{ rank=same; ");

            NodoMatriz? nodoActual = filaActual.AccesoInterno;

            while (nodoActual != null)
            {
                sb.Append(CrearIdNodoDot(nodoActual));
                sb.Append("; ");
                nodoActual = nodoActual.Derecha;
            }

            sb.AppendLine("}");

            filaActual = filaActual.Siguiente;
        }
    }


    private void GenerarConexionesHorizontalesDot(StringBuilder sb)
    {
        Cabecera? filaActual = Filas.Primero;

        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;

            while (nodoActual != null && nodoActual.Derecha != null)
            {
                sb.Append(CrearIdNodoDot(nodoActual));
                sb.Append(" -> ");
                sb.Append(CrearIdNodoDot(nodoActual.Derecha));
                sb.AppendLine(" [dir=both];");

                nodoActual = nodoActual.Derecha;
          }

            filaActual = filaActual.Siguiente;
        }
    }

    private void GenerarConexionesVerticalesDot(StringBuilder sb)
    {
        Cabecera? columnaActual = Columnas.Primero;

        while (columnaActual != null)
        {
            NodoMatriz? nodoActual = columnaActual.AccesoInterno;

            while (nodoActual != null && nodoActual.Abajo != null)
            {
                sb.Append(CrearIdNodoDot(nodoActual));
                sb.Append(" -> ");
                sb.Append(CrearIdNodoDot(nodoActual.Abajo));
                sb.AppendLine(" [dir=both];");

                nodoActual = nodoActual.Abajo;
            }

            columnaActual = columnaActual.Siguiente;
        }
    }

    private string CrearIdNodoDot(NodoMatriz nodo)
    {
        StringBuilder sb = new StringBuilder();

        sb.Append("N_");
        sb.Append(nodo.IdElemento.Replace("-", "_").Replace(".", "_").Replace(",", "_").Replace(" ", "_"));
        sb.Append("_");
        sb.Append(nodo.Latitud.ToString().Replace("-", "M").Replace(".", "_").Replace(",", "_"));
        sb.Append("_");
        sb.Append(nodo.Longitud.ToString().Replace("-", "M").Replace(".", "_").Replace(",", "_"));

        return sb.ToString();
    }
}

