using System.Collections.Generic;

namespace PortalPropedeutica.Models.ViewModels
{
    public class MaestroDashboardViewModel
    {
        public List<AlumnoItem> Alumnos { get; set; } = new();
        
    }
    
    public class AlumnoItem
    {
        public string Matricula { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Programa { get; set; } = string.Empty;
        public string Centro { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
        public decimal? Calificacion { get; set; } 
    }

}
