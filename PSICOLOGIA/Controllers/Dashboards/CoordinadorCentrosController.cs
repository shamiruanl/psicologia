using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Controllers.Dashboards
{
    [Route("Dashboards/CoordinadorCentros")]
    public class CoordinadorCentrosController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            var model = new CentroViewModel();

            ViewBag.Title = "Coordinación de Centros";
            ViewBag.Subtitle = "Registro y gestión de centros de prácticas";
            ViewBag.CurrentRole = "CoordinadorCentros";

            return View("~/Views/Dashboards/CoordinadorCentros/Index.cshtml", model);
        }

        [HttpPost("Alta")]
        public IActionResult Alta(CentroViewModel modelo)
        {
            
            // Por ahora, solo recargamos la página
            return RedirectToAction("Index");
        }
    }
}