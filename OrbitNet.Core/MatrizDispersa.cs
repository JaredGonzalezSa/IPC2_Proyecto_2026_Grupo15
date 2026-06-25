using System.Text;

namespace OrbitNet.Core;

/// <summary>
/// TDA Matriz Dispersa Ortogonal Bidireccional.
/// Almacena nodos de satélites y antenas en coordenadas enteras (Row, Col).
/// No utiliza System.Collections.Generic.
/// </summary>
public class MatrizDispersa
{
    public ListaCabeceras Filas { get; set; }
    public ListaCabeceras Columnas { get; set; }

    private int conteoNodos;

    public int Count => conteoNodos;
    public bool IsEmpty => conteoNodos == 0;

    public MatrizDispersa()
    {
        Filas = new ListaCabeceras();
        Columnas = new ListaCabeceras();
        conteoNodos = 0;
    }

    /// <summary>
    /// Purga completamente la matriz dispersa y resetea el conteo de nodos.
    /// </summary>
    public void Clear()
    {
        Filas = new ListaCabeceras();
        Columnas = new ListaCabeceras();
        conteoNodos = 0;
    }

    // ==========================================
    //  INSERCIÓN
    // ==========================================

    /// <summary>
    /// Inserta un nuevo nodo en la posición (row, col) con los datos proporcionados.
    /// Lanza excepción si ya existe un nodo en esas coordenadas.
    /// </summary>
    public void Insertar(int row, int col, string id, string nombre, string ipAddress)
    {
        if (Search(row, col) != null)
        {
            throw new InvalidOperationException(
                $"Colisión detectada: ya existe un nodo en las coordenadas ({row}, {col}).");
        }

        NodoMatriz nuevoNodo = new NodoMatriz(row, col, id, nombre, ipAddress);

        Cabecera fila = Filas.InsertarOrdenado(row);
        Cabecera columna = Columnas.InsertarOrdenado(col);

        InsertarEnFila(fila, nuevoNodo);
        InsertarEnColumna(columna, nuevoNodo);

        conteoNodos++;
    }

    private void InsertarEnFila(Cabecera fila, NodoMatriz nuevoNodo)
    {
        if (fila.AccesoInterno == null)
        {
            fila.AccesoInterno = nuevoNodo;
            return;
        }

        NodoMatriz actual = fila.AccesoInterno;

        // Insertar al inicio de la fila si la columna es menor
        if (nuevoNodo.Col < actual.Col)
        {
            nuevoNodo.Derecha = actual;
            actual.Izquierda = nuevoNodo;
            fila.AccesoInterno = nuevoNodo;
            return;
        }

        // Avanzar hasta encontrar la posición correcta
        while (actual.Derecha != null && actual.Derecha.Col < nuevoNodo.Col)
        {
            actual = actual.Derecha;
        }

        // Insertar en medio o al final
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

        // Insertar al inicio de la columna si la fila es menor
        if (nuevoNodo.Row < actual.Row)
        {
            nuevoNodo.Abajo = actual;
            actual.Arriba = nuevoNodo;
            columna.AccesoInterno = nuevoNodo;
            return;
        }

        // Avanzar hasta encontrar la posición correcta
        while (actual.Abajo != null && actual.Abajo.Row < nuevoNodo.Row)
        {
            actual = actual.Abajo;
        }

        // Insertar en medio o al final
        nuevoNodo.Abajo = actual.Abajo;
        nuevoNodo.Arriba = actual;

        if (actual.Abajo != null)
        {
            actual.Abajo.Arriba = nuevoNodo;
        }

        actual.Abajo = nuevoNodo;
    }

    // ==========================================
    //  BÚSQUEDA
    // ==========================================

