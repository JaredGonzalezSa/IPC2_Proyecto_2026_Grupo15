using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Controllers;

[ApiController]
[Route("api/v1/space")]
public class SpaceController : ControllerBase
{
    private readonly ILogger<SpaceController> _logger;

    public SpaceController(ILogger<SpaceController> logger)
    {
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

        // El controlador delega la validación y carga atómica al motor del core.
        var motorSimulador = new MotorSimulador();
        var exito = motorSimulador.EjecutarCargaMasiva(request.XmlData);

        if (exito)
        {
            return Ok(new
            {
                status = "Success",
                message = "Configuración cargada..."
            });
        }

        // Si la carga falla, se expone el motivo reportado por el motor.
        _logger.LogWarning(
            "La carga masiva fue rechazada. Codigo: {Codigo}. Detalle: {Detalle}",
            motorSimulador.UltimoCodigoError,
            motorSimulador.UltimoDetalleError);

        return BadRequest(new
        {
            status = "Error",
            error_code = string.IsNullOrWhiteSpace(motorSimulador.UltimoCodigoError)
                ? "VALIDATION_FAILED"
                : motorSimulador.UltimoCodigoError,
            details = string.IsNullOrWhiteSpace(motorSimulador.UltimoDetalleError)
                ? "El XML contiene una violación sintáctica o estructural."
                : motorSimulador.UltimoDetalleError
        });
    }
}
