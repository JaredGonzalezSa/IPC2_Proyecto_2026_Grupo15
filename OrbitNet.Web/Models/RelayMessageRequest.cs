using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class RelayMessageRequest
{
    [JsonPropertyName("codigo_hex")]
    public string CodigoHex { get; set; } = "";

    [JsonPropertyName("emisor_id")]
    public string EmisorId { get; set; } = "";

    [JsonPropertyName("destino_ip")]
    public string DestinoIp { get; set; } = "";

    [JsonPropertyName("prioridad")]
    public int Prioridad { get; set; }

    [JsonPropertyName("contenido")]
    public string Contenido { get; set; } = "";

    [JsonPropertyName("satelite_destino_id")]
    public string SateliteDestinoId { get; set; } = "";
}