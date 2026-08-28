using System.Collections.Generic;

namespace PortalPropedeutica.Models.ViewModels
{
    public class CoordinacionPropedeuticaDashboardViewModel
    {
        public List<KpiCardViewModel> Kpis { get; set; } = new();
        public List<SupervisorRow> Supervisores { get; set; } = new();
        public List<ProgramaRow> Programas { get; set; } = new();
        public List<AlumnoRow> Alumnos { get; set; } = new();
        public List<EvaluacionCentroRow> EvaluacionesCentro { get; set; } = new();
        public List<IncidenciaRow> Incidencias { get; set; } = new();
        public List<CursoInduccionRow> CursoInduccion { get; set; } = new();
        public List<AvisoRow> Avisos { get; set; } = new();
    }
    /*
    public class SupervisorRow
    {
        public string Nombre { get; set; } = string.Empty;
        public string Programa { get; set; } = string.Empty;
        public int AlumnosAsignados { get; set; }
        public string Estatus { get; set; } = string.Empty;
    }

    public class ProgramaRow
    {
        public string Nombre { get; set; } = string.Empty;
        public int CupoTotal { get; set; }
        public int CupoDisponible { get; set; }
        public string Estatus { get; set; } = string.Empty;
    }

    public class AlumnoRow
    {
        public string Matricula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Programa { get; set; } = string.Empty;
        public string Centro { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class EvaluacionCentroRow
    {
        public string Centro { get; set; } = string.Empty;
        public string Convenio { get; set; } = string.Empty;
        public string UltimaEvaluacion { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class IncidenciaRow
    {
        public string Folio { get; set; } = string.Empty;
        public string Alumno { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Supervisor { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class CursoInduccionRow
    {
        public string Grupo { get; set; } = string.Empty;
        public int AlumnosInscritos { get; set; }
        public string FechaInicio { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class AvisoRow
    {
        public string Titulo { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Alcance { get; set; } = string.Empty;
    }
    */
}
