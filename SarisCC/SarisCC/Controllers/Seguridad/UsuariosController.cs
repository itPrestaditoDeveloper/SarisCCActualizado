using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Administracion;
using SarisCC.Programacion.Servicios.Seguridad;
using System.Security.Claims;

namespace SarisCC.Controllers.Seguridad
{
    public class UsuariosController : Controller
    {
        private readonly UsuariosService _usuario;
        private readonly RolesService _roles;
        private readonly UsuarioAreasService _areas;
        private readonly UsuariosPuestoService _usuariosPuesto;

        public UsuariosController(UsuariosService svc, RolesService rolesService, UsuarioAreasService areas, UsuariosPuestoService usuariosPuesto)
        {
            _usuario = svc;
            _roles = rolesService;
            _areas = areas;
            _usuariosPuesto = usuariosPuesto;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult BandejaUsuarios() => View();

        [HttpGet]
        public async Task<JsonResult> ListadoUsuarios() =>
            Json(await _usuario.ListadoAsync());

        [HttpGet("EdInsertarUsuarioModal")]
        public async Task<IActionResult> EdInsertarUsuarioModal([FromQuery] int fiId)
        {
            ViewBag.ListaRoles = (await _roles.ListadoAsync()).Select(a => new SelectListItem { Value = a.fcIdRol, Text = a.fcNombreRol }).ToList();
            ViewBag.ListaAreas = (await _areas.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIdArea.ToString(), Text = a.fcNombreArea }).ToList();
            ViewBag.ListaPuesto = (await _usuariosPuesto.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDPuesto.ToString(), Text = a.fcNombrePuesto }).ToList();
            ViewBag.ListaUsuarios = (await _usuario.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDUsuario.ToString(), Text = a.fcPrimerNombre + " " + a.fcPrimerApellido  }).ToList();
            

            if (fiId <= 0)
                return PartialView("EdInsertarUsuarioModal", new UsuariosMaestroModel());

            var model = await _usuario.ObtenerPorIDAsync(fiId);
            if (model == null) return NotFound("Usuario no encontrado");

            return PartialView("EdInsertarUsuarioModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] UsuariosMaestroModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDUsuario > 0)
                ? await _usuario.ActualizarAsync(model, fiIDUsuario)
                : await _usuario.InsertarAsync(model, fiIDUsuario);
            return Json(resp);
        }

        [HttpPost]
        public async Task<JsonResult> CambiarPassword([FromBody] UsuariosMaestroModel model)
        {
            var usuarios = await _usuario.ObtenerPorIDAsync(model.fiIDUsuario);
            model.fcIdAspNetUser = usuarios.fcIdAspNetUser;
            var respuesta = await _usuario.CambiarContraseña(model);
            return Json(respuesta);
        }

        [HttpGet]
        public async Task<JsonResult> EliminarUsuario(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0;
            return Json(await _usuario.EliminarAsync(fiid, fiIDUsuario));
        }
        
        public async Task<JsonResult> CambiarRol([FromBody] UsuariosMaestroModel model)
        {
            int fiidUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0;
            return Json(await _usuario.Cambiar_Rol(model));
        }

    }
}
