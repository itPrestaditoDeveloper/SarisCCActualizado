using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteSubCategoriaSolucionController : Controller
    {
        private readonly IncidenteTipoIncidenteSolucionService _subCategoriaResolucion;
        private readonly IncidenteCategoriaResolucionService _incidenteCategoriaResolucion;
        public IncidenteSubCategoriaSolucionController(IncidenteTipoIncidenteSolucionService subCategoriaResolucion, IncidenteCategoriaResolucionService incidenteCategoriaResolucion)
        {
            _subCategoriaResolucion = subCategoriaResolucion;
            _incidenteCategoriaResolucion = incidenteCategoriaResolucion;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoriaResolucion.Listar")]
        public IActionResult BandejaSubCategoriaSolucion() => View();

        public async Task<JsonResult> ListadoTiposIncidenteSolucion()
        {
            var listado = await _subCategoriaResolucion.ListadoAsync();
            return Json(listado);
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoriaResolucion.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_SubCategoriaResolucion.Editar")]
        [HttpGet("EdInsertarIncidenteSubCategoriaSolucionModal")]
        public async Task<IActionResult> EdInsertarIncidenteSubCategoriaSolucionModal([FromQuery] int fiid = 0)
        {
            ViewBag.ListadoCategorias = (await _incidenteCategoriaResolucion.ListadoAsync()).Select(a => new SelectListItem {Value = a.fiIDCategoriaResolucion.ToString(), Text = a.fcNombreCategoria }).ToList();
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteSubCategoriaSolucionModal", new TipoIncidenteSolucionModel());

            var model = await _subCategoriaResolucion.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteSubCategoriaSolucionModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] TipoIncidenteSolucionModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDTipoIncidenteSolucion > 0)
                ? await _subCategoriaResolucion.ActualizarAsync(model, fiIDUsuario)
                : await _subCategoriaResolucion.InsertarAsync(model, fiIDUsuario);
            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoriaResolucion.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarTipoIncidenteSolucion(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _subCategoriaResolucion.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }

    }
}
