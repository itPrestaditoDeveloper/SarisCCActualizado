using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteEstadosController : Controller
    {
        private readonly IncidenteEstadoService _incidenteEstado;
        public IncidenteEstadosController(IncidenteEstadoService incidenteEstado)
        {
            _incidenteEstado = incidenteEstado;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Estados.Listar")]
        public IActionResult BandejaIncidenteEstado() => View();

        public async Task<JsonResult> ListadoEstados()
        {
            var listado = await _incidenteEstado.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Estados.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Estados.Editar")]
        [HttpGet("EdInsertarIncidenteEstadoModal")]
        public async Task<IActionResult> EdInsertarIncidenteEstadoModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteEstadoModal", new IncidenteEstadosModel());

            var model = await _incidenteEstado.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteEstadoModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteEstadosModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDEstado > 0)
                resp = await _incidenteEstado.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidenteEstado.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Estados.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarEstado(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteEstado.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
