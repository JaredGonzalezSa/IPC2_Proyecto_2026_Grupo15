using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class RouteTraceRequest
{
    [JsonPropertyName("origen_id")]
    public string OrigenId { get; set; } = "";

    [JsonPropertyName("destino_id")]
    public string DestinoId { get; set; } = "";
}