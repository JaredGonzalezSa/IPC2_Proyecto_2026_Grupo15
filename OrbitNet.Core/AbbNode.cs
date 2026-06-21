using System;

namespace OrbitNet.Core
{
    //
    /// Representa un nodo individual dentro del Árbol Binario de Búsqueda (ABB).
    /// Este nodo actúa como el contenedor físico de un paquete de datos/mensaje
    /// transitando por el simulador, ordenado por su nivel de prioridad.
    /// No utiliza colecciones genéricas de .NET.
    //
    public class AbbNode
    {
        //
        /// Código hexadecimal único que identifica unívocamente al paquete.
        //
        public string HexCode { get; set; } = "";

        //
        /// Identificador único del satélite de origen que emitió el paquete.
        //
        public string EmisorId { get; set; } = "";

        //
        /// Dirección IP del nodo terrestre de destino final.
        //
        public string DestIp { get; set; } = "";

        //
        /// Nivel de prioridad asignado al paquete de datos.
        /// Valores enteros admitidos de 1 (Mínima prioridad) a 5 (Alerta Crítica / Máxima prioridad).
        //
        public int Priority { get; set; }

        //
        /// Cuerpo o contenido de texto plano del mensaje transmitido.
        //
        public string Content { get; set; } = "";

        //
        /// Referencia al hijo izquierdo (subárbol con prioridades estrictamente menores).
        //
        public AbbNode? Left { get; set; }

        //
        /// Referencia al hijo derecho (subárbol con prioridades mayores o iguales).
        //
        public AbbNode? Right { get; set; }

        //
        /// Constructor principal para inicializar un paquete de datos en el Heap.
        //
        public AbbNode(string hexCode, string emisorId, string destIp, int priority, string content)
        {
            HexCode = hexCode;
            EmisorId = emisorId;
            DestIp = destIp;
            Priority = priority;
            Content = content;
            Left = null;
            Right = null;
        }
    }
}
