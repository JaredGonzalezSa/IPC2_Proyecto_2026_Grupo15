using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;

namespace OrbitNet.Web.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SpaceController : ControllerBase
    {
        private readonly MotorSimulador _motorSimulador;
        private readonly ILogger<SpaceController> _logger;

        public SpaceController(ILogger<SpaceController> logger)
        {
            _motorSimulador = new MotorSimulador();
            _logger = logger;
        }

        /// <summary>
        /// Endpoint para carga masiva de configuración XML
        /// POST: api/v1/space/config
        /// </summary>
        [HttpPost("config")]
        public IActionResult CargarConfiguracion([FromBody] ConfiguracionRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.XmlData))
                {
                    return BadRequest(new
                    {
                        status = "Error",
                        error_code = "EMPTY_XML",
                        details = "El contenido XML no puede estar vacío."
                    });
                }

                // Ejecutar la carga masiva
                bool exito = _motorSimulador.EjecutarCargaMasiva(request.XmlData);

                if (exito)
                {
                    return Ok(new
                    {
                        status = "Success",
                        message = "Configuración cargada exitosamente en RAM.",
                        timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        status = "Error",
                        error_code = "VALIDATION_FAILED",
                        details = "El XML contiene datos inválidos. Se canceló la carga completa."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar configuración XML");
                return StatusCode(500, new
                {
                    status = "Error",
                    error_code = "INTERNAL_ERROR",
                    details = ex.Message
                });
            }
        }
    }

    // DTO para recibir la petición
    public class ConfiguracionRequest
    {
        public string XmlData { get; set; } = "";
    }
}