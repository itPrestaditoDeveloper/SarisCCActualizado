using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteCategoriasController : Controller
    {
        private readonly IncidenteCategoriaService _incidentecategorias;
        public IncidenteCategoriasController(IncidenteCategoriaService incidentecategorias)
        {
            _incidentecategorias = incidentecategorias;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Incidente_Categorias.Listar")]
        public IActionResult BandejaIncidenteCategorias() => View();

        public async Task<JsonResult> ListadoCategorias()
        {
            var listado = await _incidentecategorias.ListadoAsync();
            return Json(listado);
        }

        // GET modal (Crear/Editar en la misma vista)
        //[Authorize(Policy = "Permiso:Incidente_Categorias.Crear")]
        //[Authorize(Policy = "Permiso:Incidente_Categorias.Editar")]
        [HttpGet("EdInsertarIncidenteCategoriaModal")]
        public async Task<IActionResult> EdInsertarIncidenteCategoriaModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarIncidenteCategoriaModal", new IncidenteCategoriasModel());

            var model = await _incidentecategorias.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteCategoriaModal", model);
        }

        // POST crear/editar (mismo endpoint)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] IncidenteCategoriasModel model)
        {
            // Usuario desde claims/sesión (ajusta a tu proyecto)
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDCategoria > 0)
                resp = await _incidentecategorias.ActualizarAsync(model, fiIDUsuario);
            else
                resp = await _incidentecategorias.InsertarAsync(model, fiIDUsuario);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Incidente_Categorias.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarCategoria(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _incidentecategorias.EliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
