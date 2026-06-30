using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;
using OrbitNet.Web.Security;
using OrbitNet.Web.Services;

namespace OrbitNet.Web.Controllers;

[ApiController]
[Route("api/v1/space")]
public class SpaceController : ControllerBase
{
    private readonly ILogger<SpaceController> _logger;
    private readonly MotorSimulador _motor;
    private readonly RelayClientService _relayClient;

    public SpaceController(
        MotorSimulador motor,
        ILogger<SpaceController> logger,
        RelayClientService relayClient)
    {
        _motor = motor;
        _logger = logger;
        _relayClient = relayClient;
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
        NodoMatriz[] nodos = _motor.EspacioFisico.ObtenerTodosLosNodos();
        MapNodeResponse[] respuesta = new MapNodeResponse[nodos.Length];

        for (int i = 0; i < nodos.Length; i++)
        {
            respuesta[i] = new MapNodeResponse
            {
                Id = nodos[i].Id,
                Nombre = nodos[i].Nombre,
                IpAddress = nodos[i].IpAddress,
                Row = nodos[i].Row,
                Col = nodos[i].Col
            };
        }

        return Ok(respuesta);
    }
    [HttpPost("matrix/node")]
    public IActionResult InsertarNodoMatriz([FromBody] MatrixNodeInsertRequest? request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Id))
        {
            return BadRequest(new { status = "Error", message = "Datos inválidos." });
        }
        
        try
        {
            // La inserción en la matriz asume coordenadas válidas.
            _motor.EspacioFisico.Insertar(request.Row, request.Col, request.Id, request.Nombre, request.Ip);
            
            return Ok(new
            {
                status = "Success",
                message = $"Nodo {request.Id} insertado correctamente en ({request.Row}, {request.Col})."
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Intento de inserción con colisión en Matriz");
            return BadRequest(new
            {
                status = "Error",
                details = ex.Message
            });
        }
    }

    [HttpDelete("matrix/node")]
    public IActionResult EliminarNodoMatriz([FromBody] MatrixNodeDeleteRequest? request)
    {
        if (request == null)
        {
            return BadRequest(new { status = "Error", message = "Datos inválidos." });
        }

        _motor.EspacioFisico.Delete(request.Row, request.Col);
        
        return Ok(new
        {
            status = "Deleted",
            message = $"Nodo en la posición ({request.Row}, {request.Col}) eliminado correctamente."
        });
    }

    [HttpPost("relay")]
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

        return Created("/api/v1/space/relay", new
        {
            status = "Routed",
            message = "Mensaje recibido y encolado correctamente en el buffer relay de la constelación.",
            buffer_count = _motor.BufferRelay.Count
        });
    }
    [HttpPost("relay/send")]
    public async Task<IActionResult> EnviarRelay([FromBody] RelayMessageRequest? request)
    {
        if (request == null)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "El cuerpo JSON del mensaje relay está vacío."
            });
        }

        int puertoActual = HttpContext.Connection.LocalPort;

        bool enviado = await _relayClient.EnviarRelayAsync(request, puertoActual);

        if (!enviado)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "No se pudo enviar el mensaje relay al puerto hermano."
            });
        }

        return Ok(new
        {
            status = "Sent",
            message = "Mensaje relay enviado correctamente al puerto hermano."
        });
    }
    [HttpPost("simulation/step")]
    public IActionResult AvanzarSimulacion([FromBody] SimulationStepRequest? request)
    {
        if (request == null || request.Ticks <= 0)
        {
            return BadRequest(new
            {
                status = "Error",
                details = "Debe enviar un número de ticks mayor a 0."
            });
        }

        AbbNode[] despachados = _motor.AvanzarSimulacion(request.Ticks);

        object[] resultados = new object[despachados.Length];

        for (int i = 0; i < despachados.Length; i++)
        {
            resultados[i] = new
            {
                hex_code = despachados[i].HexCode,
                emisor_id = despachados[i].EmisorId,
                dest_ip = despachados[i].DestIp,
                priority = despachados[i].Priority,
                content = despachados[i].Content
            };
        }

        return Ok(new
            {
                status = "Success",
                tick_actual = _motor.TickActual,
                ticks_solicitados = request.Ticks,
                mensajes_despachados = despachados.Length,
                buffer_pendiente = _motor.BufferRelay.Count,
                despachados = resultados
            });
        }

    [HttpPost("route/trace")]
    public IActionResult TrazarRuta([FromBody] RouteTraceRequest? request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.OrigenId) ||
            string.IsNullOrWhiteSpace(request.DestinoId))
        {
            return BadRequest(new
            {
                status = "Error",
                details = "Debe enviar origen_id y destino_id."
            });
        }

        NodoMatriz[] ruta = _motor.TrazarRuta(request.OrigenId, request.DestinoId);

        if (ruta.Length == 0)
        {
            return NotFound(new
            {
                status = "NoRoute",
                message = $"No se encontró ruta entre '{request.OrigenId}' y '{request.DestinoId}'."
            });
        }

        object[] saltos = new object[ruta.Length];

        for (int i = 0; i < ruta.Length; i++)
        {
            saltos[i] = new
            {
                step = i + 1,
                id = ruta[i].Id,
                nombre = ruta[i].Nombre,
                row = ruta[i].Row,
                col = ruta[i].Col,
                ip = ruta[i].IpAddress
            };
        
        }

        return Ok(new
        {
            status = "RouteFound",
            total_saltos = ruta.Length,
            ruta = saltos
        });
    }

    [HttpGet("reports/matrix-svg")]
    public IActionResult ObtenerSvgMatriz()
    {
        string codigoDot = _motor.EspacioFisico.GenerarCodigoDot_MemoriaFisica(_motor.RutaActiva);
        string svg = GraphvizCompilador.CompilarDotASvg(codigoDot);

        return Ok(new { svg = svg });
    }

    [HttpGet("reports/avl-svg")]
    public IActionResult ObtenerSvgAvl()
    {
        string codigoDot = _motor.CatalogoSatelites.GenerarCodigoDot_MapaBuffers();
        string svg = GraphvizCompilador.CompilarDotASvg(codigoDot);

        return Ok(new { svg = svg });
    }

    [HttpGet("logs")]
    public IActionResult ObtenerLogs()
    {
        LogRegistro[] logs = _motor.ConsolaAuditoria.ObtenerTodos();

        object[] resultado = new object[logs.Length];

        for (int i = 0; i < logs.Length; i++)
        {
            resultado[i] = new
            {
                tipo = logs[i].Tipo,
                mensaje = logs[i].Mensaje,
                timestamp = logs[i].Timestamp
            };
        }

        return Ok(resultado);
    }

    [HttpGet("buffer")]
    public IActionResult ObtenerBuffer()
    {
        var mensajes = _motor.BufferRelay.ObtenerMensajesOrdenados();

        object[] resultado = new object[mensajes.Length];
        for (int i = 0; i < mensajes.Length; i++)
        {
            resultado[i] = new
            {
                hex_code = mensajes[i].HexCode,
                emisor_id = mensajes[i].EmisorId,
                dest_ip = mensajes[i].DestIp,
                priority = mensajes[i].Priority,
                content = mensajes[i].Content
            };
        }

        return Ok(resultado);
    }

    [HttpDelete("route")]
    public IActionResult LimpiarRuta()
    {
        _motor.LimpiarRuta();

        return Ok(new
        {
            status = "Cleared",
            message = "Ruta activa limpiada."
        });
    }
}
