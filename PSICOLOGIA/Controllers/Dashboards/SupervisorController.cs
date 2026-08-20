using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Controllers.Dashboards
{
    /// <summary>
    /// Dashboard de Supervisor.
    /// Actualmente utiliza datos mock desde:
    /// wwwroot/mock-data/supervisor.json
    /// </summary>
    [Route("Dashboards/Supervisor")]
    public class SupervisorController : Controller
    {
        private readonly IWebHostEnvironment _env;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public SupervisorController(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Muestra el Dashboard de Supervisor.
        /// URL: /Dashboards/Supervisor
        /// </summary>
        [HttpGet("")]
        public IActionResult Index()
        {
            var mockPath = Path.Combine(
                _env.WebRootPath,
                "mock-data",
                "supervisor.json"
            );

            if (!System.IO.File.Exists(mockPath))
            {
                return NotFound(
                    $"No se encontró el archivo de datos mock: {mockPath}"
                );
            }

            var json = System.IO.File.ReadAllText(mockPath);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var model = new SupervisorDashboardViewModel
            {
                Kpis = JsonSerializer.Deserialize<List<KpiCardViewModel>>(
                    root.GetProperty("kpis").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Agenda = JsonSerializer.Deserialize<List<AgendaSupervisorRow>>(
                    root.GetProperty("agenda").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Entrevistas = JsonSerializer.Deserialize<List<EntrevistaSupervisorRow>>(
                    root.GetProperty("entrevistas").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Alumnos = JsonSerializer.Deserialize<List<AlumnoSupervisorRow>>(
                    root.GetProperty("alumnos").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Evaluaciones = JsonSerializer.Deserialize<List<EvaluacionSupervisorRow>>(
                    root.GetProperty("evaluaciones").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Avisos = JsonSerializer.Deserialize<List<AvisoSupervisorRow>>(
                    root.GetProperty("avisos").GetRawText(),
                    JsonOpts
                ) ?? new()
            };

            ViewBag.Title = "Supervisor";
            ViewBag.Subtitle =
                "Agenda, entrevistas y seguimiento de alumnos asignados";
            ViewBag.CurrentRole = "Supervisor";

            return View(
                "~/Views/Dashboards/Supervisor/Index.cshtml",
                model
            );
        }
    }
}