    /// <summary>
    /// Busca un nodo por coordenadas exactas (row, col).
    /// Retorna null si no existe.
    /// </summary>
    public NodoMatriz? Search(int row, int col)
    {
        Cabecera? filaCabecera = Filas.Buscar(row);
        if (filaCabecera == null) return null;

        NodoMatriz? actual = filaCabecera.AccesoInterno;
        while (actual != null)
        {
            if (actual.Col == col) return actual;
            actual = actual.Derecha;
        }
        return null;
    }

    /// <summary>
    /// Busca un nodo por su identificador (case-insensitive).
    /// Recorrido lineal por todas las filas.
    /// </summary>
    public NodoMatriz? BuscarPorId(string id)
    {
        Cabecera? filaActual = Filas.Primero;
        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;
            while (nodoActual != null)
            {
                if (nodoActual.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
                    return nodoActual;
                nodoActual = nodoActual.Derecha;
            }
            filaActual = filaActual.Siguiente;
        }
        return null;
    }

    // ==========================================
    //  ELIMINACIÓN
    // ==========================================

    /// <summary>
    /// Elimina el nodo en la posición (row, col) y reconecta los punteros vecinos.
    /// Limpia cabeceras vacías automáticamente.
    /// </summary>
    public void Delete(int row, int col)
    {
        Cabecera? filaCabecera = Filas.Buscar(row);
        Cabecera? colCabecera = Columnas.Buscar(col);

        if (filaCabecera == null || colCabecera == null) return;

        NodoMatriz? target = Search(row, col);
        if (target == null) return;

        // 1. Desconectar horizontalmente (fila)
        if (filaCabecera.AccesoInterno == target)
        {
            filaCabecera.AccesoInterno = target.Derecha;
            if (filaCabecera.AccesoInterno != null)
            {
                filaCabecera.AccesoInterno.Izquierda = null;
            }
        }
        else
        {
            if (target.Izquierda != null)
            {
                target.Izquierda.Derecha = target.Derecha;
            }
            if (target.Derecha != null)
            {
                target.Derecha.Izquierda = target.Izquierda;
            }
        }

        // 2. Desconectar verticalmente (columna)
        if (colCabecera.AccesoInterno == target)
        {
            colCabecera.AccesoInterno = target.Abajo;
            if (colCabecera.AccesoInterno != null)
            {
                colCabecera.AccesoInterno.Arriba = null;
            }
        }
        else
        {
            if (target.Arriba != null)
            {
                target.Arriba.Abajo = target.Abajo;
            }
            if (target.Abajo != null)
            {
                target.Abajo.Arriba = target.Arriba;
            }
        }

        // 3. Limpiar cabeceras vacías
        if (filaCabecera.AccesoInterno == null)
        {
            Filas.Eliminar(filaCabecera);
        }
        if (colCabecera.AccesoInterno == null)
        {
            Columnas.Eliminar(colCabecera);
        }

        conteoNodos--;
    }

    // ==========================================
    //  EXPORTACIÓN (Arreglos Nativos)
    // ==========================================

    /// <summary>
    /// Retorna un arreglo nativo con todos los nodos de datos, recorriendo fila por fila.
    /// </summary>
    public NodoMatriz[] ObtenerTodosLosNodos()
    {
        NodoMatriz[] arr = new NodoMatriz[conteoNodos];
        int idx = 0;
        Cabecera? rowHeader = Filas.Primero;
        while (rowHeader != null)
        {
            NodoMatriz? current = rowHeader.AccesoInterno;
            while (current != null)
            {
                if (idx < conteoNodos)
                {
                    arr[idx++] = current;
                }
                current = current.Derecha;
            }
            rowHeader = rowHeader.Siguiente;
        }
        return arr;
    }

    // ==========================================
    //  GENERACIÓN DOT (Graphviz)
    // ==========================================

    /// <summary>
    /// Helper: verifica si un nodo está en la ruta activa.
    /// </summary>
    private bool EstaEnRuta(NodoMatriz nodo, NodoMatriz[]? ruta)
    {
        if (ruta == null) return false;
        for (int i = 0; i < ruta.Length; i++)
        {
            if (ruta[i] == nodo) return true;
        }
        return false;
    }

