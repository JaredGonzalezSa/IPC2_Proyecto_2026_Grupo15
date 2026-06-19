using System;
using System.Text;

namespace OrbitNet.Core;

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
    public string GenerarDot()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("digraph AVL {");
        sb.AppendLine("node [shape=record, style=filled, fillcolor=lightblue];");

        if (Raiz == null)
        {
            sb.AppendLine("vacio [label=\"Árbol vacío\"];");
        }
        else
        {
            GenerarDotRecursivo(Raiz, sb);
        }
    

        sb.AppendLine("}");

        return sb.ToString();
    }

    private void GenerarDotRecursivo(NodoAVL nodo, StringBuilder sb)
        {
            string idNodo = LimpiarIdDot(nodo.Datos.Id);

            sb.AppendLine(
            $"{idNodo} [label=\"ID: {nodo.Datos.Id}\\nFE: {nodo.FactorEquilibrio}\"];"
        );

        if (nodo.Izquierdo != null)
        {
            string idIzquierdo = LimpiarIdDot(nodo.Izquierdo.Datos.Id);
            sb.AppendLine($"{idNodo} -> {idIzquierdo};");
            GenerarDotRecursivo(nodo.Izquierdo, sb);
        }

        if (nodo.Derecho != null)
        {
            string idDerecho = LimpiarIdDot(nodo.Derecho.Datos.Id);
            sb.AppendLine($"{idNodo} -> {idDerecho};");
            GenerarDotRecursivo(nodo.Derecho, sb);
        }
    }


    private string LimpiarIdDot(string id)
    {
        return id
            .Replace("-", "_")
            .Replace(".", "_")
            .Replace(",", "_")
            .Replace(" ", "_");
    }
}
