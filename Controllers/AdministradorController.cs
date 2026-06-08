using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MuebleriaEcommerce.Models;
using MuebleriaEcommerce.Services;

namespace MuebleriaEcommerce.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdministradorController : Controller
    {
        private readonly IProductoServicio _productoServicio;

        public AdministradorController(IProductoServicio productoServicio)
        {
            _productoServicio = productoServicio;
        }

        // Listado de productos para administración
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var productos = await _productoServicio.ObtenerTodosAsync();
            return View(productos);
        }

        // Pantalla de creación
        [HttpGet]
        public IActionResult Crear()
        {
            CargarColoresEnViewBag(null);
            return View(new Producto());
        }

        // Procesar creación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto, List<IFormFile> fotos, List<string> coloresSeleccionados, string? colorPersonalizado)
        {
            // Combinar colores predefinidos con el personalizado
            producto.Colores = ProcesarColores(coloresSeleccionados, colorPersonalizado);

            // Validar que se haya subido al menos una foto al crear un producto
            if (fotos == null || !fotos.Any(f => f.Length > 0))
            {
                ModelState.AddModelError("Fotos", "Debe subir al menos una imagen para el mueble.");
            }

            if (ModelState.IsValid)
            {
                await _productoServicio.CrearAsync(producto, fotos!);
                return RedirectToAction(nameof(Index));
            }

            CargarColoresEnViewBag(coloresSeleccionados);
            ViewBag.ColorPersonalizado = colorPersonalizado;
            return View(producto);
        }

        // Pantalla de edición
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var producto = await _productoServicio.ObtenerPorIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            // Desglosar la cadena de colores de la base de datos
            var listaColores = producto.Colores.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                .Select(c => c.Trim())
                                                .ToList();

            var predefinidosDisponibles = Enum.GetNames(typeof(ColorPredefinido)).ToList();
            var seleccionadosPredefinidos = listaColores.Where(c => predefinidosDisponibles.Contains(c)).ToList();
            var personalizados = listaColores.Where(c => !predefinidosDisponibles.Contains(c)).FirstOrDefault();

            CargarColoresEnViewBag(seleccionadosPredefinidos);
            ViewBag.ColorPersonalizado = personalizados;

            return View(producto);
        }

        // Procesar edición
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Producto producto, List<IFormFile>? nuevasFotos, List<int>? fotosAEliminar, List<string> coloresSeleccionados, string? colorPersonalizado)
        {
            producto.Colores = ProcesarColores(coloresSeleccionados, colorPersonalizado);

            if (ModelState.IsValid)
            {
                try
                {
                    await _productoServicio.EditarAsync(producto, nuevasFotos, fotosAEliminar);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ocurrió un error al editar: {ex.Message}");
                }
            }

            // Recargar datos si hay error de validación
            CargarColoresEnViewBag(coloresSeleccionados);
            ViewBag.ColorPersonalizado = colorPersonalizado;

            // Recargar fotos existentes del producto para mostrar en la vista
            var prodConFotos = await _productoServicio.ObtenerPorIdAsync(producto.Id);
            if (prodConFotos != null)
            {
                producto.Fotos = prodConFotos.Fotos;
            }

            return View(producto);
        }

        // Pantalla de confirmación de borrado
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _productoServicio.ObtenerPorIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // Procesar borrado
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            await _productoServicio.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        #region Helpers

        private void CargarColoresEnViewBag(List<string>? seleccionados)
        {
            var todosLosColores = Enum.GetNames(typeof(ColorPredefinido)).ToList();
            ViewBag.ColoresPredefinidos = todosLosColores;
            ViewBag.ColoresSeleccionados = seleccionados ?? new List<string>();
        }

        private string ProcesarColores(List<string> seleccionados, string? personalizado)
        {
            var lista = new List<string>();
            if (seleccionados != null && seleccionados.Any())
            {
                lista.AddRange(seleccionados);
            }
            if (!string.IsNullOrWhiteSpace(personalizado))
            {
                lista.Add(personalizado.Trim());
            }
            return string.Join(", ", lista);
        }

        #endregion
    }
}
