using Microsoft.AspNetCore.Mvc;
using MuebleriaEcommerce.Models;
using MuebleriaEcommerce.Services;
using System.Diagnostics;

namespace MuebleriaEcommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductoServicio _productoServicio;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IProductoServicio productoServicio, ILogger<HomeController> logger)
        {
            _productoServicio = productoServicio;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar, string? material)
        {
            var productos = await _productoServicio.ObtenerTodosAsync(buscar, material);
            var materiales = await _productoServicio.ObtenerMaterialesAsync();

            ViewData["buscar"] = buscar;
            ViewData["materialSeleccionado"] = material;
            ViewData["Materiales"] = materiales;

            return View(productos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var producto = await _productoServicio.ObtenerPorIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
