namespace OrbitNet.Core;

/// <summary>
/// Nodo cabecera de la Matriz Dispersa Ortogonal.
/// Cada cabecera identifica una fila o columna por su índice entero
/// y apunta al primer nodo de datos en esa fila/columna.
/// </summary>
public class Cabecera
{
    /// <summary>
    /// Índice entero que identifica esta fila o columna.
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// Siguiente cabecera en la lista enlazada de cabeceras.
    /// </summary>
    public Cabecera? Siguiente { get; set; }

    /// <summary>
    /// Cabecera anterior (enlace doble para facilitar eliminación).
    /// </summary>
    public Cabecera? Anterior { get; set; }

    /// <summary>
    /// Puntero de acceso al primer nodo de datos en esta fila/columna.
    /// </summary>
    public NodoMatriz? AccesoInterno { get; set; }

    public Cabecera(int index)
    {
        Index = index;
    }
}
