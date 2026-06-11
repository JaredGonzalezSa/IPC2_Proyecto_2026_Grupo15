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
}
