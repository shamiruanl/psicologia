var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // sirve wwwroot/css, wwwroot/js, wwwroot/mock-data

app.UseRouting();
app.UseAuthorization();

app.MapControllers(); // habilita el ruteo por atributos, ej. [Route("Dashboards/CoordinadorAcademico")]

// Ruta convencional de respaldo para controllers que NO usen [Route] por atributo.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=CoordinadorAcademico}/{action=Index}/{id?}");

// Mientras no exista login (Módulo M01), la raíz del sitio redirige directo
// al dashboard de Coordinador Académico (que sí usa ruteo por atributos).
// Ajustar cuando M01 esté integrado para que la raíz sea la pantalla de login.
app.MapGet("/", () => Results.Redirect("/Dashboards/CoordinadorAcademico"));

app.Run();
