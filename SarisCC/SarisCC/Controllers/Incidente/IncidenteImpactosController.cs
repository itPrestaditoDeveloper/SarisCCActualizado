using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteImpactosController : Controller
    {
        private readonly IncidenteImpactoService _incidenteImpacto;
        public IncidenteImpactosController(IncidenteImpactoService incidenteImpacto)
        {
            _incidenteImpacto = incidenteImpacto;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Impacto.Listar")]
        public IActionResult BandejaIncidenteImpacto() => View();

        public async Task<JsonResult> ListadoImpactos()
        {
            var listado = await _incidenteImpacto.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear / editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Impacto.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Impacto.Editar")]
        [HttpGet("EdInsertarImpactoIncidenteModal")]
        public async Task<IActionResult> EdInsertarImpactoIncidenteModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarImpactoIncidenteModal", new IncidenteImpactoModel());

            var model = await _incidenteImpacto.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarImpactoIncidenteModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteImpactoModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDImpacto > 0)
                resp = await _incidenteImpacto.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidenteImpacto.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Impacto.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarImpacto(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteImpacto.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }


    }
}
