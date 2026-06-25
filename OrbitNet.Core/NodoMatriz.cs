namespace OrbitNet.Core;

/// <summary>
/// Nodo de datos de la Matriz Dispersa Ortogonal.
/// Representa un satélite o antena posicionado en coordenadas enteras (Row, Col).
/// Contiene punteros ortogonales bidireccionales (Up, Down, Left, Right)
/// y un buffer ABB de mensajes propio.
/// </summary>
public class NodoMatriz
{
    // Coordenadas enteras dentro de la matriz dispersa
    public int Row { get; set; }
    public int Col { get; set; }

    // Datos del elemento (satélite o antena)
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string IpAddress { get; set; }

    // Buffer de mensajes propio de este nodo (TDA ABB por prioridad)
    public BufferMensajesAbb Buffer { get; set; }

    // Punteros ortogonales para conectar nodos dentro de la matriz
    public NodoMatriz? Arriba { get; set; }
    public NodoMatriz? Abajo { get; set; }
    public NodoMatriz? Izquierda { get; set; }
    public NodoMatriz? Derecha { get; set; }

    public NodoMatriz(int row, int col, string id, string nombre, string ipAddress)
    {
        Row = row;
        Col = col;
        Id = id;
        Nombre = nombre;
        IpAddress = ipAddress;
        Buffer = new BufferMensajesAbb();
    }
}
