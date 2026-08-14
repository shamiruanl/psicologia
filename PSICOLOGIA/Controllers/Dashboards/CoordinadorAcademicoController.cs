using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Controllers.Dashboards
{
    /// <summary>
    /// Dashboard de Coordinador Académico.
    /// FASE ACTUAL (front-mock): los datos se leen de wwwroot/mock-data/coordinador-academico.json.
    /// FASE SIGUIENTE (integrado): reemplazar MockDataPath / lectura de archivo por una
    /// llamada a ICoordinadorAcademicoRepository (Dapper/Npgsql) — el ViewModel y la
    /// vista Index.cshtml NO cambian, solo el origen de los datos.
    /// </summary>
    [Route("Dashboards/CoordinadorAcademico")]
    public class CoordinadorAcademicoController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public CoordinadorAcademicoController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var mockPath = System.IO.Path.Combine(_env.WebRootPath, "mock-data", "coordinador-academico.json");
            var json = System.IO.File.ReadAllText(mockPath);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var model = new CoordinadorAcademicoDashboardViewModel
            {
                Kpis = JsonSerializer.Deserialize<List<KpiCardViewModel>>(
                    root.GetProperty("kpis").GetRawText(), JsonOpts) ?? new(),
                Supervisores = JsonSerializer.Deserialize<List<SupervisorRow>>(
                    root.GetProperty("supervisores").GetRawText(), JsonOpts) ?? new(),
                Programas = JsonSerializer.Deserialize<List<ProgramaRow>>(
                    root.GetProperty("programas").GetRawText(), JsonOpts) ?? new(),
                Alumnos = JsonSerializer.Deserialize<List<AlumnoRow>>(
                    root.GetProperty("alumnos").GetRawText(), JsonOpts) ?? new(),
                EvaluacionesCentro = JsonSerializer.Deserialize<List<EvaluacionCentroRow>>(
                    root.GetProperty("evaluacionesCentro").GetRawText(), JsonOpts) ?? new(),
                Incidencias = JsonSerializer.Deserialize<List<IncidenciaRow>>(
                    root.GetProperty("incidencias").GetRawText(), JsonOpts) ?? new(),
                CursoInduccion = JsonSerializer.Deserialize<List<CursoInduccionRow>>(
                    root.GetProperty("cursoInduccion").GetRawText(), JsonOpts) ?? new(),
                Avisos = JsonSerializer.Deserialize<List<AvisoRow>>(
                    root.GetProperty("avisos").GetRawText(), JsonOpts) ?? new(),
            };

            ViewBag.Title = "Coordinador Académico";
            ViewBag.Subtitle = "Resumen general de programas, supervisores y seguimiento académico";
            ViewBag.CurrentRole = "CoordinadorAcademico";

            return View(model);
        }

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };
    }
}
