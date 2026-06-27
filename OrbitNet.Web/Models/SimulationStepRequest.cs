using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class SimulationStepRequest
{
    [JsonPropertyName("ticks")]
    public int Ticks { get; set; }
}