using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MuebleriaEcommerce.Models;
using MuebleriaEcommerce.Services;

namespace MuebleriaEcommerce.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UserManager<UsuarioAplicacion> _userManager;
        private readonly SignInManager<UsuarioAplicacion> _signInManager;
        private readonly ICarritoServicio _carritoServicio;

        public CuentaController(
            UserManager<UsuarioAplicacion> userManager,
            SignInManager<UsuarioAplicacion> signInManager,
            ICarritoServicio carritoServicio)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _carritoServicio = carritoServicio;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                var usuario = new UsuarioAplicacion
                {
                    UserName = modelo.Email,
                    Email = modelo.Email,
                    PhoneNumber = modelo.Telefono
                };

                var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
                if (resultado.Succeeded)
                {
                    // Asignar rol Cliente por defecto
                    await _userManager.AddToRoleAsync(usuario, "Cliente");

                    // Iniciar sesión automáticamente
                    await _signInManager.SignInAsync(usuario, isPersistent: false);

                    // Fusionar carrito temporal si existía
                    await _carritoServicio.FusionarCarritoInvitadoAsync(usuario.Id);

                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(modelo);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var resultado = await _signInManager.PasswordSignInAsync(modelo.Email, modelo.Password, modelo.Recordarme, lockoutOnFailure: false);
                if (resultado.Succeeded)
                {
                    var usuario = await _userManager.FindByEmailAsync(modelo.Email);
                    if (usuario != null)
                    {
                        // Fusionar carrito temporal si existía
                        await _carritoServicio.FusionarCarritoInvitadoAsync(usuario.Id);
                    }

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Credenciales incorrectas. Verifique su correo y contraseña.");
            }
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}
