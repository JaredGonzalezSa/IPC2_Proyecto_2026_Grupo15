using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Services;

public class RelayClientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public RelayClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<bool> EnviarRelayAsync(RelayMessageRequest mensaje, int puertoActual)
    {
        int puertoDestino;

        if (puertoActual == 5000)
        {
            puertoDestino = 5001;
        }
        else if (puertoActual == 5001)
        {
            puertoDestino = 5000;
        }
        else
        {
            puertoDestino = 5001;
        }

        string urlDestino = $"http://localhost:{puertoDestino}/api/v1/space/relay";

        HttpClient cliente = _httpClientFactory.CreateClient();

        string credenciales = "orbitnet_admin:USAC_ECYS_2026";
        byte[] bytes = Encoding.UTF8.GetBytes(credenciales);
        string base64 = Convert.ToBase64String(bytes);

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", base64);

        string json = JsonSerializer.Serialize(mensaje);
        StringContent contenido = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage respuesta = await cliente.PostAsync(urlDestino, contenido);
            return respuesta.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}