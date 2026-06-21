using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;
using OrbitNet.Web.Security;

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
            int totalNodos = _motor.SatelitesEcuatorialesCargados.Cuenta +
                             _motor.SatelitesPolaresCargados.Cuenta +
                             _motor.AntenasCargadas.Cuenta;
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

    [HttpGet("satellites")]
    public IActionResult ObtenerSatelites()
    {
        Satelite[] satelites = _motor.CatalogoSatelites.ObtenerSatelitesOrdenados();
        return Ok(satelites);
    }

    // Endpoint para eliminar un satélite del catálogo AVL
    [HttpDelete("satellite/{id}")]
    public IActionResult EliminarSatelite(string id)
    {
        // Se intenta eliminar el satélite
        bool eliminado = _motor.CatalogoSatelites.Eliminar(id);

        // Si sí existía, retorna éxito
        if (eliminado)
        {
            return Ok(new
            {
                status = "Deleted",
                message = $"El satélite {id} fue eliminado correctamente del árbol AVL."
            });
        }

        // Si no existe, retorna NotFound
        return NotFound(new
        {
            status = "NotFound",
            message = $"No se encontró un satélite con el ID {id}."
        });
    }

    [HttpGet("map")]
    public IActionResult ObtenerMapa()
    {
        NodoMatriz[] nodos = _motor.EspacioFisico.ObtenerNodos();
        MapNodeResponse[] respuesta = new MapNodeResponse[nodos.Length];

        for (int i = 0; i < nodos.Length; i++)
        {
            respuesta[i] = new MapNodeResponse
            {
                Id = nodos[i].IdElemento,
                Latitud = nodos[i].Latitud,
                Longitud = nodos[i].Longitud
            };
        }

        return Ok(respuesta);
    }
    [HttpPost("/api/v1/relay")]
    [BasicAuthorize]
    public IActionResult RecibirRelay([FromBody] RelayMessageRequest? request)
    {
        if (request == null)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "El cuerpo JSON del mensaje relay está vacío."
            });
        }

        bool recibido = _motor.RecibirMensajeRelay(
            request.CodigoHex,
            request.EmisorId,
            request.DestinoIp,
            request.Prioridad,
            request.Contenido
        );

        if (!recibido)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "El paquete relay contiene datos inválidos."
            });
        }

        return Created("/api/v1/relay", new
        {
            status = "Routed",
            message = "Mensaje recibido y encolado correctamente en el buffer relay de la constelación.",
            buffer_count = _motor.BufferRelay.Count
        });
    }
}
