namespace OrbitNet.Core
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