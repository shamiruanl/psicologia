using System.Collections.Generic;

namespace PortalPropedeutica.Models.ViewModels
{
    public class CentroViewModel
    {
        // Datos Generales
        public string NombreComercial { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string RFC { get; set; } = string.Empty;
        public string Sector { get; set; } = string.Empty;
        
        // Ubicación
        public string CalleNumero { get; set; } = string.Empty;
        public string Colonia { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        
        // Contacto
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }
}