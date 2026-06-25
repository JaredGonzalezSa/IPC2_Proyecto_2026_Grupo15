namespace OrbitNet.Core;

/// <summary>
/// Enrutador ortogonal que calcula rutas entre dos nodos de la Matriz Dispersa
/// utilizando búsqueda en profundidad (DFS) con backtracking.
/// Navega exclusivamente por los punteros ortogonales (Arriba, Abajo, Izquierda, Derecha).
/// No utiliza System.Collections.Generic.
/// </summary>
public class EnrutadorOrtogonal
{
    private const int MAX_NODOS = 500;

    /// <summary>
    /// Verifica si un nodo ya existe en el arreglo de visitados.
    /// </summary>
    private bool YaVisitado(NodoMatriz nodo, NodoMatriz[] visitados, int conteo)
    {
        for (int i = 0; i < conteo; i++)
        {
            if (visitados[i] == nodo) return true;
        }
        return false;
    }

    /// <summary>
    /// Busca el índice de un nodo en el arreglo de visitados.
    /// </summary>
    private int IndiceDeVisitado(NodoMatriz nodo, NodoMatriz[] visitados, int conteo)
    {
        for (int i = 0; i < conteo; i++)
        {
            if (visitados[i] == nodo) return i;
        }
        return -1;
    }

    /// <summary>
    /// Calcula la ruta entre dos nodos de la matriz usando DFS ortogonal.
    /// Retorna un arreglo con los nodos de la ruta (origen → destino), o vacío si no hay ruta.
    /// </summary>
    public NodoMatriz[] CalcularRuta(NodoMatriz origen, NodoMatriz destino)
    {
        // Arreglos paralelos: visitados[i] tiene como padre padres[i]
        NodoMatriz[] visitados = new NodoMatriz[MAX_NODOS];
        int[] padreIdx = new int[MAX_NODOS]; // índice del padre en el arreglo visitados (-1 = sin padre)
        int conteoVisitados = 0;

        // Stack manual para DFS
        NodoMatriz[] stack = new NodoMatriz[MAX_NODOS];
        int[] stackPadreIdx = new int[MAX_NODOS]; // índice del padre en visitados[] al momento de push
        int tope = 0;

        // Push del origen
        stack[tope] = origen;
        stackPadreIdx[tope] = -1; // sin padre
        tope++;

        bool encontrado = false;

        while (tope > 0 && !encontrado)
        {
            // Pop
            tope--;
            NodoMatriz actual = stack[tope];
            int padreIdxActual = stackPadreIdx[tope];

            if (YaVisitado(actual, visitados, conteoVisitados)) continue;

            // Registrar como visitado con su padre
            visitados[conteoVisitados] = actual;
            padreIdx[conteoVisitados] = padreIdxActual;
            int miIdx = conteoVisitados;
            conteoVisitados++;

            // ¿Llegamos al destino?
            if (actual == destino)
            {
                encontrado = true;
                break;
            }

            // Explorar vecinos ortogonales
            NodoMatriz?[] vecinos = new NodoMatriz?[4];
            vecinos[0] = actual.Derecha;
            vecinos[1] = actual.Abajo;
            vecinos[2] = actual.Izquierda;
            vecinos[3] = actual.Arriba;

            for (int i = 0; i < 4; i++)
            {
                if (vecinos[i] != null &&
                    !YaVisitado(vecinos[i]!, visitados, conteoVisitados) &&
                    tope < MAX_NODOS)
                {
                    stack[tope] = vecinos[i]!;
                    stackPadreIdx[tope] = miIdx;
                    tope++;
                }
            }
        }

        if (!encontrado)
        {
            return new NodoMatriz[0];
        }

        // Reconstruir ruta: desde destino (último visitado) hacia origen siguiendo padreIdx
        int destinoIdx = IndiceDeVisitado(destino, visitados, conteoVisitados);

        // Contar longitud de la ruta
        int longitud = 0;
        int cursor = destinoIdx;
        while (cursor != -1)
        {
            longitud++;
            cursor = padreIdx[cursor];
        }

        // Construir ruta en orden origen → destino
        NodoMatriz[] ruta = new NodoMatriz[longitud];
        cursor = destinoIdx;
        for (int i = longitud - 1; i >= 0; i--)
        {
            ruta[i] = visitados[cursor];
            cursor = padreIdx[cursor];
        }

        return ruta;
    }

    /// <summary>
    /// Calcula la ruta entre dos nodos identificados por su ID dentro de la matriz.
    /// Retorna un arreglo vacío si no se encuentran los nodos o no hay ruta.
    /// </summary>
    public NodoMatriz[] CalcularRuta(MatrizDispersa matriz, string origenId, string destinoId)
    {
        NodoMatriz? origen = matriz.BuscarPorId(origenId);
        NodoMatriz? destino = matriz.BuscarPorId(destinoId);

        if (origen == null || destino == null)
        {
            return new NodoMatriz[0];
        }

        return CalcularRuta(origen, destino);
    }
}
