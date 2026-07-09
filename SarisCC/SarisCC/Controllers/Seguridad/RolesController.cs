using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using SarisCC.Programacion.Servicios.Seguridad;
using System.Security.Claims;

namespace SarisCC.Controllers.Seguridad
{
    public class RolesController : Controller
    {
        private readonly RolesService _roles;
        private readonly PermisosService _permisos;
        public RolesController(RolesService roles, PermisosService permisos)
        {
            _roles = roles;
            _permisos = permisos;
        }
        public IActionResult Index()
        {
            return View();
        }
        // Bandeja (si vas a tener DataTable)
        public IActionResult BandejaRoles() => View();

        // Listado para DataTable
        [HttpGet]
        public async Task<JsonResult> ListadoRoles() => Json(await _roles.ListadoAsync());

        // Modal Crear/Editar
        [HttpGet("EdInsertarRolModal")]
        public async Task<IActionResult> EdInsertarRolModal([FromQuery] string fcid)
        {
            var listadopermisos = await _permisos.ListarAsync();
            ViewBag.ListadoPermisos = listadopermisos;//await _permisos.ListarAsync();
            if (string.IsNullOrEmpty(fcid))
                return PartialView("EdInsertarRolModal", new RolViewModel());

            var model = await _roles.ObtenerPorIDAsync(fcid);
            if (model is null) return NotFound("Registro no encontrado");

            foreach(var item in listadopermisos)
            {
                item.fbChequeado = model.flPermisos.Any(a => a.fiIDPermiso == item.fiIDPermiso);
            }

            ViewBag.ListadoPermisos = listadopermisos; //se repite para el modal de edicion 

            return PartialView("EdInsertarRolModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] RolViewModel model)
        {
            // Obtén el usuario real desde claims/sesión cuando lo tengas listo
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = string.IsNullOrEmpty(model.fcIdRol)
                ? await _roles.InsertarAsync(model!, fiIDUsuarioAccion)
                : await _roles.ActualizarAsync(model!, fiIDUsuarioAccion);

            return Json(resp);
        }

        [HttpGet] public IActionResult GestionPermisosRolModal(string fcidRol, string fcnombreRol) 
        { 
            ViewBag.fcIdRol = fcidRol; 
            ViewBag.fcNombreRol = fcnombreRol; 
            return PartialView("GestionPermisosRolModal"); 
        }

        [HttpGet]
        public async Task<JsonResult> EliminarRol(string fcId)
        {
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            return Json(await _roles.EliminarAsync(fcId));
        }

        // Obtener por ID (útil para modal edición)
        //[HttpGet]
        //public async Task<JsonResult> ObtenerRol(string id) =>
        //    Json(await _roles.ObtenerPorIDAsync(id));

        //// Crear/Actualizar
        //[HttpPost]
        //public async Task<JsonResult> CrearRol([FromBody] RolViewModel model) =>
        //    Json(await _roles.InsertarAsync(model.fcNombreRol));

        //[HttpPost]
        //public async Task<JsonResult> ActualizarRol([FromBody] RolViewModel model) =>
        //    Json(await _roles.ActualizarAsync(model.fcIdRol, model.fcNombreRol));

        //// Eliminar
        //[HttpGet]
        //public async Task<JsonResult> EliminarRol(string id) =>
        //    Json(await _roles.EliminarAsync(id));

        //// ===== Claims (Permisos por Rol) =====
        //[HttpGet]
        //public async Task<JsonResult> ListarPermisos(string idRol) =>
        //    Json(await _roles.ListarClaimsAsync(idRol));

        //[HttpPost]
        //public async Task<JsonResult> AgregarPermiso([FromBody] RolClaimViewModel model) =>
        //    Json(await _roles.AgregarClaimAsync(model.fcIdRol, model.fcTipo, model.fcValor));

        //[HttpPost]
        //public async Task<JsonResult> QuitarPermiso([FromBody] RolClaimViewModel model) =>
        //    Json(await _roles.QuitarClaimAsync(model.fcIdRol, model.fcTipo, model.fcValor));
    }
}