    /// <summary>
    /// Helper: verifica si la arista entre dos nodos forma parte de la ruta.
    /// </summary>
    private bool EsBordeDeRuta(NodoMatriz n1, NodoMatriz n2, NodoMatriz[]? ruta)
    {
        if (ruta == null) return false;
        for (int i = 0; i < ruta.Length - 1; i++)
        {
            if ((ruta[i] == n1 && ruta[i + 1] == n2) ||
                (ruta[i] == n2 && ruta[i + 1] == n1))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Genera código DOT para Graphviz representando la memoria física de la matriz.
    /// Opcionalmente recibe una ruta activa para resaltar nodos y aristas en verde.
    /// </summary>
    public string GenerarCodigoDot_MemoriaFisica(NodoMatriz[]? ruta = null)
    {
        StringBuilder dot = new StringBuilder();
        dot.AppendLine("digraph G {");
        dot.AppendLine("    rankdir=TB;");
        dot.AppendLine("    node [fontname=\"Courier New\", fontsize=9, shape=none];");
        dot.AppendLine("    edge [fontname=\"Courier New\", fontsize=8];");
        dot.AppendLine("    bg [style=invisible];");

        // Nodo raíz
        dot.AppendLine("    root [label=<");
        dot.AppendLine("        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#EBF5FB\">");
        dot.AppendLine("            <TR><TD COLSPAN=\"2\"><B>Raíz Matriz</B></TD></TR>");
        dot.AppendLine("            <TR><TD PORT=\"rows\">Filas</TD><TD PORT=\"cols\">Columnas</TD></TR>");
        dot.AppendLine("        </TABLE>");
        dot.AppendLine("    >];");

        // 1. Declarar Cabeceras de Filas
        Cabecera? rowNode = Filas.Primero;
        while (rowNode != null)
        {
            dot.AppendLine($"    row_{rowNode.Index} [label=<");
            dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#FADBD8\">");
            dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Fila: {rowNode.Index}</B></TD></TR>");
            dot.AppendLine($"            <TR><TD PORT=\"next\">Sig</TD><TD PORT=\"access\">Acceso</TD></TR>");
            dot.AppendLine($"        </TABLE>");
            dot.AppendLine($"    >];");
            rowNode = rowNode.Siguiente;
        }

        // 2. Declarar Cabeceras de Columnas
        Cabecera? colNode = Columnas.Primero;
        while (colNode != null)
        {
            dot.AppendLine($"    col_{colNode.Index} [label=<");
            dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#FCF3CF\">");
            dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Col: {colNode.Index}</B></TD></TR>");
            dot.AppendLine($"            <TR><TD PORT=\"next\">Sig</TD><TD PORT=\"access\">Acceso</TD></TR>");
            dot.AppendLine($"        </TABLE>");
            dot.AppendLine($"    >];");
            colNode = colNode.Siguiente;
        }

        // 3. Declarar Nodos de Datos
        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            NodoMatriz? node = rowNode.AccesoInterno;
            while (node != null)
            {
                string bgColor = EstaEnRuta(node, ruta) ? "#2ECC71" : "#D5F5E3";
                dot.AppendLine($"    node_{node.Row}_{node.Col} [label=<");
                dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"{bgColor}\">");
                dot.AppendLine($"            <TR><TD PORT=\"up\">Up</TD><TD PORT=\"down\">Down</TD></TR>");
                dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Row: {node.Row}<BR/>Col: {node.Col}<BR/>ID: {node.Id}<BR/>IP: {node.IpAddress}</B></TD></TR>");
                dot.AppendLine($"            <TR><TD PORT=\"left\">Left</TD><TD PORT=\"right\">Right</TD></TR>");
                dot.AppendLine($"        </TABLE>");
                dot.AppendLine($"    >];");
                node = node.Derecha;
            }
            rowNode = rowNode.Siguiente;
        }

        // 4. Conectar Cabeceras de Filas
        if (Filas.Primero != null)
        {
            dot.AppendLine($"    root:rows -> row_{Filas.Primero.Index};");
            rowNode = Filas.Primero;
            while (rowNode!.Siguiente != null)
            {
                dot.AppendLine($"    row_{rowNode.Index}:next -> row_{rowNode.Siguiente.Index};");
                rowNode = rowNode.Siguiente;
            }
        }

        // 5. Conectar Cabeceras de Columnas
        if (Columnas.Primero != null)
        {
            dot.AppendLine($"    root:cols -> col_{Columnas.Primero.Index};");
            colNode = Columnas.Primero;
            while (colNode!.Siguiente != null)
            {
                dot.AppendLine($"    col_{colNode.Index}:next -> col_{colNode.Siguiente.Index};");
                colNode = colNode.Siguiente;
            }
        }

        // 6. Conectar Nodos: Horizontal (Left/Right)
        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            if (rowNode.AccesoInterno != null)
            {
                dot.AppendLine($"    row_{rowNode.Index}:access -> node_{rowNode.AccesoInterno.Row}_{rowNode.AccesoInterno.Col}:left;");

                NodoMatriz? node = rowNode.AccesoInterno;
                while (node != null)
                {
                    if (node.Derecha != null)
                    {
                        bool esRuta = EsBordeDeRuta(node, node.Derecha, ruta);
                        string color = esRuta ? "#27AE60" : "blue";
                        string styleOpts = esRuta ? ", penwidth=3.0" : "";
                        dot.AppendLine($"    node_{node.Row}_{node.Col}:right -> node_{node.Derecha.Row}_{node.Derecha.Col}:left [dir=both, color=\"{color}\"{styleOpts}];");
                    }
                    node = node.Derecha;
                }
            }
            rowNode = rowNode.Siguiente;
        }

