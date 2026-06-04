using Microsoft.AspNetCore.Mvc;
using OrbitNet.Core;
using OrbitNet.Web.Models;

namespace OrbitNet.Web.Controllers
{
    public class CargaController : Controller
    {
        private readonly MotorSimulador _motorSimulador;
        private readonly ILogger<CargaController> _logger;

        public CargaController(ILogger<CargaController> logger)
        {
            _motorSimulador = new MotorSimulador();
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(new CargaXmlViewModel());
        }

        [HttpPost]
        public IActionResult ProcesarXml(CargaXmlViewModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.XmlData))
                {
                    model.MensajeResultado = "{\"status\":\"Error\",\"error_code\":\"EMPTY_XML\",\"details\":\"El contenido XML no puede estar vacío.\"}";
                    model.EsExito = false;
                    return View("Index", model);
                }

                // Ejecutar la carga masiva directamente
                bool exito = _motorSimulador.EjecutarCargaMasiva(model.XmlData);

                if (exito)
                {
                    model.MensajeResultado = "{\"status\":\"Success\",\"message\":\"Configuración cargada exitosamente en RAM.\",\"timestamp\":\"" + DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ") + "\"}";
                    model.EsExito = true;
                }
                else
                {
                    model.MensajeResultado = "{\"status\":\"Error\",\"error_code\":\"VALIDATION_FAILED\",\"details\":\"El XML contiene datos inválidos. Se canceló la carga completa.\"}";
                    model.EsExito = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar configuración XML");
                model.MensajeResultado = $"{{\"status\":\"Error\",\"error_code\":\"INTERNAL_ERROR\",\"details\":\"{ex.Message}\"}}";
                model.EsExito = false;
            }

            return View("Index", model);
        }
    }
}