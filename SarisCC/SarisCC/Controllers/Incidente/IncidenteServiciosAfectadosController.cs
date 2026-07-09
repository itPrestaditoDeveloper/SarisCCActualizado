using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteServiciosAfectadosController : Controller
    {
        private readonly IncidenteServiciosAfectadosService _incidenteServiciosAfectados;
        public IncidenteServiciosAfectadosController(IncidenteServiciosAfectadosService incidenteServiciosAfectados)
        {
            _incidenteServiciosAfectados = incidenteServiciosAfectados;
        }
        
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_ServiciosAfectados.Listar")]
        public IActionResult BandejaServiciosAfectados() => View();

        public async Task<JsonResult> ListadoServiciosAfectados()
        {
            var listado = await _incidenteServiciosAfectados.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_ServiciosAfectados.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_ServiciosAfectados.Editar")]
        [HttpGet("EdInsertarServiciosAfectadosModal")]
        public async Task<IActionResult> EdInsertarServiciosAfectadosModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarServiciosAfectadosModal", new ServiciosAfectadosModel());

            var model = await _incidenteServiciosAfectados.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarServiciosAfectadosModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] ServiciosAfectadosModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDServicioAfectado > 0)
                resp = await _incidenteServiciosAfectados.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidenteServiciosAfectados.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_ServiciosAfectados.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarServicioAfectado(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteServiciosAfectados.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }

    }
}
