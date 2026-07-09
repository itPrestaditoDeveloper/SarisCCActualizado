using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SarisCC.Controllers.Geolocalizacion
{
    public class CiudadesController : Controller
    {
        private readonly CiudadesService _ciudades;
        private readonly PaisesService _paises;
        private readonly RegionesService _regiones;
        public CiudadesController(CiudadesService ciudades, PaisesService paises, RegionesService regiones)
        {
            _ciudades = ciudades;
            _paises = paises;
            _regiones = regiones;
        }
        public IActionResult Index()
        {
            return View();
        }
        
        //[Authorize(Policy = "Permiso:Ciudades.Listar")]
        public IActionResult BandejaCiudades()
        {
            return View();
        }

        public async Task<JsonResult> ListadoCiudades(int? fiIDRegion = null)
        {
            var listado = await _ciudades.ListadoCiudadesAsync(fiIDRegion);
            return Json(listado);
        }

        //[Authorize(Policy = "Permiso:Ciudades.Crear")]
        //[Authorize(Policy = "Permiso:Ciudades.Editar")]
        [HttpGet("EdInsertarCiudadesModal")]
        public async Task<IActionResult> EdInsertarCiudadesModal([FromQuery] int fiid = 0)
        {
            ViewBag.ListadoPaises = (await _paises.ListadoPaisesAsync()).Select(a => new SelectListItem { Value = a.fiIDPais.ToString(), Text = a.fcNombrePais }).ToList();

            if (fiid <= 0) return PartialView("EdInsertarCiudadesModal", new CiudadesModel());

            var model = await _ciudades.ListadoCiudadPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarCiudadesModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] CiudadesModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            RespuestaModel resp;
            if (model.fiIDCiudad > 0)
                resp = await _ciudades.CiudadActualizarAsync(model);
            else
                resp = await _ciudades.CiudadInsertarAsync(model);

            return Json(resp);
        }

       // [Authorize(Policy = "Permiso:Ciudades.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarCiudad(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            var resp = await _ciudades.CiudadEliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }
    }
}
