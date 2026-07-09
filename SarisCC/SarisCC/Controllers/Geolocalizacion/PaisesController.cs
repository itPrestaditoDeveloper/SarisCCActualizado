using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using System.Security.Claims;

namespace SarisCC.Controllers.Geolocalizacion
{
    public class PaisesController : Controller
    {
        private readonly PaisesService _paises;
        public PaisesController(PaisesService paises)
        {
            _paises = paises;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Paises.Listar")]
        public IActionResult BandejaPaises()
        {
            return View();
        }

        public async Task<JsonResult>  ListadoPaises()
        {
            var listado = await _paises.ListadoPaisesAsync();
            return Json(listado);
        }

        // Metodo para Crear y Editar sin complicarmela mucho, por si se agrega nuevos campos no tener que cambiar en dos vistas diferentes
        //[Authorize(Policy = "Permiso:Paises.Crear")]
        //[Authorize(Policy = "Permiso:Paises.Editar")]
        [HttpGet("EdInsertarModal")]
        public async Task<IActionResult> EdInsertarModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarModal", new PaisesModel());

            var model = await _paises.ListadoPaisPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarModal", model);
        }

        //[HttpPost("EdInsertar")]
        //[ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] PaisesModel model)
        {
            // Nota: obtené el usuario real desde claims/sesión
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            RespuestaModel resp;
            if (model.fiIDPais > 0)
                resp = await _paises.PaisActualizarAsync(model);
            else
                resp = await _paises.PaisInsertarAsync(model);

            return Json(resp);
        }

        //[HttpPost("Eliminar/{id:int}")]
        //[Authorize(Policy = "Permiso:Paises.Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> EliminarPais(int fiid)
        {
            // Nota: obtené el usuario real desde claims/sesión
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = await _paises.PaisEliminarAsync(fiid, fiIDUsuario);
            return Json(resp);
        }

    }
}
