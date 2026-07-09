using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.Programacion.Servicios.Administracion;
using System.Security.Claims;

namespace SarisCC.Controllers.Administracion
{
    public class UsuariosPuestoController : Controller
    {
        private readonly UsuariosPuestoService _puestos;

        public UsuariosPuestoController(UsuariosPuestoService puestos)
        {
            _puestos = puestos;
        }
        public IActionResult Index()
        {
            return View();
        }

        // Vista de bandeja
        //[Authorize(Policy = "Permiso:Puestos_Usuarios.Listar")]
        public IActionResult BandejaUsuariosPuesto() => View();

        // Listado para DataTable
        public async Task<JsonResult> ListadoUsuariosPuesto() =>
            Json(await _puestos.ListadoAsync());

        //[Authorize(Policy = "Permiso:Puestos_Usuarios.Crear")]
        //[Authorize(Policy = "Permiso:Puestos_Usuarios.Editar")]
        // Modal Crear/Editar
        [HttpGet("EdInsertarUsuariosPuestoModal")]
        public async Task<IActionResult> EdInsertarUsuariosPuestoModal([FromQuery] int fiid = 0)
        {
            if (fiid <= 0)
                return PartialView("EdInsertarUsuariosPuestoModal", new PuestosModel());

            var model = await _puestos.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");

            return PartialView("EdInsertarUsuariosPuestoModal", model);
        }

        // Guardar (Insertar / Actualizar)
        [HttpPost]
        public async Task<JsonResult> EdInsertar([FromBody] PuestosModel model)
        {
            // TODO: reemplazar por el ID real del usuario desde Claims/Sesión
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;

            var resp = (model?.fiIDPuesto ?? 0) > 0
                ? await _puestos.ActualizarAsync(model!, fiIDUsuarioAccion)
                : await _puestos.InsertarAsync(model!, fiIDUsuarioAccion);

            return Json(resp);
        }

        // Eliminar
        //[Authorize(Policy = "Permiso:Puestos_Usuarios.Eliminar")]
        [HttpGet]
        public async Task<JsonResult> EliminarUsuariosPuesto(int fiid)
        {
            int fiIDUsuarioAccion = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025; // TODO: tomar de Claims/Sesión
            return Json(await _puestos.EliminarAsync(fiid, fiIDUsuarioAccion));
        }
        
    }
}
