namespace OrbitNet.Core
{
    public class Satellite
    {
        public string Id { get; set; }

        public string Nombre { get; set; }

        public string Ip { get; set; }

        public double Frecuencia { get; set; }

        public Satellite()
        {
            Id = "";
            Nombre = "";
            Ip = "";
            Frecuencia = 0;
        }
    }
}