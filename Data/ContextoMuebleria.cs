using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Data
{
    public class ContextoMuebleria : IdentityDbContext<UsuarioAplicacion>
    {
        public ContextoMuebleria(DbContextOptions<ContextoMuebleria> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<FotoProducto> FotosProductos { get; set; }
        public DbSet<Carrito> Carritos { get; set; }
        public DbSet<ItemCarrito> ItemsCarritos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuraciones adicionales y relaciones si son necesarias

            // Tabla Producto
            builder.Entity<Producto>()
                .ToTable("Productos");

            // Tabla FotoProducto
            builder.Entity<FotoProducto>()
                .ToTable("FotosProductos")
                .HasOne(f => f.Producto)
                .WithMany(p => p.Fotos)
                .HasForeignKey(f => f.ProductoId)
                .OnDelete(DeleteBehavior.Cascade); // Si se borra un producto, se borran sus fotos de la BD

            // Tabla Carrito
            builder.Entity<Carrito>()
                .ToTable("Carritos");

            // Tabla ItemCarrito
            builder.Entity<ItemCarrito>()
                .ToTable("ItemsCarritos")
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict); // Evitar cascada cíclica

            builder.Entity<ItemCarrito>()
                .HasOne(i => i.Carrito)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CarritoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
