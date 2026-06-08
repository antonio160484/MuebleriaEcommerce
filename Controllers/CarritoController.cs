using Microsoft.AspNetCore.Mvc;
using MuebleriaEcommerce.Services;

namespace MuebleriaEcommerce.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ICarritoServicio _carritoServicio;

        public CarritoController(ICarritoServicio carritoServicio)
        {
            _carritoServicio = carritoServicio;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _carritoServicio.ObtenerItemsAsync();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int productoId, int cantidad = 1)
        {
            if (cantidad < 1) cantidad = 1;
            await _carritoServicio.AgregarItemAsync(productoId, cantidad);
            
            // Redirige al carrito de compras
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarCantidad(int productoId, int cantidad)
        {
            await _carritoServicio.ActualizarCantidadAsync(productoId, cantidad);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int productoId)
        {
            await _carritoServicio.EliminarItemAsync(productoId);
            return RedirectToAction("Index");
        }
    }
}
