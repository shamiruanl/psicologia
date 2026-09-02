using PortalPropedeutica.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IMaestroDataService, MaestroMockDataService>();

// Sesión en memoria — suficiente para el login "front-mock". Al integrar M01
// real, evaluar si conviene migrar a cookie authentication (AddAuthentication
// + AddCookie) en vez de Session simple.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // sirve wwwroot/css, wwwroot/js, wwwroot/mock-data

app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllers(); // habilita el ruteo por atributos, ej. [Route("Dashboards/CoordinadorAcademico")]

// Ruta convencional de respaldo para controllers que NO usen [Route] por atributo
// (así llega tráfico a /Account/Login, /Account/Logout, etc.)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// La raíz del sitio ahora abre el login. Los dashboards de rol siguen siendo
// accesibles directo por URL sin sesión (para que el equipo pueda seguir
// probando cada tablero sin loguearse en cada refresh) — esa protección real
// llega hasta que integren el Módulo M01 completo con permisos por rol.
app.MapGet("/", () => Results.Redirect("/Account/Login"));

app.Run();