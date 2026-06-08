using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuebleriaEcommerce.Data;
using MuebleriaEcommerce.Models;
using MuebleriaEcommerce.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Configurar Entity Framework Core con SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Cadena de conexión 'DefaultConnection' no encontrada en appsettings.json.");
builder.Services.AddDbContext<ContextoMuebleria>(options =>
    options.UseSqlServer(connectionString));

// 2. Configurar ASP.NET Core Identity en español
builder.Services.AddIdentity<UsuarioAplicacion, IdentityRole>(options =>
{
    // Opciones sencillas y seguras para desarrollo local
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ContextoMuebleria>()
.AddDefaultTokenProviders();

// 3. Personalizar rutas de redirección de autenticación a español
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Cuenta/Login";
    options.LogoutPath = "/Cuenta/Logout";
    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// 4. Registrar IHttpContextAccessor para que los servicios accedan al usuario actual y cookies
builder.Services.AddHttpContextAccessor();

// 5. Registrar Servicios de Negocio (DI)
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();
builder.Services.AddScoped<ICarritoServicio, CarritoServicio>();

var app = builder.Build();

// 6. Sembrado de Base de Datos y Roles en el Arranque de la Aplicación
using (var scope = app.Services.CreateScope())
{
    var provServicios = scope.ServiceProvider;
    try
    {
        var contexto = provServicios.GetRequiredService<ContextoMuebleria>();
        var gestorUsuarios = provServicios.GetRequiredService<UserManager<UsuarioAplicacion>>();
        var gestorRoles = provServicios.GetRequiredService<RoleManager<IdentityRole>>();

        // Ejecutar inicialización bloqueante para asegurar datos listos antes de recibir peticiones
        InicializadorDb.InicializarAsync(contexto, gestorUsuarios, gestorRoles).GetAwaiter().GetResult();
    }
    catch (Exception ex)
    {
        var logger = provServicios.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al aplicar migraciones o realizar el sembrado de base de datos.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Habilitar autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
