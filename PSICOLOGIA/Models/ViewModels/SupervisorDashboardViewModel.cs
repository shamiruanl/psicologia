using System.Collections.Generic;

namespace PortalPropedeutica.Models.ViewModels
{
    public class SupervisorDashboardViewModel
    {
        public List<KpiCardViewModel> Kpis { get; set; } = new();
        public List<AgendaSupervisorRow> Agenda { get; set; } = new();
        public List<EntrevistaSupervisorRow> Entrevistas { get; set; } = new();
        public List<AlumnoSupervisorRow> Alumnos { get; set; } = new();
        public List<EvaluacionSupervisorRow> Evaluaciones { get; set; } = new();
        public List<AvisoSupervisorRow> Avisos { get; set; } = new();
    }

    public class AgendaSupervisorRow
    {
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Alumno { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class EntrevistaSupervisorRow
    {
        public string Matricula { get; set; } = string.Empty;
        public string Alumno { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Hora { get; set; } = string.Empty;
        public string Pago { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class AlumnoSupervisorRow
    {
        public string Matricula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Programa { get; set; } = string.Empty;
        public string Centro { get; set; } = string.Empty;
        public string Etapa { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class EvaluacionSupervisorRow
    {
        public string Matricula { get; set; } = string.Empty;
        public string Alumno { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public string UltimaEvaluacion { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }

    public class AvisoSupervisorRow
    {
        public string Titulo { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Alcance { get; set; } = string.Empty;
    }
}