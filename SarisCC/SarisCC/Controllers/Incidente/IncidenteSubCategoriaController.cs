using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteSubCategoriaController : Controller
    {
        private readonly IncidenteTipoIncidenteService _incidenteTipoIncidenteService;
        private readonly IncidenteCategoriaService _incidenteCategoria;
        public IncidenteSubCategoriaController(IncidenteTipoIncidenteService incidenteTipoIncidenteService, IncidenteCategoriaService incidenteCategoria)
        {
            _incidenteTipoIncidenteService = incidenteTipoIncidenteService;
            _incidenteCategoria = incidenteCategoria;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoria.Listar")]
        public IActionResult BandejaSubCategoriaIncidente() => View();

        public async Task<JsonResult> ListadoTiposIncidente()
        {
            var listado = await _incidenteTipoIncidenteService.ListadoAsync();
            return Json(listado);
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoria.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_SubCategoria.Editar")]
        [HttpGet("EdInsertarSubCategoriaIncidenteModal")]
        public async Task<IActionResult> EdInsertarSubCategoriaIncidenteModal([FromQuery] int fiid = 0)
        {
            ViewBag.ListadoCategoria = (await _incidenteCategoria.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDCategoria.ToString(), Text = a.fcNombreCategoria }).ToList();
            if (fiid <= 0)
                return PartialView("EdInsertarSubCategoriaIncidenteModal", new TipoIncidenteModel());

            var model = await _incidenteTipoIncidenteService.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarSubCategoriaIncidenteModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] TipoIncidenteModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDTipoIncidente > 0)
                ? await _incidenteTipoIncidenteService.ActualizarAsync(model, fiIDUsuario)
                : await _incidenteTipoIncidenteService.InsertarAsync(model, fiIDUsuario);
            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Incidente_SubCategoria.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarTipoIncidente(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteTipoIncidenteService.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
