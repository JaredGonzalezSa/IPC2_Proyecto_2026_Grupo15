using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace OrbitNet.Web.Models;

public class MatrixNodeInsertRequest
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("col")]
    public int Col { get; set; }

    [Required]
    [RegularExpression(@"^(SAT-(ECU|POL)-\d{4}|ANT-[A-Z]{3}-\d{4})$", ErrorMessage = "El ID debe ser SAT-ECU-0000, SAT-POL-0000 o ANT-ABC-0000")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = "";

    [Required]
    [RegularExpression(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$", ErrorMessage = "Debe ser una dirección IPv4 válida.")]
    [JsonPropertyName("ip")]
    public string Ip { get; set; } = "";
}
