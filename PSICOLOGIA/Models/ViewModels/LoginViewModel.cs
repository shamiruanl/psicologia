using System.ComponentModel.DataAnnotations;

namespace PortalPropedeutica.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingresa tu usuario.")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu contraseña.")]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }

        // Se llena en el Controller si la validación falla; la vista lo muestra si no es null.
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// Representa una fila de wwwroot/mock-data/usuarios.json.
    /// FASE ACTUAL (front-mock): password en texto plano solo para simular el login.
    /// FASE SIGUIENTE (integrado): reemplazar por la tabla real de usuarios en MySQL
    /// con password hasheado (BCrypt.Net, mismo patrón que BioTimeReport) — nunca
    /// comparar contraseñas en texto plano contra una base real.
    /// </summary>
    public class MockUsuario
    {
        public string Usuario { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string RolLabel { get; set; } = string.Empty;
    }
}