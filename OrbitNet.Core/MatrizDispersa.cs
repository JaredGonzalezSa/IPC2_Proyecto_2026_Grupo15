namespace OrbitNet.Core;

public class MatrizDispersa
{
    // Filas usa latitud (eje Y) y columnas usa longitud (eje X).
    public ListaCabeceras Filas { get; set; }
    public ListaCabeceras Columnas { get; set; }

    public MatrizDispersa()
    {
        Filas = new ListaCabeceras();
        Columnas = new ListaCabeceras();
    }
    public void Insertar(
    
        string id,
        double latitud,
        double longitud)
    {
        Cabecera fila = Filas.InsertarOrdenado(latitud);
    Cabecera columna = Columnas.InsertarOrdenado(longitud);
    NodoMatriz nuevoNodo = new NodoMatriz();
    nuevoNodo.IdElemento = id;
    nuevoNodo.Latitud = latitud;
    nuevoNodo.Longitud = longitud;
    }
    
}
