using OrbitNet.Core.Models;
using System;
using System.Text;

namespace OrbitNet.Core.DataStructures;

public class ArbolAVLSatelites
{
    // Puntero inicial del árbol
    public NodoAVL? Raiz { get; private set; }

    public ArbolAVLSatelites()
    {
        Raiz = null;
    }

    // Método público de exposición
    public void Insertar(Satelite nuevoSatelite)
    {
        // Iniciamos la navegación recursiva partiendo desde la raíz
        Raiz = InsertarRecursivo(Raiz, nuevoSatelite);
    }

    public Satelite[] ObtenerSatelitesOrdenados()
    {
        int cantidad = ContarNodos(Raiz);
        Satelite[] satelites = new Satelite[cantidad];
        int indice = 0;

        LlenarInOrden(Raiz, satelites, ref indice);

        return satelites;
    }

    //retorna 0 si el nodo no existe; si existe, retorna su altura almacenada
    private int ObtenerAltura(NodoAVL? nodo)
    {
        if (nodo == null)
        {
            return 0; // Altura de un nodo nulo es 0
        }

        return nodo.Altura; // Retorna la altura almacenada en el nodo
    }

    //Factor = altura derecha - altura izquierda
    private int ObtenerFactorEquilibrio(NodoAVL? nodo)
    {
        if (nodo == null)
        {
            return 0; // Un nodo nulo está equilibrado
        }

        return ObtenerAltura(nodo.Derecho) - ObtenerAltura(nodo.Izquierdo);
    }

