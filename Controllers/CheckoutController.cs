using Microsoft.AspNetCore.Mvc;
using MuebleriaEcommerce.Models;
using MuebleriaEcommerce.Services;
using System.Text;
using System.Web;

namespace MuebleriaEcommerce.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ICarritoServicio _carritoServicio;
        private readonly IConfiguration _configuration;

        public CheckoutController(ICarritoServicio carritoServicio, IConfiguration configuration)
        {
            _carritoServicio = carritoServicio;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _carritoServicio.ObtenerItemsAsync();
            if (!items.Any())
            {
                TempData["ErrorCarrito"] = "Tu carrito está vacío. Agrega algún mueble antes de proceder al pago.";
                return RedirectToAction("Index", "Carrito");
            }

            // Crear el ViewModel con teléfono de usuario si está autenticado
            var modelo = new CheckoutViewModel();
            if (User.Identity?.IsAuthenticated == true)
            {
                // Podríamos buscar el teléfono del usuario en la base de datos si quisiéramos, pero
                // para mantenerlo sencillo, lo dejamos listo para completar.
            }

            ViewBag.Items = items;
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Procesar(CheckoutViewModel modelo)
        {
            var items = (await _carritoServicio.ObtenerItemsAsync()).ToList();
            if (!items.Any())
            {
                TempData["ErrorCarrito"] = "Tu carrito está vacío.";
                return RedirectToAction("Index", "Carrito");
            }

            // Validar condicionalmente si es Envío a domicilio
            if (modelo.MetodoEntrega == "Envio")
            {
                if (string.IsNullOrWhiteSpace(modelo.Direccion))
                {
                    ModelState.AddModelError("Direccion", "La dirección es obligatoria cuando selecciona envío a domicilio.");
                }
                if (string.IsNullOrWhiteSpace(modelo.Ciudad))
                {
                    ModelState.AddModelError("Ciudad", "La localidad/ciudad es obligatoria cuando selecciona envío a domicilio.");
                }
                if (string.IsNullOrWhiteSpace(modelo.CodigoPostal))
                {
                    ModelState.AddModelError("CodigoPostal", "El código postal es obligatorio cuando selecciona envío a domicilio.");
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Items = items;
                return View("Index", modelo);
            }

            // 1. Construir el resumen del pedido para WhatsApp con formato estético
            var sb = new StringBuilder();
            sb.AppendLine("🛋️ *NUEVO PEDIDO - MUEBLERÍA* 🛋️");
            sb.AppendLine("===============================");
            sb.AppendLine($"👤 *Cliente:* {modelo.NombreCompleto}");
            sb.AppendLine($"📞 *Teléfono:* {modelo.Telefono}");
            sb.AppendLine($"🚚 *Método de Entrega:* {(modelo.MetodoEntrega == "Retiro" ? "Retiro por sucursal" : "Envío a domicilio")}");

            if (modelo.MetodoEntrega == "Envio")
            {
                sb.AppendLine($"📍 *Dirección:* {modelo.Direccion}");
                sb.AppendLine($"🏙️ *Localidad:* {modelo.Ciudad}");
                sb.AppendLine($"📮 *Código Postal:* {modelo.CodigoPostal}");
            }

            if (!string.IsNullOrWhiteSpace(modelo.Notas))
            {
                sb.AppendLine($"📝 *Notas:* {modelo.Notas}");
            }

            sb.AppendLine();
            sb.AppendLine("🛒 *Detalle de Productos:*");
            sb.AppendLine("-------------------------------");

            decimal total = 0;
            foreach (var item in items)
            {
                var subtotal = item.Producto!.Precio * item.Cantidad;
                total += subtotal;
                sb.AppendLine($"- {item.Cantidad}x {item.Producto.Titulo}");
                sb.AppendLine($"  Precio Unit: ${item.Producto.Precio:N2} | Subtotal: ${subtotal:N2}");
            }

            sb.AppendLine("-------------------------------");
            sb.AppendLine($"💰 *TOTAL A PAGAR: ${total:N2}*");
            sb.AppendLine("===============================");
            sb.AppendLine("💬 _Por favor, envíame este mensaje para confirmar tu pedido y acordar el método de pago (transferencia/efectivo)._");

            // 2. Codificar mensaje para la URL
            var mensajeCodificado = HttpUtility.UrlEncode(sb.ToString());

            // 3. Obtener el número del administrador
            var numeroAdmin = _configuration["WhatsAppSettings:AdminPhone"] ?? "5491112345678";

            // Limpiar los caracteres que no sean números del teléfono del admin
            numeroAdmin = new string(numeroAdmin.Where(char.IsDigit).ToArray());

            var urlWhatsApp = $"https://wa.me/{numeroAdmin}?text={mensajeCodificado}";

            // 4. Limpiar el carrito de compras (ya sea de la BD o de las Cookies de sesión)
            await _carritoServicio.LimpiarCarritoAsync();

            // 5. Redirigir directamente a WhatsApp
            return Redirect(urlWhatsApp);
        }
    }
}
