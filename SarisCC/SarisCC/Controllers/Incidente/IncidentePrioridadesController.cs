using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidentePrioridadesController : Controller
    {
        private readonly IncidentePrioridadService _incidentePrioridad;
        public IncidentePrioridadesController(IncidentePrioridadService incidentePrioridad)
        {
            _incidentePrioridad = incidentePrioridad;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Prioridad.Listar")]
        public IActionResult BandejaIncidentePrioridad() => View();

        public async Task<JsonResult> ListadoPrioridades()
        {
            var listado = await _incidentePrioridad.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Prioridad.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Prioridad.Editar")]
        [HttpGet("EdInsertarIncidentePrioridadModal")]
        public async Task<IActionResult> EdInsertarIncidentePrioridadModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidentePrioridadModal", new IncidentePrioridadModel());

            var model = await _incidentePrioridad.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidentePrioridadModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidentePrioridadModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDPrioridad > 0)
                resp = await _incidentePrioridad.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidentePrioridad.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Prioridad.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarPrioridad(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidentePrioridad.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }

    }
}
