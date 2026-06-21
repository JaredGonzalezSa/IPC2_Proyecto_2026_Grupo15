using OrbitNet.Core.DataStructures;
namespace OrbitNet.Core.Models
{
    public class Satelite
    {
        public string Id { get; set; }

        public string Nombre { get; set; }

        public string Ip { get; set; }

        public double Frecuencia { get; set; }

        public BufferMensajesAbb Buffer { get; set; }

        public Satelite()
        {
            Id = "";
            Nombre = "";
            Ip = "";
            Frecuencia = 0;
            Buffer = new BufferMensajesAbb();
        }
    }
}

