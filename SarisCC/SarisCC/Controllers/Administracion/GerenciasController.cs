using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.Programacion.Servicios.Administracion;
using System.Security.Claims;

namespace SarisCC.Controllers.Administracion
{
    public class GerenciasController : Controller
    {
        private readonly GerenciaService _gerencia;
        private readonly UsuariosMaestroService _usuariosMaestro;
        public GerenciasController(GerenciaService gerencia, UsuariosMaestroService usuariosMaestro)
        {
            _gerencia = gerencia;
            _usuariosMaestro = usuariosMaestro;
        }
        public IActionResult Index()
        {
            return View();
        }

        //[Authorize(Policy = "Permiso:Gerencias.Listar")]
        public IActionResult BandejaGerencia() => View();

        public async Task<JsonResult> ListadoGerencias() => Json(await _gerencia.ListadoGerencia());

        //[Authorize(Policy = "Permiso:Gerencias.Crear")]
        //[Authorize(Policy = "Permiso:Gerencias.Editar")]
        [HttpGet("EdInsertarIncidenteGerenciaModal")]
        public async Task<IActionResult> EdInsertarIncidenteGerenciaModal([FromQuery] int fiid = 0)
        {

            ViewBag.ListadoUsuariosResponsables = (await _usuariosMaestro.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDUsuario.ToString(), Text = a.fcPrimerNombre + " " + a.fcPrimerApellido + "(" + a.fcNombrePuesto + " )" }).ToList();
            if (fiid <= 0) return PartialView("EdInsertarIncidenteGerenciaModal", new GerenciasModel());
            var model = await _gerencia.ListadoGerenciaPorID(fiid);
            if (model is null) return NotFound("Registro no encontrado");
            return PartialView("EdInsertarIncidenteGerenciaModal", model);
        }

        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] GerenciasModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025
            var resp = (model.fiIDGerencia > 0) ? await _gerencia.GerenciaActualizar(model) : await _gerencia.GerenciaInsertar(model);
            return Json(resp);
        }

        //[Authorize(Policy = "Permiso:Gerencias.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarGerencia(int fiid)
        {
            int fiIDUsuario = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            return Json(await _gerencia.GerenciaEliminar(new GerenciasModel { fiIDGerencia = fiid , fiIdUsuarioCreador = fiIDUsuario }));
        }
    }
}