    //Actualiza altura y factor del nodo recibido
    private void ActualizarDatosBalanceo(NodoAVL nodo)
    {
        nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierdo), ObtenerAltura(nodo.Derecho));
        nodo.FactorEquilibrio = ObtenerFactorEquilibrio(nodo);
    }

    // Caso Izquierda-Izquierda
    private NodoAVL RotacionDerecha(NodoAVL nodoDesbalanceado)
    {
        NodoAVL nuevaRaiz = nodoDesbalanceado.Izquierdo!;
        NodoAVL? subArbolTemporal = nuevaRaiz.Derecho;

        nuevaRaiz.Derecho = nodoDesbalanceado;
        nodoDesbalanceado.Izquierdo = subArbolTemporal;

        ActualizarDatosBalanceo(nodoDesbalanceado);
        ActualizarDatosBalanceo(nuevaRaiz);

        return nuevaRaiz; // Nueva raíz después de la rotación
    }

    // Caso Derecha-Derecha
    private NodoAVL RotacionIzquierda(NodoAVL nodoDesbalanceado)
    {
        NodoAVL nuevaRaiz = nodoDesbalanceado.Derecho!;
        NodoAVL? subArbolTemporal = nuevaRaiz.Izquierdo;

        nuevaRaiz.Izquierdo = nodoDesbalanceado;
        nodoDesbalanceado.Derecho = subArbolTemporal;

        ActualizarDatosBalanceo(nodoDesbalanceado);
        ActualizarDatosBalanceo(nuevaRaiz);

        return nuevaRaiz; // Nueva raíz después de la rotación
    }

    // Método privado recursivo
    private NodoAVL InsertarRecursivo(NodoAVL? nodoActual, Satelite nuevoSatelite)
    {
        //Caso Base: Encontramos un espacio vacío llegamos al final de una rama
        if (nodoActual == null)
        {
            return new NodoAVL(nuevoSatelite);
        }

        //Criterio de Ordenamiento (Lexicográfico por ID)
        // string.Compare retorna un número negativo si va antes, y positivo si va después.
        int comparacion = string.Compare(
            nuevoSatelite.Id, 
            nodoActual.Datos.Id, 
            StringComparison.OrdinalIgnoreCase
        );

        if (comparacion < 0)
        {
            // El nuevo ID es menor alfabéticamente, bajamos por la izquierda
            nodoActual.Izquierdo = InsertarRecursivo(nodoActual.Izquierdo, nuevoSatelite);
        }
        else if (comparacion > 0)
        {
            // El nuevo ID es mayor alfabéticamente, bajamos por la derecha
            nodoActual.Derecho = InsertarRecursivo(nodoActual.Derecho, nuevoSatelite);
        }
        else
        {
            // comparacion == 0 significa que el ID es idéntico. 
            // En nuestra arquitectura, el XML ya fue validado y limpiado de duplicados
            // por el MotorSimulador en la Fase 1, pero se bloquea por seguridad.
            return nodoActual; 
        }

        ActualizarDatosBalanceo(nodoActual);

        // Caso RR: pesado a la derecha y el nuevo ID entró a la derecha del hijo derecho
        // Se corrige con una rotación simple a la izquierda
        if (nodoActual.FactorEquilibrio > 1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Derecho!.Datos.Id, StringComparison.OrdinalIgnoreCase) > 0)
        {
            return RotacionIzquierda(nodoActual);
        }

        // Caso LR: pesado a la izquierda, pero el nuevo ID entró a la derecha del hijo izquierdo
        if (nodoActual.FactorEquilibrio < -1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Izquierdo!.Datos.Id, StringComparison.OrdinalIgnoreCase) > 0)
        {
            nodoActual.Izquierdo = RotacionIzquierda(nodoActual.Izquierdo!);
            return RotacionDerecha(nodoActual);
        }

        // Caso RL: pesado a la derecha, pero el nuevo ID entró a la izquierda del hijo derecho
        if (nodoActual.FactorEquilibrio > 1 &&
            string.Compare(nuevoSatelite.Id, nodoActual.Derecho!.Datos.Id, StringComparison.OrdinalIgnoreCase) < 0)
        {
            nodoActual.Derecho = RotacionDerecha(nodoActual.Derecho!);
            return RotacionIzquierda(nodoActual);
        }

        // 3. Retornamos el nodo intacto. 
        // (En el Ticket A2, aquí es donde tu compañero calculará las alturas y las rotaciones).
        return nodoActual;
    }

    private int ContarNodos(NodoAVL? nodoActual)
    {
        if (nodoActual == null)
        {
            return 0;
        }

        return 1 + ContarNodos(nodoActual.Izquierdo) + ContarNodos(nodoActual.Derecho);
    }

    private void LlenarInOrden(NodoAVL? nodoActual, Satelite[] satelites, ref int indice)
    {
        if (nodoActual == null)
        {
            return;
        }

        LlenarInOrden(nodoActual.Izquierdo, satelites, ref indice);
        satelites[indice] = nodoActual.Datos;
        indice++;
        LlenarInOrden(nodoActual.Derecho, satelites, ref indice);
    }

        // Método público que permite eliminar un satélite por su ID
    public bool Eliminar(string idSatelite)
    {
        bool eliminado = false;

        // La raíz puede cambiar después del rebalanceo
        Raiz = EliminarRecursivo(Raiz, idSatelite, ref eliminado);

        return eliminado;
    }

    // Método recursivo encargado de buscar y eliminar el nodo
    private NodoAVL? EliminarRecursivo(NodoAVL? nodo, string id, ref bool eliminado)
    {
        // Caso base: el nodo no existe
        if (nodo == null)
        {
            return null;
        }

        // Comparamos el ID buscado con el ID del nodo actual
        int comparacion = string.Compare(
            id,
            nodo.Datos.Id,
            StringComparison.OrdinalIgnoreCase
        );

        // Si es menor, buscamos por la izquierda
        if (comparacion < 0)
        {
            nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, id, ref eliminado);
        }
        // Si es mayor, buscamos por la derecha
        else if (comparacion > 0)
        {
            nodo.Derecho = EliminarRecursivo(nodo.Derecho, id, ref eliminado);
        }
        else
        {
        // Encontramos el nodo a eliminar
        eliminado = true;

        // Caso 1: El nodo es una hoja
        if (nodo.Izquierdo == null && nodo.Derecho == null)
        {
            return null;
        }

        // Caso 2: Solo tiene hijo derecho
        if (nodo.Izquierdo == null)
        {
            return nodo.Derecho;
        }

        // Caso 2: Solo tiene hijo izquierdo
        if (nodo.Derecho == null)
        {
            return nodo.Izquierdo;
        }

        // Caso 3: Tiene dos hijos
        // Se busca el sucesor In-Order
        NodoAVL sucesor = BuscarMinimo(nodo.Derecho);

        // Se copian los datos del sucesor
        nodo.Datos = sucesor.Datos;

        // Ahora se elimina el sucesor del subárbol derecho
        bool eliminadoSucesor = false;
        nodo.Derecho = EliminarRecursivo(
            nodo.Derecho,
            sucesor.Datos.Id,
            ref eliminadoSucesor
        );
    }

    // Se recalculan altura y factor de equilibrio
    ActualizarDatosBalanceo(nodo);

    // Árbol cargado hacia la izquierda
    if (nodo.FactorEquilibrio < -1)
    {
        // Caso LL
        if (ObtenerFactorEquilibrio(nodo.Izquierdo) <= 0)
        {
            return RotacionDerecha(nodo);
        }

        // Caso LR
        nodo.Izquierdo = RotacionIzquierda(nodo.Izquierdo!);
        return RotacionDerecha(nodo);
    }

    // Árbol cargado hacia la derecha
    if (nodo.FactorEquilibrio > 1)
    {
        // Caso RR
        if (ObtenerFactorEquilibrio(nodo.Derecho) >= 0)
        {
            return RotacionIzquierda(nodo);
        }

        // Caso RL
        nodo.Derecho = RotacionDerecha(nodo.Derecho!);
        return RotacionIzquierda(nodo);
    }

    // Se retorna el nodo ya balanceado
    return nodo;
    }

    // Busca el nodo más pequeño del subárbol derecho
    // Este nodo será el sucesor In-Order
    private NodoAVL BuscarMinimo(NodoAVL nodo)
    {
        NodoAVL actual = nodo;

        while (actual.Izquierdo != null)
        {
            actual = actual.Izquierdo;
        }

        return actual;
    }

    public string GenerarCodigoDot_MapaBuffers()
    {
        if (Raiz == null)
            return "digraph G { empty [label=\"Árbol Vacío\"]; }";

        StringBuilder dot = new StringBuilder();
        dot.AppendLine("digraph G {");
        dot.AppendLine("    node [fontname=\"Courier New\", shape=record, style=filled, fillcolor=\"#D5F5E3\"];");

        GenerarNodosDot(Raiz, dot);
        GenerarConexionesDot(Raiz, dot);

        dot.AppendLine("}");
        return dot.ToString();
    }

    private void GenerarNodosDot(NodoAVL? nodo, StringBuilder dot)
    {
        if (nodo == null) return;

        string safeId = nodo.Datos.Id.Replace("-", "_").Replace(".", "_");
        
        // Obtener el número de mensajes en el buffer
        int mensajesEncolados = nodo.Datos.Buffer != null ? nodo.Datos.Buffer.Count : 0;
        
        // Tabla HTML nativa de Graphviz para el reporte Unificado de Buffers
        dot.AppendLine($"    node_{safeId} [label=<");
        dot.AppendLine($"        <TABLE BORDER=\"0\" CELLBORDER=\"1\" CELLSPACING=\"0\" BGCOLOR=\"#D5F5E3\">");
        dot.AppendLine($"            <TR><TD COLSPAN=\"2\"><B>ID: {nodo.Datos.Id}</B></TD></TR>");
        dot.AppendLine($"            <TR><TD>IP</TD><TD>{nodo.Datos.Ip}</TD></TR>");
        dot.AppendLine($"            <TR><TD>Freq</TD><TD>{nodo.Datos.Frecuencia}</TD></TR>");
        dot.AppendLine($"            <TR><TD BGCOLOR=\"#F5B7B1\">Buffer</TD><TD BGCOLOR=\"#F5B7B1\"><B>{mensajesEncolados} msn</B></TD></TR>");
        dot.AppendLine($"            <TR><TD PORT=\"f0\">Izq</TD><TD PORT=\"f2\">Der</TD></TR>");
        dot.AppendLine($"        </TABLE>");
        dot.AppendLine($"    >, shape=none];");

        GenerarNodosDot(nodo.Izquierdo, dot);
        GenerarNodosDot(nodo.Derecho, dot);
    }

    private void GenerarConexionesDot(NodoAVL? nodo, StringBuilder dot)
    {
        if (nodo == null) return;
        string safeId = nodo.Datos.Id.Replace("-", "_").Replace(".", "_");

        if (nodo.Izquierdo != null)
        {
            string leftId = nodo.Izquierdo.Datos.Id.Replace("-", "_").Replace(".", "_");
            dot.AppendLine($"    node_{safeId}:f0 -> node_{leftId}:f1;");
            GenerarConexionesDot(nodo.Izquierdo, dot);
        }

        if (nodo.Derecho != null)
        {
            string rightId = nodo.Derecho.Datos.Id.Replace("-", "_").Replace(".", "_");
            dot.AppendLine($"    node_{safeId}:f2 -> node_{rightId}:f1;");
            GenerarConexionesDot(nodo.Derecho, dot);
        }
    }
}

