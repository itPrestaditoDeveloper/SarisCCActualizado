using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.Programacion.Servicios.Seguridad;

namespace SarisCC.Controllers.Seguridad
{
    public class AccountController : Controller
    {
        private readonly AccountService _accountService;
        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl; // lo manda a la vista
            return View();
        }

        // POST: login de formulario
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginIngresar(string fcUsuarioCorreo, string fcPassword, bool fbRecordarme = false, string? returnUrl = null)
        {
            // haz el login
            var resp = await _accountService.LoginAsync(new UsuariosMaestroModel
            {
                fcNombreCorto = fcUsuarioCorreo,
                fcPassword = fcPassword,
                fbRecordarme = fbRecordarme
            });

            if (!(resp?.fbSucces ?? false))
            {
                // error -> vuelve al login con mensaje
                ModelState.AddModelError(string.Empty, resp?.fcMensaje ?? "No se pudo iniciar sesión.");
                ViewData["ReturnUrl"] = returnUrl;
                return View("Login");
            }

            // éxito -> redirige
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            // ruta por defecto de tu app
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string? returnUrl = null)
        {
            await _accountService.LogoutAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(Login));
        }

        public IActionResult Denegado(string? returnUrl = null)
        {
            //return LocalRedirect(returnUrl); // para que lo redirija a la vista en la que estaba
            return View();
        }

    }
}















