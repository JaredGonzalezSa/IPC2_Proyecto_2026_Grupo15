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
                    model.MensajeResultado = "La configuración satelital fue cargada exitosamente en memoria.";

                    model.EsExito = true;
                }
                else
                {
                    model.MensajeResultado ="El XML contiene datos inválidos. La carga fue cancelada.";
                    model.EsExito = false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar configuración XML");
                model.MensajeResultado = "Ocurrió un error interno durante el procesamiento del XML.";
                model.EsExito = false;
            }

            return View("Index", model);
        }
    }
}