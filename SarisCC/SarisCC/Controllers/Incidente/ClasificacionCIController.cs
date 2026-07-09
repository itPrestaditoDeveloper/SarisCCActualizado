using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class ClasificacionCIController : Controller
    {
        private readonly  ClasificacionCIService _clasificacionCI;

        public ClasificacionCIController(ClasificacionCIService serv)
        {
            _clasificacionCI = serv;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Indicente_ClasificacionCI.Listar")]
        public IActionResult BandejaClasificacionCI() => View();

        public async Task<JsonResult> ListadoClasificacionCI()
        {
            var listado = await _clasificacionCI.ListadoAsync();
            return Json(listado);
        }

        //// GET modal
        //[Authorize(Policy = "Permiso:Indicente_ClasificacionCI.Crear")]
        //[Authorize(Policy = "Permiso:Indicente_ClasificacionCI.Editar")]
        [HttpGet("EdInsertarIncidenteClasificacionCIModal")]
        public async Task<IActionResult> EdInsertarIncidenteClasificacionCIModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteClasificacionCIModal", new ClasificacionCIModel());

            var model = await _clasificacionCI.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteClasificacionCIModal", model);
        }

        // POST crear/editar
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] ClasificacionCIModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = (model.fiIDCI > 0)
                ? await _clasificacionCI.ActualizarAsync(model)
                : await _clasificacionCI.InsertarAsync(model);
            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Indicente_ClasificacionCI.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarClasificacionCI(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _clasificacionCI.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
