using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Controllers;

[ApiController]
[Route("api/v1/space")]
public class SpaceController : ControllerBase
{
    private readonly ILogger<SpaceController> _logger;
    private readonly MotorSimulador _motor;

    public SpaceController(MotorSimulador motor, ILogger<SpaceController> logger)
    {
        _motor = motor; // Ahora se inyecta en lugar de instanciarse
        _logger = logger;
    }

    [HttpPost("config")]
    public IActionResult CargarConfiguracion([FromBody] SpaceConfigRequest? request)
    {
        if (request is null)
        {
            return BadRequest(new
            {
                status = "Error",
                error_code = "INVALID_REQUEST",
                details = "La solicitud no contiene un cuerpo JSON válido."
            });
        }

        // El motor ahora persiste entre requests por la inyeccion de dependencias
        var exito = _motor.EjecutarCargaMasiva(request.XmlData);

        if (exito)
        {
            //Calcular total de nodos procesados
            int totalNodos = _motor.SatelitesEcuatorialesCargados.Length +
                             _motor.SatelitesPolaresCargados.Length +
                             _motor.AntenasCargadas.Length;
            return Ok(new
            {
                status = "Success",
                message = $"Configuración cargada exitosamente en RAM. Nodos procesados: {totalNodos}.",
                timestamp = DateTime.UtcNow.ToString("o")  // Formato ISO 8601
            });
        }

        // Si la carga falla, se expone el motivo reportado por el motor.
        _logger.LogWarning(
            "La carga masiva fue rechazada. Codigo: {Codigo}. Detalle: {Detalle}",
            _motor.UltimoCodigoError,
            _motor.UltimoDetalleError);

        return BadRequest(new
        {
            status = "Error",
            error_code = string.IsNullOrWhiteSpace(_motor.UltimoCodigoError)
                ? "VALIDATION_FAILED"
                : _motor.UltimoCodigoError,
            details = string.IsNullOrWhiteSpace(_motor.UltimoDetalleError)
                ? "El XML contiene una violación sintáctica o estructural."
                : _motor.UltimoDetalleError
        });
    }
}
