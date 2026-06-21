using OrbitNet.Core.Models;
namespace OrbitNet.Core.DataStructures;

public class NodoAVL
{
    // Carga útil
    public Satelite Datos { get; set; }
    
    // Punteros manuales
    public NodoAVL? Izquierdo { get; set; }
    public NodoAVL? Derecho { get; set; }

    // Propiedades matemáticas para el futuro balanceo (Ticket A2)
    public int Altura { get; set; }
    public int FactorEquilibrio { get; set; }

    public NodoAVL(Satelite datos)
    {
        Datos = datos;
        Izquierdo = null;
        Derecho = null;
        
        // Un nodo recién creado es una hoja, por lo tanto su altura inicial es 1
        Altura = 1; 
        
        // Un nodo sin hijos está perfectamente equilibrado al nacer
        FactorEquilibrio = 0; 
    }
}

