using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SpaceConfigRequest
{
    [JsonPropertyName("xml_data")]
    public string XmlData { get; set; } = string.Empty;
}
