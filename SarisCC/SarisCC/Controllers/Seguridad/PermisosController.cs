using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using SarisCC.Programacion.Servicios.Seguridad;
using System.Security.Claims;

namespace SarisCC.Controllers.Seguridad
{
    public class PermisosController : Controller
    {
        private readonly PermisosService _permisos;
        public PermisosController(PermisosService permisos)
        {
            _permisos = permisos;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Permisos.Listar")]
        public IActionResult BandejaPermisos() => View();

       
        [HttpGet]
        public async Task<JsonResult> ListadoPermisos() => Json(await _permisos.ListarAsync());

        // Modal de crear/editar
        //[Authorize(Policy = "Permiso:Permisos.Crear")]
        //[Authorize(Policy = "Permiso:Permisos.Editar")]
        [HttpGet]
        public async Task<IActionResult> EdInsertarPermisoModal([FromQuery] int id = 0)
        {
            if (id <= 0)
                return PartialView("EdInsertarPermisoModal", new PermisosModel());

            var model = await _permisos.ObtenerPorIDAsync(id);
            if (model is null) return NotFound("Permiso no encontrado");
            return PartialView("EdInsertarPermisoModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] PermisosModel model)
        {
            // Obtén el usuario real desde claims/sesión cuando lo tengas listo
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = (model?.fiIDPermiso ?? 0) > 0
                ? await _permisos.ActualizarAsync(model)
                : await _permisos.InsertarAsync(model);

            return Json(resp);
        }
        // Eliminar
        //[Authorize(Policy = "Permiso:Permisos.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarPermiso(int fiid)
        {
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            return Json(await _permisos.EliminarAsync(fiid, fiIDUsuarioAccion));
        }

    }
}
