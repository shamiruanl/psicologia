using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Controllers.Dashboards
{
    /// <summary>
    /// Dashboard de Coordinador Propedeutica.
    /// Actualmente utiliza datos mock desde:
    /// wwwroot/mock-data/coordinador-propedeutica.json
    /// </summary>
    [Route("Dashboards/CoordinacionPropedeutica")]
    public class CoordinacionPropedeuticaController : Controller
    {
        private readonly IWebHostEnvironment _env;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public CoordinacionPropedeuticaController(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Muestra el Dashboard de Coordinación Propedeutica.
        /// URL: /Dashboards/CoordinacionPropedeutica
        /// </summary>
        [HttpGet("")]
        public IActionResult Index()
        {
            var mockPath = Path.Combine(
                _env.WebRootPath,
                "mock-data",
                "coordinador-academico.json"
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

            var model = new CoordinacionPropedeuticaDashboardViewModel
            {
                Kpis = JsonSerializer.Deserialize<List<KpiCardViewModel>>(
                    root.GetProperty("kpis").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Supervisores = JsonSerializer.Deserialize<List<SupervisorRow>>(
                    root.GetProperty("supervisores").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Programas = JsonSerializer.Deserialize<List<ProgramaRow>>(
                    root.GetProperty("programas").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Alumnos = JsonSerializer.Deserialize<List<AlumnoRow>>(
                    root.GetProperty("alumnos").GetRawText(),
                    JsonOpts
                ) ?? new(),

                EvaluacionesCentro = JsonSerializer.Deserialize<List<EvaluacionCentroRow>>(
                    root.GetProperty("evaluacionesCentro").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Incidencias = JsonSerializer.Deserialize<List<IncidenciaRow>>(
                    root.GetProperty("incidencias").GetRawText(),
                    JsonOpts
                ) ?? new(),

                CursoInduccion = JsonSerializer.Deserialize<List<CursoInduccionRow>>(
                    root.GetProperty("cursoInduccion").GetRawText(),
                    JsonOpts
                ) ?? new(),

                Avisos = JsonSerializer.Deserialize<List<AvisoRow>>(
                    root.GetProperty("avisos").GetRawText(),
                    JsonOpts
                ) ?? new()
            };

            ViewBag.Title = "Coordinación Propedeutica";
            ViewBag.Subtitle =
                "Resumen general de programas, supervisores y seguimiento académico";
            ViewBag.CurrentRole = "CoordinacionPropedeutica";

            // La vista está dentro de Views/Dashboards/CoordinacionPropedeutica
            return View("~/Views/Dashboards/CoordinacionPropedeutica/Index.cshtml", model);
        }
    }
}