        // 7. Conectar Nodos: Vertical (Up/Down)
        colNode = Columnas.Primero;
        while (colNode != null)
        {
            if (colNode.AccesoInterno != null)
            {
                dot.AppendLine($"    col_{colNode.Index}:access -> node_{colNode.AccesoInterno.Row}_{colNode.AccesoInterno.Col}:up;");

                NodoMatriz? node = colNode.AccesoInterno;
                while (node != null)
                {
                    if (node.Abajo != null)
                    {
                        bool esRuta = EsBordeDeRuta(node, node.Abajo, ruta);
                        string color = esRuta ? "#27AE60" : "red";
                        string styleOpts = esRuta ? ", penwidth=3.0" : "";
                        dot.AppendLine($"    node_{node.Row}_{node.Col}:down -> node_{node.Abajo.Row}_{node.Abajo.Col}:up [dir=both, color=\"{color}\"{styleOpts}];");
                    }
                    node = node.Abajo;
                }
            }
            colNode = colNode.Siguiente;
        }

        // 8. Alinear Cabeceras Horizontales (rank=same)
        if (Columnas.Primero != null)
        {
            dot.Append("    { rank=same; root; ");
            colNode = Columnas.Primero;
            while (colNode != null)
            {
                dot.Append($"col_{colNode.Index}; ");
                colNode = colNode.Siguiente;
            }
            dot.AppendLine("}");
        }

        // 9. Alinear Filas Horizontales (rank=same)
        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            dot.Append($"    {{ rank=same; row_{rowNode.Index}; ");
            NodoMatriz? node = rowNode.AccesoInterno;
            while (node != null)
            {
                dot.Append($"node_{node.Row}_{node.Col}; ");
                node = node.Derecha;
            }
            dot.AppendLine("}");
            rowNode = rowNode.Siguiente;
        }

        dot.AppendLine("}");
        return dot.ToString();
    }
}
