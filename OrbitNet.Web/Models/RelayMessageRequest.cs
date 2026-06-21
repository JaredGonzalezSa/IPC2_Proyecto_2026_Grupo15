namespace OrbitNet.Web.Models;

public class RelayMessageRequest
{
    public string CodigoHex { get; set; } = "";
    public string EmisorId { get; set; } = "";
    public string DestinoIp { get; set; } = "";
    public int Prioridad { get; set; }
    public string Contenido { get; set; } = "";
    public string SateliteDestinoId { get; set; } = "";
}
