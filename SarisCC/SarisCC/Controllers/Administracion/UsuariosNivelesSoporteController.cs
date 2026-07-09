using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.Programacion.Servicios.Administracion;
using System.Security.Claims;

namespace SarisCC.Controllers.Administracion
{
    public class UsuariosNivelesSoporteController : Controller
    {
        private readonly UsuariosNivelesSoporteService _niveles;
        public UsuariosNivelesSoporteController(UsuariosNivelesSoporteService niveles)
        {
            _niveles = niveles;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:NivelSoporte.Listar")]
        // Vista de bandeja
        public IActionResult BandejaUsuariosNivelesSoporte() => View();

        // Listado para DataTable
        public async Task<JsonResult> ListadoUsuariosNivelesSoporte() =>
            Json(await _niveles.ListadoAsync());


        // Modal Crear/Editar
        //[Authorize(Policy = "Permiso:NivelSoporte.Crear")]
        //[Authorize(Policy = "Permiso:NivelSoporte.Editar")]
        [HttpGet("EdInsertarUsuariosNivelesSoporteModal")]
        public async Task<IActionResult> EdInsertarUsuariosNivelesSoporteModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarUsuariosNivelesSoporteModal", new UsuariosNivelesSoporteModel());

            var model = await _niveles.ObtenerPorIDAsync(fiid);
            return PartialView("EdInsertarUsuariosNivelesSoporteModal", model);
        }

        // Guardar (Insertar / Actualizar)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] UsuariosNivelesSoporteModel model)
        {
            // TODO: reemplazar por el ID real desde Claims/Sesión
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = (model?.fiIDNivel ?? 0) > 0
                ? await _niveles.ActualizarAsync(model!, fiIDUsuarioAccion)
                : await _niveles.InsertarAsync(model!, fiIDUsuarioAccion);

            return Json(resp);
        }
        //[Authorize(Policy = "Permiso:NivelSoporte.Eliminar")]
        // Eliminar
        [HttpGet]
        public async Task<JsonResult> EliminarUsuariosNivelesSoporte(int fiid)
        {
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025; // TODO: tomar de Claims/Sesión
            return Json(await _niveles.EliminarAsync(fiid, fiIDUsuarioAccion));
        }

    }
}
