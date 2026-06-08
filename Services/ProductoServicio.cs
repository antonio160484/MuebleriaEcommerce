using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MuebleriaEcommerce.Data;
using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Services
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly ContextoMuebleria _contexto;
        private readonly IWebHostEnvironment _env;

        public ProductoServicio(ContextoMuebleria contexto, IWebHostEnvironment env)
        {
            _contexto = contexto;
            _env = env;
        }

        public async Task<IEnumerable<Producto>> ObtenerTodosAsync(string? buscar = null, string? material = null)
        {
            IQueryable<Producto> consulta = _contexto.Productos.Include(p => p.Fotos);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim().ToLower();
                consulta = consulta.Where(p => p.Titulo.ToLower().Contains(buscar) || 
                                               p.Descripcion.ToLower().Contains(buscar));
            }

            if (!string.IsNullOrWhiteSpace(material))
            {
                consulta = consulta.Where(p => p.Material == material);
            }

            return await consulta.ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Productos
                .Include(p => p.Fotos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CrearAsync(Producto producto, List<IFormFile> fotos)
        {
            _contexto.Productos.Add(producto);

            if (fotos != null && fotos.Count > 0)
            {
                var rutaCarpeta = Path.Combine(_env.WebRootPath, "images", "productos");
                if (!Directory.Exists(rutaCarpeta))
                {
                    Directory.CreateDirectory(rutaCarpeta);
                }

                foreach (var foto in fotos)
                {
                    if (foto.Length > 0)
                    {
                        var nombreUnico = Guid.NewGuid().ToString() + "_" + Path.GetFileName(foto.FileName);
                        var rutaFisica = Path.Combine(rutaCarpeta, nombreUnico);

                        using (var stream = new FileStream(rutaFisica, FileMode.Create))
                        {
                            await foto.CopyToAsync(stream);
                        }

                        producto.Fotos.Add(new FotoProducto
                        {
                            RutaRelativa = "/images/productos/" + nombreUnico
                        });
                    }
                }
            }

            await _contexto.SaveChangesAsync();
        }

        public async Task EditarAsync(Producto producto, List<IFormFile>? nuevasFotos, List<int>? fotosAEliminar)
        {
            // Cargar producto existente para actualizar
            var productoExistente = await _contexto.Productos
                .Include(p => p.Fotos)
                .FirstOrDefaultAsync(p => p.Id == producto.Id);

            if (productoExistente == null)
            {
                throw new Exception("Producto no encontrado.");
            }

            // Actualizar propiedades
            productoExistente.Titulo = producto.Titulo;
            productoExistente.Descripcion = producto.Descripcion;
            productoExistente.Precio = producto.Precio;
            productoExistente.Material = producto.Material;
            productoExistente.Dimensiones = producto.Dimensiones;
            productoExistente.Colores = producto.Colores;

            // 1. Eliminar fotos indicadas
            if (fotosAEliminar != null && fotosAEliminar.Any())
            {
                var fotosBorradas = productoExistente.Fotos.Where(f => fotosAEliminar.Contains(f.Id)).ToList();
                foreach (var foto in fotosBorradas)
                {
                    // Eliminar archivo físico
                    var rutaFisica = Path.Combine(_env.WebRootPath, foto.RutaRelativa.TrimStart('/'));
                    if (File.Exists(rutaFisica))
                    {
                        try
                        {
                            File.Delete(rutaFisica);
                        }
                        catch
                        {
                            // Ignorar si el archivo está bloqueado temporalmente, pero registrar de ser necesario
                        }
                    }
                    _contexto.FotosProductos.Remove(foto);
                }
            }

            // 2. Agregar nuevas fotos
            if (nuevasFotos != null && nuevasFotos.Any())
            {
                var rutaCarpeta = Path.Combine(_env.WebRootPath, "images", "productos");
                foreach (var foto in nuevasFotos)
                {
                    if (foto.Length > 0)
                    {
                        var nombreUnico = Guid.NewGuid().ToString() + "_" + Path.GetFileName(foto.FileName);
                        var rutaFisica = Path.Combine(rutaCarpeta, nombreUnico);

                        using (var stream = new FileStream(rutaFisica, FileMode.Create))
                        {
                            await foto.CopyToAsync(stream);
                        }

                        productoExistente.Fotos.Add(new FotoProducto
                        {
                            RutaRelativa = "/images/productos/" + nombreUnico
                        });
                    }
                }
            }

            _contexto.Productos.Update(productoExistente);
            await _contexto.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _contexto.Productos
                .Include(p => p.Fotos)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto != null)
            {
                // Eliminar fotos físicas del disco
                foreach (var foto in producto.Fotos)
                {
                    var rutaFisica = Path.Combine(_env.WebRootPath, foto.RutaRelativa.TrimStart('/'));
                    if (File.Exists(rutaFisica))
                    {
                        try
                        {
                            File.Delete(rutaFisica);
                        }
                        catch
                        {
                            // Ignorar errores al borrar el archivo físico
                        }
                    }
                }

                _contexto.Productos.Remove(producto);
                await _contexto.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<string>> ObtenerMaterialesAsync()
        {
            return await _contexto.Productos
                .Select(p => p.Material)
                .Distinct()
                .ToListAsync();
        }
    }
}
