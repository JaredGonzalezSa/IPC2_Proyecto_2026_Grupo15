namespace OrbitNet.Web.Models;

public class MapNodeResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Col { get; set; }
}
