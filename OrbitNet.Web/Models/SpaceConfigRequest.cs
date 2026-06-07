using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SpaceConfigRequest
{
    // Mapea el nombre exacto que el endpoint espera recibir en el JSON.
    [JsonPropertyName("xml_data")]
    public string XmlData { get; set; } = string.Empty;
}
