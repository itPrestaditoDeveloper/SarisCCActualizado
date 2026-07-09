using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class TiposBitacoraController : Controller
    {
        private readonly IncidenteTipoBitacoraService _incidenteTipoBitacora;
        public TiposBitacoraController(IncidenteTipoBitacoraService serv)
        {
            _incidenteTipoBitacora = serv;
        }
        public IActionResult Index()
        {
            return View();
        }
        //[Authorize(Policy = "Permiso:Incidente_TipoBitacora.Listar")]
        public IActionResult BandejaTipoBitacora() => View();

        public async Task<JsonResult> ListadoTiposBitacora()
        {
            var listado = await _incidenteTipoBitacora.ListadoAsync();
            return Json(listado);
        }

        //[Authorize(Policy = "Permiso:Incidente_TipoBitacora.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_TipoBitacora.Editar")]
        [HttpGet("EdInsertarIncidenteTipoBitacoraModal")]
        public async Task<IActionResult> EdInsertarIncidenteTipoBitacoraModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteTipoBitacoraModal", new TipoBitacoraModel());

            var model = await _incidenteTipoBitacora.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteTipoBitacoraModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] TipoBitacoraModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDTipoBitacora > 0)
                ? await _incidenteTipoBitacora.ActualizarAsync(model, fiIDUsuario)
                : await _incidenteTipoBitacora.InsertarAsync(model, fiIDUsuario);
            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Incidente_TipoBitacora.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarTipoBitacora(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidenteTipoBitacora.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
