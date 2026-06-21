using OrbitNet.Core.Models;
using System.Text;

namespace OrbitNet.Core.DataStructures;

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

    public NodoMatriz? BuscarPorId(string id)
    {
        Cabecera? filaActual = Filas.Primero;
        while (filaActual != null)
        {
            NodoMatriz? nodoActual = filaActual.AccesoInterno;
            while (nodoActual != null)
            {
                if (nodoActual.IdElemento.Equals(id, StringComparison.OrdinalIgnoreCase))
                    return nodoActual;
                nodoActual = nodoActual.Derecha;
            }
            filaActual = filaActual.Siguiente;
        }
        return null;
    }

    public string GenerarCodigoDot_Ruta(string idOrigen, string idDestino)
    {
        NodoMatriz? origen = BuscarPorId(idOrigen);
        NodoMatriz? destino = BuscarPorId(idDestino);
        
        System.Collections.Generic.HashSet<string> aristasVerdes = new System.Collections.Generic.HashSet<string>();

        if (origen != null && destino != null)
        {
            NodoMatriz actual = origen;
            
            while (actual.Longitud != destino.Longitud)
            {
                NodoMatriz? siguiente = (destino.Longitud > actual.Longitud) ? actual.Derecha : actual.Izquierda;
                if (siguiente == null) break;
                
                string cLat = actual.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string cLon = actual.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                string sLat = siguiente.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string sLon = siguiente.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                
                aristasVerdes.Add($"node_{cLat}_{cLon}->node_{sLat}_{sLon}");
                aristasVerdes.Add($"node_{sLat}_{sLon}->node_{cLat}_{cLon}");
                actual = siguiente;
            }

            while (actual.Latitud != destino.Latitud)
            {
                NodoMatriz? siguiente = (destino.Latitud > actual.Latitud) ? actual.Abajo : actual.Arriba;
                if (siguiente == null) break;
                
                string cLat = actual.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string cLon = actual.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                string sLat = siguiente.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string sLon = siguiente.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                
                aristasVerdes.Add($"node_{cLat}_{cLon}->node_{sLat}_{sLon}");
                aristasVerdes.Add($"node_{sLat}_{sLon}->node_{cLat}_{cLon}");
                actual = siguiente;
            }
        }

        return GenerarCodigoDot_MemoriaFisica(aristasVerdes);
    }

    public string GenerarCodigoDot_MemoriaFisica(System.Collections.Generic.HashSet<string>? aristasVerdes = null)
    {
        StringBuilder dot = new StringBuilder();
        dot.AppendLine("digraph G {");
        dot.AppendLine("    rankdir=TB;");
        dot.AppendLine("    node [fontname=\"Courier New\", fontsize=9, shape=none];");
        dot.AppendLine("    edge [fontname=\"Courier New\", fontsize=8];");
        dot.AppendLine("    bg [style=invisible];");

        dot.AppendLine("    root [label=<");
        dot.AppendLine("        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#EBF5FB\">");
        dot.AppendLine("            <TR><TD COLSPAN=\"2\"><B>Raíz Matriz</B></TD></TR>");
        dot.AppendLine("            <TR><TD PORT=\"rows\">Filas</TD><TD PORT=\"cols\">Columnas</TD></TR>");
        dot.AppendLine("        </TABLE>");
        dot.AppendLine("    >];");

        Cabecera? rowNode = Filas.Primero;
        while (rowNode != null)
        {
            string idSafe = rowNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
            dot.AppendLine($"    row_{idSafe} [label=<");
            dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#FADBD8\">");
            dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Lat: {rowNode.Valor}</B></TD></TR>");
            dot.AppendLine($"            <TR><TD PORT=\"next\">Sig</TD><TD PORT=\"access\">Acceso</TD></TR>");
            dot.AppendLine($"        </TABLE>");
            dot.AppendLine($"    >];");
            rowNode = rowNode.Siguiente;
        }

        Cabecera? colNode = Columnas.Primero;
        while (colNode != null)
        {
            string idSafe = colNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
            dot.AppendLine($"    col_{idSafe} [label=<");
            dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#FCF3CF\">");
            dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Lon: {colNode.Valor}</B></TD></TR>");
            dot.AppendLine($"            <TR><TD PORT=\"next\">Sig</TD><TD PORT=\"access\">Acceso</TD></TR>");
            dot.AppendLine($"        </TABLE>");
            dot.AppendLine($"    >];");
            colNode = colNode.Siguiente;
        }

        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            NodoMatriz? node = rowNode.AccesoInterno;
            while (node != null)
            {
                string idLat = node.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string idLon = node.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                dot.AppendLine($"    node_{idLat}_{idLon} [label=<");
                dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#D5F5E3\">");
                dot.AppendLine($"            <TR><TD PORT=\"up\">Up</TD><TD PORT=\"down\">Down</TD></TR>");
                dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>Lat: {node.Latitud}<BR/>Lon: {node.Longitud}<BR/>ID: {node.IdElemento}</B></TD></TR>");
                dot.AppendLine($"            <TR><TD PORT=\"left\">Left</TD><TD PORT=\"right\">Right</TD></TR>");
                dot.AppendLine($"        </TABLE>");
                dot.AppendLine($"    >];");
                node = node.Derecha;
            }
            rowNode = rowNode.Siguiente;
        }

        if (Filas.Primero != null)
        {
            string firstRowId = Filas.Primero.Valor.ToString().Replace(".", "_").Replace("-", "N");
            dot.AppendLine("    root:rows -> row_" + firstRowId + ";");
            rowNode = Filas.Primero;
            while (rowNode.Siguiente != null)
            {
                string currId = rowNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
                string nextId = rowNode.Siguiente.Valor.ToString().Replace(".", "_").Replace("-", "N");
                dot.AppendLine($"    row_{currId}:next -> row_{nextId};");
                rowNode = rowNode.Siguiente;
            }
        }

        if (Columnas.Primero != null)
        {
            string firstColId = Columnas.Primero.Valor.ToString().Replace(".", "_").Replace("-", "N");
            dot.AppendLine("    root:cols -> col_" + firstColId + ";");
            colNode = Columnas.Primero;
            while (colNode.Siguiente != null)
            {
                string currId = colNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
                string nextId = colNode.Siguiente.Valor.ToString().Replace(".", "_").Replace("-", "N");
                dot.AppendLine($"    col_{currId}:next -> col_{nextId};");
                colNode = colNode.Siguiente;
            }
        }

        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            if (rowNode.AccesoInterno != null)
            {
                string rowSafeId = rowNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
                string nLat = rowNode.AccesoInterno.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string nLon = rowNode.AccesoInterno.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                dot.AppendLine($"    row_{rowSafeId}:access -> node_{nLat}_{nLon}:left;");
                
                NodoMatriz? node = rowNode.AccesoInterno;
                while (node != null)
                {
                    if (node.Derecha != null)
                    {
                        string currLat = node.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                        string currLon = node.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                        string rLat = node.Derecha.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                        string rLon = node.Derecha.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                        
                        string color = (aristasVerdes != null && aristasVerdes.Contains($"node_{currLat}_{currLon}->node_{rLat}_{rLon}")) 
                                        ? "green" : "blue";
                        string edgeStyle = color == "green" ? "penwidth=3" : "";
                        
                        dot.AppendLine($"    node_{currLat}_{currLon}:right -> node_{rLat}_{rLon}:left [dir=both, color={color} {edgeStyle}];");
                    }
                    node = node.Derecha;
                }
            }
            rowNode = rowNode.Siguiente;
        }

        colNode = Columnas.Primero;
        while (colNode != null)
        {
            if (colNode.AccesoInterno != null)
            {
                string colSafeId = colNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
                string nLat = colNode.AccesoInterno.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string nLon = colNode.AccesoInterno.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                dot.AppendLine($"    col_{colSafeId}:access -> node_{nLat}_{nLon}:up;");
                
                NodoMatriz? node = colNode.AccesoInterno;
                while (node != null)
                {
                    if (node.Abajo != null)
                    {
                        string currLat = node.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                        string currLon = node.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                        string bLat = node.Abajo.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                        string bLon = node.Abajo.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                        
                        string color = (aristasVerdes != null && aristasVerdes.Contains($"node_{currLat}_{currLon}->node_{bLat}_{bLon}")) 
                                        ? "green" : "red";
                        string edgeStyle = color == "green" ? "penwidth=3" : "";

                        dot.AppendLine($"    node_{currLat}_{currLon}:down -> node_{bLat}_{bLon}:up [dir=both, color={color} {edgeStyle}];");
                    }
                    node = node.Abajo;
                }
            }
            colNode = colNode.Siguiente;
        }

        if (Columnas.Primero != null)
        {
            dot.Append("    { rank=same; root; ");
            colNode = Columnas.Primero;
            while (colNode != null)
            {
                string idSafe = colNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
                dot.Append($"col_{idSafe}; ");
                colNode = colNode.Siguiente;
            }
            dot.AppendLine("}");
        }

        rowNode = Filas.Primero;
        while (rowNode != null)
        {
            string idSafe = rowNode.Valor.ToString().Replace(".", "_").Replace("-", "N");
            dot.Append($"    {{ rank=same; row_{idSafe}; ");
            NodoMatriz? node = rowNode.AccesoInterno;
            while (node != null)
            {
                string nLat = node.Latitud.ToString().Replace(".", "_").Replace("-", "N");
                string nLon = node.Longitud.ToString().Replace(".", "_").Replace("-", "N");
                dot.Append($"node_{nLat}_{nLon}; ");
                node = node.Derecha;
            }
            dot.AppendLine("}");
            rowNode = rowNode.Siguiente;
        }

        dot.AppendLine("}");
        return dot.ToString();
    }
}

