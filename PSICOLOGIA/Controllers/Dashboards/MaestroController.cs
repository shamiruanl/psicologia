using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;
using PortalPropedeutica.Services;

namespace PortalPropedeutica.Controllers.Dashboards
{
    [Route("Dashboards/Maestro")]
    public class MaestroController : Controller
    {
        private readonly IMaestroDataService _dataService;

        // Inject the service through the constructor
        public MaestroController(IMaestroDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var model = new MaestroDashboardViewModel
            {
                // Call the service to get the data
                Alumnos = _dataService.GetAlumnos()
            };

            ViewBag.Title = "Maestro";
            ViewBag.Subtitle = "Resumen general de alumnado";
            ViewBag.CurrentRole = "Maestro";

            return View("~/Views/Dashboards/Maestro/Index.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarCalificacion(string matricula, decimal calificacion)
        {
            // Call the service to save the data to the JSON file
            _dataService.ActualizarCalificacion(matricula, calificacion);

            TempData["MensajeSuccess"] = $"Calificación guardada correctamente para el alumno {matricula}.";

            return RedirectToAction("Index");
        }
    }
}