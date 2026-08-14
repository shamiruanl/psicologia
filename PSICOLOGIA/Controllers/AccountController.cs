using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Controllers
{
    /// <summary>
    /// Login "front-mock": valida contra wwwroot/mock-data/usuarios.json y guarda
    /// el rol/nombre en Session. Suficiente para navegar el sistema con permisos
    /// simulados por rol mientras no existe el Módulo M01 (Acceso y Seguridad) real.
    ///
    /// FASE SIGUIENTE (integrado): reemplazar la lectura del JSON por una consulta
    /// a la tabla de usuarios en MySQL, comparar el password con BCrypt.Net.Verify(),
    /// y considerar cookie-based auth (AddAuthentication + AddCookie) en vez de Session
    /// simple. La vista Login.cshtml y el ViewModel no necesitan cambiar.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public AccountController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Si ya hay sesión activa, no tiene sentido mostrar el login de nuevo.
            var rolActivo = HttpContext.Session.GetString("Rol");
            if (!string.IsNullOrEmpty(rolActivo))
            {
                return RedirectToAction("Index", rolActivo == "CoordinadorAcademico" ? "CoordinadorAcademico" : "CoordinadorAcademico");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuarios = LeerUsuariosMock();
            var match = usuarios.FirstOrDefault(u =>
                string.Equals(u.Usuario, model.Usuario, StringComparison.OrdinalIgnoreCase)
                && u.Password == model.Password);

            if (match is null)
            {
                model.ErrorMessage = "Usuario o contraseña incorrectos.";
                model.Password = string.Empty;
                return View(model);
            }

            HttpContext.Session.SetString("Rol", match.Rol);
            HttpContext.Session.SetString("NombreCompleto", match.NombreCompleto);
            HttpContext.Session.SetString("RolLabel", match.RolLabel);

            // Hoy solo el dashboard de Coordinador Académico está construido;
            // el resto redirige aquí también hasta que existan sus Controllers.
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "CoordinadorAcademico");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private List<MockUsuario> LeerUsuariosMock()
        {
            var path = Path.Combine(_env.WebRootPath, "mock-data", "usuarios.json");
            var json = System.IO.File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<MockUsuario>>(
                json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }
    }
}