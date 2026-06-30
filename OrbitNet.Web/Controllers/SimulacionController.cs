using Microsoft.AspNetCore.Mvc;

namespace OrbitNet.Web.Controllers;

public class SimulacionController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
