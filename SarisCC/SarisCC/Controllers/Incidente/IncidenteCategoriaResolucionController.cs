using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteCategoriaResolucionController : Controller
    {
        private readonly IncidenteCategoriaResolucionService _IncidenteCategoriaResolucion;
        public IncidenteCategoriaResolucionController(IncidenteCategoriaResolucionService IncidenteCategoriaResolucion)
        {
            _IncidenteCategoriaResolucion = IncidenteCategoriaResolucion;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_CategoriaResolucion.Listar")]
        public IActionResult BandejaCategoriaResolucion() => View();

        public async Task<JsonResult> ListadoCategoriaResolucion()
        {
            var listado = await _IncidenteCategoriaResolucion.ListadoAsync();
            return Json(listado);
        }

        //[Authorize(Policy = "Permiso:Incidente_CategoriaResolucion.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_CategoriaResolucion.Editar")]
        [HttpGet("EdInsertarIncidenteCategoriaResolucionModal")]
        public async Task<IActionResult> EdInsertarIncidenteCategoriaResolucionModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteCategoriaResolucionModal", new IncidenteCategoriasResolucionModel());

            var model = await _IncidenteCategoriaResolucion.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteCategoriaResolucionModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteCategoriasResolucionModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDCategoriaResolucion > 0)
                ? await _IncidenteCategoriaResolucion.ActualizarAsync(model, fiIDUsuario)
                : await _IncidenteCategoriaResolucion.InsertarAsync(model, fiIDUsuario);
            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Incidente_CategoriaResolucion.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarCategoriaResolucion(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _IncidenteCategoriaResolucion.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
