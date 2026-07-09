using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.Programacion.Servicios.Administracion;
using System.Security.Claims;

namespace SarisCC.Controllers.Administracion
{
    public class UsuarioAreasController : Controller
    {
        private readonly UsuarioAreasService _areas;
        private readonly GerenciaService _gerencia;
        private readonly UsuariosMaestroService _usuarios;

        public UsuarioAreasController(
            UsuarioAreasService areas,
            GerenciaService gerencia,
            UsuariosMaestroService usuarios)
        {
            _areas = areas;
            _gerencia = gerencia;
            _usuarios = usuarios;
        }
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = "Permiso:Areas.Listar")]
        public IActionResult BandejaUsuarioAreas() => View();

        // Listado para DataTable
        public async Task<JsonResult> ListadoUsuarioAreas() =>
            Json(await _areas.ListadoAsync());

        //[Authorize(Policy = "Permiso:Areas.Listar")]
        //[Authorize(Policy = "Permiso:Areas.Listar")]
        // Modal Crear/Editar
        [HttpGet("EdInsertarUsuarioAreaModal")]
        public async Task<IActionResult> EdInsertarUsuarioAreaModal([FromQuery] int fiid = 0)
        {
            // Cargar combos
            try
            {
                var gerencias = await _gerencia.ListadoGerencia();
                ViewBag.ListadoGerencias = gerencias?
                    .Select(g => new SelectListItem { Value = g.fiIDGerencia.ToString(), Text = g.fcNombreGerencia })
                    .ToList();

                var usuarios = await _usuarios.ListadoAsync();
                ViewBag.ListadoUsuariosResponsables = usuarios?
                    .Select(u => new SelectListItem { Value = u.fiIDUsuario.ToString(), Text = u.fcNombreCorto })
                    .ToList();
            }
            catch
            {
                // Si falla alguno de los listados, dejamos los ViewBag nulos y la vista
                // puede mostrar el input numérico como fallback (si así lo implementas).
            }

            if (fiid <= 0)
                return PartialView("EdInsertarUsuarioAreaModal", new AreasModel());

            var model = await _areas.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");

            return PartialView("EdInsertarUsuarioAreaModal", model);
        }

        // Guardar (Insertar/Actualizar)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] AreasModel model)
        {
            // Obtén el usuario real desde claims/sesión cuando lo tengas listo
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = (model?.fiIdArea ?? 0) > 0
                ? await _areas.ActualizarAsync(model!, fiIDUsuarioAccion)
                : await _areas.InsertarAsync(model!, fiIDUsuarioAccion);

            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Areas.Eliminar")]
        // Eliminar
        [HttpGet]
        public async Task<JsonResult> EliminarUsuarioArea(int fiid)
        {
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            return Json(await _areas.EliminarAsync(fiid, fiIDUsuarioAccion));
        }

    }
}
