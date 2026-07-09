using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class MotivosEstadoController : Controller
    {
        private readonly IncidenteMotivoEstadoService _motivos;
        public MotivosEstadoController(IncidenteMotivoEstadoService motivos)
        {
            _motivos = motivos;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_MotivoEstado.Listar")]
        public IActionResult BandejaMotivoEstado() => View();

        public async Task<JsonResult> ListadoMotivosEstado()
        {
            var listado = await _motivos.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_MotivoEstado.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_MotivoEstado.Editar")]
        [HttpGet("EdInsertarIncidenteMotivoEstadoModal")]
        public async Task<IActionResult> EdInsertarIncidenteMotivoEstadoModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteMotivoEstadoModal", new IncidenteMotivosEstadosModel());

            var model = await _motivos.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteMotivoEstadoModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteMotivosEstadosModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDMotivo > 0)
                resp = await _motivos.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _motivos.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_MotivoEstado.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarMotivoEstado(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _motivos.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }

    }
}
