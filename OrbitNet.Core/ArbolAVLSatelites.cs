using System;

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
        int comparacion = string.Compare(nuevoSatelite.Id, nodoActual.Datos.Id, StringComparison.OrdinalIgnoreCase);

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

        // 3. Retornamos el nodo intacto. 
        // (En el Ticket A2, aquí es donde tu compañero calculará las alturas y las rotaciones).
        return nodoActual;
    }
}