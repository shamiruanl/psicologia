using System.Collections.Generic;

namespace PortalPropedeutica.Models.ViewModels
{
    public class AlumnoDashboardViewModel
    {
        public List<KpiViewModel> Kpis { get; set; } = new();
        public PerfilAlumno Perfil { get; set; } = new();
        public List<EntrevistaViewModel> Entrevistas { get; set; } = new();
        public List<DocumentoViewModel> Documentos { get; set; } = new();
        public List<ReporteViewModel> Reportes { get; set; } = new();
        public List<IncidenciaViewModel> Incidencias { get; set; } = new();
        public List<AvisoViewModel> Avisos { get; set; } = new();
    }

    public class KpiViewModel
    {
        public string Titulo { get; set; }
        public string Valor { get; set; }
    }

    public class PerfilAlumno
    {
        public string DatosCompletos { get; set; }
        public string Academia { get; set; }
        public string Semestre { get; set; }
        public string EstatusPago { get; set; }
    }

    public class EntrevistaViewModel
    {
        public string Fase { get; set; }
        public string Lugar { get; set; }
        public string FechaHora { get; set; }
        public string Estatus { get; set; }
    }

    public class DocumentoViewModel
    {
        public string NombreDocumento { get; set; }
        public string FechaCarga { get; set; }
        public string Estatus { get; set; }
    }

    public class ReporteViewModel
    {
        public string Periodo { get; set; }
        public string Tipo { get; set; }
        public string FechaEntrega { get; set; }
        public string Estatus { get; set; }
    }

    public class IncidenciaViewModel
    {
        public string Folio { get; set; }
        public string Tipo { get; set; }
        public string Fecha { get; set; }
        public string Estatus { get; set; }
    }

    public class AvisoViewModel
    {
        public string Fecha { get; set; }
        public string Titulo { get; set; }
        public string Remitente { get; set; }
    }
}