using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MuebleriaEcommerce.Data;
using MuebleriaEcommerce.Models;

namespace MuebleriaEcommerce.Services
{
    public class CarritoServicio : ICarritoServicio
    {
        private readonly ContextoMuebleria _contexto;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string NombreCookie = "Carrito_Invitado";

        public CarritoServicio(ContextoMuebleria contexto, IHttpContextAccessor httpContextAccessor)
        {
            _contexto = contexto;
            _httpContextAccessor = httpContextAccessor;
        }

        // Modelo auxiliar para serialización en cookies
        private class ElementoCookie
        {
            public int ProductoId { get; set; }
            public int Cantidad { get; set; }
        }

        private string? ObtenerUsuarioId()
        {
            return _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        // Lee el carrito de la Cookie de sesión
        private List<ElementoCookie> ObtenerCarritoCookie()
        {
            var contexto = _httpContextAccessor.HttpContext;
            if (contexto == null) return new List<ElementoCookie>();

            var cookie = contexto.Request.Cookies[NombreCookie];
            if (string.IsNullOrEmpty(cookie))
            {
                return new List<ElementoCookie>();
            }

            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<List<ElementoCookie>>(cookie) ?? new List<ElementoCookie>();
            }
            catch
            {
                // Si la cookie está dañada, se limpia
                return new List<ElementoCookie>();
            }
        }

        // Guarda el carrito en la Cookie de sesión (sin expiración explícita para que expire al cerrar navegador)
        private void GuardarCarritoCookie(List<ElementoCookie> items)
        {
            var contexto = _httpContextAccessor.HttpContext;
            if (contexto == null) return;

            var opciones = new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // Poner en true en producción bajo HTTPS
                SameSite = SameSiteMode.Lax
                // Al no definir Expires, se convierte automáticamente en una Cookie de Sesión
            };

            var json = System.Text.Json.JsonSerializer.Serialize(items);
            contexto.Response.Cookies.Append(NombreCookie, json, opciones);
        }

        // Obtiene o crea el carrito en la base de datos para usuarios autenticados
        private async Task<Carrito> ObtenerOCrearCarritoDbAsync(string usuarioId)
        {
            var carrito = await _contexto.Carritos
                .Include(c => c.Items)
                .ThenInclude(i => i.Producto)
                .ThenInclude(p => p.Fotos)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);

            if (carrito == null)
            {
                carrito = new Carrito { UsuarioId = usuarioId };
                _contexto.Carritos.Add(carrito);
                await _contexto.SaveChangesAsync();
            }

            return carrito;
        }

        public async Task<IEnumerable<ItemCarrito>> ObtenerItemsAsync()
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                // Usuario autenticado: Leer de la BD
                var carrito = await ObtenerOCrearCarritoDbAsync(usuarioId);
                return carrito.Items;
            }
            else
            {
                // Usuario invitado: Leer de Cookie de sesión y poblar información del Producto desde la BD
                var elementosCookie = ObtenerCarritoCookie();
                var items = new List<ItemCarrito>();

                foreach (var elemento in elementosCookie)
                {
                    var producto = await _contexto.Productos
                        .Include(p => p.Fotos)
                        .FirstOrDefaultAsync(p => p.Id == elemento.ProductoId);

                    if (producto != null)
                    {
                        items.Add(new ItemCarrito
                        {
                            ProductoId = elemento.ProductoId,
                            Producto = producto,
                            Cantidad = elemento.Cantidad
                        });
                    }
                }

                return items;
            }
        }

        public async Task AgregarItemAsync(int productoId, int cantidad)
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                // Usuario autenticado
                var carrito = await ObtenerOCrearCarritoDbAsync(usuarioId);
                var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    item.Cantidad += cantidad;
                }
                else
                {
                    carrito.Items.Add(new ItemCarrito
                    {
                        ProductoId = productoId,
                        Cantidad = cantidad
                    });
                }

                await _contexto.SaveChangesAsync();
            }
            else
            {
                // Usuario invitado: Guardar en Cookie
                var items = ObtenerCarritoCookie();
                var item = items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    item.Cantidad += cantidad;
                }
                else
                {
                    items.Add(new ElementoCookie { ProductoId = productoId, Cantidad = cantidad });
                }

                GuardarCarritoCookie(items);
            }
        }

        public async Task ActualizarCantidadAsync(int productoId, int cantidad)
        {
            if (cantidad <= 0)
            {
                await EliminarItemAsync(productoId);
                return;
            }

            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                var carrito = await ObtenerOCrearCarritoDbAsync(usuarioId);
                var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    item.Cantidad = cantidad;
                    await _contexto.SaveChangesAsync();
                }
            }
            else
            {
                var items = ObtenerCarritoCookie();
                var item = items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    item.Cantidad = cantidad;
                    GuardarCarritoCookie(items);
                }
            }
        }

        public async Task EliminarItemAsync(int productoId)
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                var carrito = await ObtenerOCrearCarritoDbAsync(usuarioId);
                var item = carrito.Items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    _contexto.ItemsCarritos.Remove(item);
                    await _contexto.SaveChangesAsync();
                }
            }
            else
            {
                var items = ObtenerCarritoCookie();
                var item = items.FirstOrDefault(i => i.ProductoId == productoId);

                if (item != null)
                {
                    items.Remove(item);
                    GuardarCarritoCookie(items);
                }
            }
        }

        public async Task LimpiarCarritoAsync()
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                var carrito = await ObtenerOCrearCarritoDbAsync(usuarioId);
                _contexto.ItemsCarritos.RemoveRange(carrito.Items);
                await _contexto.SaveChangesAsync();
            }
            else
            {
                var contexto = _httpContextAccessor.HttpContext;
                if (contexto != null)
                {
                    contexto.Response.Cookies.Delete(NombreCookie);
                }
            }
        }

        public async Task FusionarCarritoInvitadoAsync(string usuarioId)
        {
            var elementosCookie = ObtenerCarritoCookie();

            if (elementosCookie.Any())
            {
                var carritoDb = await ObtenerOCrearCarritoDbAsync(usuarioId);

                foreach (var elemento in elementosCookie)
                {
                    var itemExistente = carritoDb.Items.FirstOrDefault(i => i.ProductoId == elemento.ProductoId);

                    if (itemExistente != null)
                    {
                        itemExistente.Cantidad += elemento.Cantidad;
                    }
                    else
                    {
                        carritoDb.Items.Add(new ItemCarrito
                        {
                            ProductoId = elemento.ProductoId,
                            Cantidad = elemento.Cantidad
                        });
                    }
                }

                await _contexto.SaveChangesAsync();

                // Eliminar la cookie después de la fusión exitosa
                var contexto = _httpContextAccessor.HttpContext;
                contexto?.Response.Cookies.Delete(NombreCookie);
            }
        }

        public async Task<int> ObtenerCantidadTotalItemsAsync()
        {
            var usuarioId = ObtenerUsuarioId();

            if (usuarioId != null)
            {
                var carrito = await _contexto.Carritos
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);
                return carrito?.Items.Sum(i => i.Cantidad) ?? 0;
            }
            else
            {
                var items = ObtenerCarritoCookie();
                return items.Sum(i => i.Cantidad);
            }
        }
    }
}
