using System.Text.Json.Serialization;

namespace OrbitNet.Web.Models;

public class MatrixNodeDeleteRequest
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("col")]
    public int Col { get; set; }
}
