using OrbitNet.Core.DataStructures;
namespace OrbitNet.Core.Models
{
    public class Antena
    {
        public string Id { get; set; }

        public string Nombre { get; set; }

        public string Coordenadas { get; set; }

        public string IpNodo { get; set; }

        public Antena()
        {
            Id = "";
            Nombre = "";
            Coordenadas = "";
            IpNodo = "";
        }
    }
}

