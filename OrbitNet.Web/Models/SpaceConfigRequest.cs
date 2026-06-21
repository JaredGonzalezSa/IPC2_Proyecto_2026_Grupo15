using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SpaceConfigRequest
{
    // Mantiene el contrato JSON que la SPA enviará desde el navegador.
    [JsonPropertyName("xmlData")]
    public string XmlData { get; set; } = string.Empty;
}
