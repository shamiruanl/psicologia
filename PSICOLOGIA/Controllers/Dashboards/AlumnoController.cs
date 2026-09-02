using Microsoft.AspNetCore.Mvc;
using PortalPropedeutica.Models.ViewModels;
using System.Collections.Generic;

namespace PortalPropedeutica.Controllers.Dashboards
{
    /// <summary>
    /// Dashboard de Alumno.
    /// Utiliza datos de prueba directos (sin JSON para que funcione de inmediato).
    /// </summary>
    [Route("Dashboards/Alumno")]
    public class AlumnoController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            var model = new AlumnoDashboardViewModel
            {
                Kpis = new List<KpiViewModel>
                {
                    new KpiViewModel { Titulo = "Estatus Actual", Valor = "En Proceso" },
                    new KpiViewModel { Titulo = "Documentos", Valor = "3/5" },
                    new KpiViewModel { Titulo = "Horas Acreditadas", Valor = "0/480" }
                },
                Perfil = new PerfilAlumno
                {
                    DatosCompletos = "95% Completado",
                    Academia = "Pendiente",
                    Semestre = "4to Semestre",
                    EstatusPago = "Pagado / Vigente"
                },
                Entrevistas = new List<EntrevistaViewModel>
                {
                    new EntrevistaViewModel { Fase = "1. Facultad", Lugar = "Sala Teams A", FechaHora = "15 Oct 2026, 10:00 AM", Estatus = "Completado" },
                    new EntrevistaViewModel { Fase = "2. Centro", Lugar = "Hospital San José", FechaHora = "Pendiente de agendar", Estatus = "Pendiente" }
                },
                Documentos = new List<DocumentoViewModel>
                {
                    new DocumentoViewModel { NombreDocumento = "Recibo de Pago", FechaCarga = "01 Oct 2026", Estatus = "Aprobado" },
                    new DocumentoViewModel { NombreDocumento = "Kardex", FechaCarga = "05 Oct 2026", Estatus = "Aprobado" },
                    new DocumentoViewModel { NombreDocumento = "Carta de Aceptación", FechaCarga = "-", Estatus = "Faltante" }
                },
                Reportes = new List<ReporteViewModel>
                {
                    new ReporteViewModel { Periodo = "Octubre 2026", Tipo = "Mensual", FechaEntrega = "-", Estatus = "Pendiente" }
                },
                Incidencias = new List<IncidenciaViewModel>
                {
                    new IncidenciaViewModel { Folio = "INC-0012", Tipo = "Falla en sistema de citas", Fecha = "12 Oct 2026", Estatus = "Resuelta" }
                },
                Avisos = new List<AvisoViewModel>
                {
                    new AvisoViewModel { Fecha = "10 Oct 2026", Titulo = "Apertura de Selección de Centros", Remitente = "Coord. Propedéutica" }
                }
            };

            ViewBag.Title = "Alumno";
            ViewBag.Subtitle = "Gestiona tu pre-registro, entrevistas, expediente y seguimiento.";
            ViewBag.CurrentRole = "Alumno";

            // Retornamos la vista desde la ruta exacta
            return View("~/Views/Dashboards/Alumno/Index.cshtml", model);
        }
    }
}