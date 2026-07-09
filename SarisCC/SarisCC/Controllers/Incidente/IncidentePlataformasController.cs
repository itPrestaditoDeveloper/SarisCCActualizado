using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidentePlataformasController : Controller
    {
        private readonly IncidentePlataformaService _incidentePlataformaService;
        public IncidentePlataformasController(IncidentePlataformaService incidentePlataformaService)
        {
            _incidentePlataformaService = incidentePlataformaService;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Plataformas.Listar")]
        public IActionResult BandejaIncidentePlataforma() => View();

        public async Task<JsonResult> ListadoPlataformas()
         {
            var listado = await _incidentePlataformaService.ListadoAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Plataformas.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Plataformas.Editar")]
        [HttpGet("EdInsertarIncidentePlataformaModal")]
        public async Task<IActionResult> EdInsertarIncidentePlataformaModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidentePlataformaModal", new IncidentePlataformasModel());

            var model = await _incidentePlataformaService.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidentePlataformaModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidentePlataformasModel model)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDPlataforma > 0)
                resp = await _incidentePlataformaService.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidentePlataformaService.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Plataformas.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarPlataforma(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidentePlataformaService.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
