using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SarisCC.Controllers.Geolocalizacion
{
    public class RegionesController : Controller
    {
        private readonly RegionesService _regiones;
        private readonly PaisesService _paises;
        public RegionesController(RegionesService regiones, PaisesService paises)
        {
            _regiones = regiones;
            _paises = paises;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Regiones.Listar")]
        public IActionResult BandejaRegiones()
        {
            return View();
        }

        public async Task<JsonResult> ListadoRegiones(int? fiIDPais = null)
        {
            var listado = await _regiones.ListadoRegionesAsync();
            return Json(listado);
        }

        // GET modal (crear/editar en la misma vista)
        //[Authorize(Policy = "Permiso:Regiones.Crear")]
        //[Authorize(Policy = "Permiso:Regiones.Editar")]
        [HttpGet("EdInsertarRegionesModal")]
        public async Task<IActionResult> EdInsertarRegionesModal([FromQuery] int fiid = 0)
        {
            ViewBag.ListadoPaises = (await _paises.ListadoPaisesAsync()).Select(a => new SelectListItem { Value = a.fiIDPais.ToString(), Text = a.fcNombrePais }).ToList();

            if (fiid <= 0)
                return PartialView("EdInsertarRegionesModal", new RegionesModel());

            var model = await _regiones.ListadoRegionPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarRegionesModal", model);
        }

        // POST crear/editar
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] RegionesModel model)
        {
            // Usuario real desde claims/sesión
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025; 
            RespuestaModel resp;
            if (model.fiIDRegion > 0)
                resp = await _regiones.RegionActualizarAsync(model);
            else
                resp = await _regiones.RegionInsertarAsync(model);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Regiones.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarRegion(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _regiones.RegionEliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
