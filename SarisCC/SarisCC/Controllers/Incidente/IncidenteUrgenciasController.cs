using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteUrgenciasController : Controller
    {
        private readonly IncidenteUrgenciaService _incidenteUrgencia;
        public IncidenteUrgenciasController(IncidenteUrgenciaService incidenteUrgencia)
        {
            _incidenteUrgencia = incidenteUrgencia;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Urgencia.Listar")]
        public IActionResult BandejaIncidenteUrgencia() => View();

        public async Task<JsonResult> ListadoUrgencias()
        {
            var listado = await _incidenteUrgencia.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Urgencia.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Urgencia.Editar")]
        [HttpGet("EdInsertarIncidenteUrgenciaModal")]
        public async Task<IActionResult> EdInsertarIncidenteUrgenciaModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteUrgenciaModal", new IncidenteUrgenciaModel());

            var model = await _incidenteUrgencia.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteUrgenciaModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteUrgenciaModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDUrgencia > 0)
                resp = await _incidenteUrgencia.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidenteUrgencia.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Urgencia.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarUrgencia(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteUrgencia.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
