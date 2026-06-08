using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Data
{
    public static class InicializadorDb
    {
        public static async Task InicializarAsync(
            ContextoMuebleria contexto, 
            UserManager<UsuarioAplicacion> gestorUsuarios, 
            RoleManager<IdentityRole> gestorRoles)
        {
            // 1. Aplicar migraciones si hay pendientes
            if ((await contexto.Database.GetPendingMigrationsAsync()).Any())
            {
                await contexto.Database.MigrateAsync();
            }

            // 2. Crear Roles si no existen
            string[] nombresRoles = { "Admin", "Cliente" };
            foreach (var nombreRol in nombresRoles)
            {
                if (!await gestorRoles.RoleExistsAsync(nombreRol))
                {
                    await gestorRoles.CreateAsync(new IdentityRole(nombreRol));
                }
            }

            // 3. Crear Administrador por defecto si no existe
            string emailAdmin = "admin@muebleria.com";
            var usuarioAdmin = await gestorUsuarios.FindByEmailAsync(emailAdmin);
            if (usuarioAdmin == null)
            {
                usuarioAdmin = new UsuarioAplicacion
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    EmailConfirmed = true,
                    PhoneNumber = "5491112345678"
                };

                var resultado = await gestorUsuarios.CreateAsync(usuarioAdmin, "Admin123!");
                if (resultado.Succeeded)
                {
                    await gestorUsuarios.AddToRoleAsync(usuarioAdmin, "Admin");
                }
            }

            // 4. Sembrado de Muebles de Prueba (si el catálogo está vacío)
            if (!await contexto.Productos.AnyAsync())
            {
                var productosSemilla = new List<Producto>
                {
                    new Producto
                    {
                        Titulo = "Mesa de Comedor Nórdica Escandinava",
                        Descripcion = "Hermosa mesa de comedor estilo nórdico escandinavo, ideal para 6 personas. Fabricada con madera maciza seleccionada de alta densidad y acabado poliuretánico satinado que protege la madera de líquidos y ralladuras.",
                        Precio = 125000.00m,
                        Material = "Madera de Paraíso Maciza",
                        Dimensiones = "160 x 80 x 75 cm",
                        Colores = "Pino, Blanco, Roble",
                        Fotos = new List<FotoProducto>
                        {
                            new FotoProducto { RutaRelativa = "/images/productos/mesa_nordica.jpg" }
                        }
                    },
                    new Producto
                    {
                        Titulo = "Sillón Chesterfield Premium 3 Cuerpos",
                        Descripcion = "Sillón Chesterfield de diseño clásico e intemporal. Construido sobre estructura de madera saligna estacionada, relleno de espuma de alta densidad y tapizado en cuero sintético premium con capitoné artesanal.",
                        Precio = 480000.00m,
                        Material = "Madera Saligna y Eco-Cuero",
                        Dimensiones = "220 x 90 x 75 cm",
                        Colores = "Negro, Cerezo, Nogal",
                        Fotos = new List<FotoProducto>
                        {
                            new FotoProducto { RutaRelativa = "/images/productos/sillon_chesterfield.jpg" }
                        }
                    },
                    new Producto
                    {
                        Titulo = "Rack de TV Industrial de Hierro y Madera",
                        Descripcion = "Mueble de TV de estilo industrial minimalista. Cuenta con estantes abiertos y compartimento cerrado. La combinación del hierro estructural con la calidez de la madera realza cualquier living moderno.",
                        Precio = 95000.00m,
                        Material = "Hierro y Madera de Pino Encerada",
                        Dimensiones = "150 x 40 x 60 cm",
                        Colores = "Wengue, Negro, Cedro",
                        Fotos = new List<FotoProducto>
                        {
                            new FotoProducto { RutaRelativa = "/images/productos/rack_industrial.jpg" }
                        }
                    }
                };

                await contexto.Productos.AddRangeAsync(productosSemilla);
                await contexto.SaveChangesAsync();
            }
        }
    }
}
