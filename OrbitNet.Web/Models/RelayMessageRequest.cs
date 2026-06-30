using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
namespace OrbitNet.Web.Models;

public class RelayMessageRequest
{
    [Required]
    [RegularExpression(@"^0[xX][0-9A-Fa-f]+$", ErrorMessage = "Código Hexadecimal inválido (Ej: 0xFF)")]
    [JsonPropertyName("codigo_hex")]
    public string CodigoHex { get; set; } = "";

    [Required]
    [RegularExpression(@"^(SAT-(ECU|POL)-\d{4}|ANT-[A-Z]{3}-\d{4})$", ErrorMessage = "El ID Emisor es inválido")]
    [JsonPropertyName("emisor_id")]
    public string EmisorId { get; set; } = "";

    [Required]
    [RegularExpression(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$", ErrorMessage = "IPv4 de destino inválida")]
    [JsonPropertyName("destino_ip")]
    public string DestinoIp { get; set; } = "";

    [JsonPropertyName("prioridad")]
    public int Prioridad { get; set; }

    [JsonPropertyName("contenido")]
    public string Contenido { get; set; } = "";

    [JsonPropertyName("satelite_destino_id")]
    public string SateliteDestinoId { get; set; } = "";
}