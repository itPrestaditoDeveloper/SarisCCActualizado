using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.Programacion.Servicios.Administracion;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using SarisCC.Programacion.Servicios.Incidentes;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace SarisCC.Controllers.Incidente
{
    public class IncidenteMaestroController : Controller
    {
        private readonly IncidenteMaestroService _incidenteMaestro;
        private readonly IncidenteCategoriaService _incidenteCategoria;
        private readonly IncidenteUrgenciaService _incidenteUrgencia;
        private readonly IncidentePrioridadService _incidentePrioridad;
        private readonly IncidentePlataformaService _incidentePlataforma;
        private readonly IncidenteImpactoService _incidenteImpacto;
        private readonly IncidenteServiciosAfectadosService _incidenteServiciosAfectados;
        private readonly ClasificacionCIService _clasificacionCI;
        private readonly PaisesService _paises;
        private readonly ConfiguracionInfraestructuraCISService _configuracionInfraestructuraCIS;
        private readonly UsuarioAreasService _areas;
        private readonly IncidenteMotivoEstadoService _MotivoEstado;
        private readonly IncidenteCategoriaResolucionService _incidenteCategoriaResolucion;

        public IncidenteMaestroController(
            IncidenteMaestroService incidenteMaestro, 
            IncidenteCategoriaService incidenteCategoria, 
            IncidenteUrgenciaService incidenteUrgencia, 
            IncidentePrioridadService incidentePrioridad, 
            IncidentePlataformaService incidentePlataforma, 
            IncidenteImpactoService incidenteImpactoService, 
            IncidenteServiciosAfectadosService incidenteServiciosAfectados, 
            ClasificacionCIService clasificacionCI,
            PaisesService paises,
            ConfiguracionInfraestructuraCISService configuracionInfraestructuraCISService,
            UsuarioAreasService areas,
            IncidenteMotivoEstadoService MotivoEstado,
            IncidenteCategoriaResolucionService incidenteCategoriaResolucion
            )
        {
            _incidenteMaestro = incidenteMaestro;
            _incidenteCategoria = incidenteCategoria;
            _incidenteUrgencia = incidenteUrgencia;
            _incidentePrioridad = incidentePrioridad;
            _incidentePlataforma = incidentePlataforma;
            _incidenteImpacto = incidenteImpactoService;
            _incidenteServiciosAfectados = incidenteServiciosAfectados;
            _clasificacionCI = clasificacionCI;
            _paises = paises;
            _configuracionInfraestructuraCIS = configuracionInfraestructuraCISService;
            _areas = areas;
            _MotivoEstado = MotivoEstado;
            _incidenteCategoriaResolucion = incidenteCategoriaResolucion;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult BandejaIncidentes() => View();

        public IActionResult BandejaIncidentesCerrados() => View();

        public async Task<JsonResult> ListadoIncidencias()
        {
            var flIncidentes = (await _incidenteMaestro.ListadoAsync()).ToList();

            if (flIncidentes.Count == 0) return Json(flIncidentes);

            int fiMaxId = flIncidentes.Max(a => a.fiIDIncidente);
            int fiLength = fiMaxId.ToString().Length;
            foreach(var item in flIncidentes)
            {
                item.fcCodigoIncidente = item.fiIDIncidente.ToString().PadLeft(fiLength, '0');
            }

            return Json(flIncidentes);
        }

        public async Task<JsonResult> ListadoIncidenciasCerradas()
        {
            // Bandeja de cerrados: usa el SP sp_IncidentesMaestro_Listar_Cerrados,
            // que devuelve SOLO los que estan en estado final.
            var flIncidentes = (await _incidenteMaestro.ListadoCerradosAsync()).ToList();

            if (flIncidentes.Count == 0) return Json(flIncidentes);

            int fiMaxId = flIncidentes.Max(a => a.fiIDIncidente);
            int fiLength = fiMaxId.ToString().Length;
            foreach (var item in flIncidentes)
            {
                item.fcCodigoIncidente = item.fiIDIncidente.ToString().PadLeft(fiLength, '0');
            }

            return Json(flIncidentes);
        }

        public async Task<IActionResult> EdInsertarIncidenteModal([FromQuery] int fiid = 0)
        {
            ViewBag.ListaCategorias = (await _incidenteCategoria.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDCategoria.ToString(), Text = a.fcNombreCategoria }).ToList();
            ViewBag.ListaUrgencia = (await _incidenteUrgencia.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDUrgencia.ToString(), Text = a.fcNombreUrgencia}).ToList();
            ViewBag.ListaImpacto = (await _incidenteImpacto.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDImpacto.ToString(), Text = a.fcNombreImpacto }).ToList();
            ViewBag.ListaIncidentes = (await _incidenteMaestro.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDIncidente.ToString(), Text = a.fcTituloIncidente }).ToList();
            ViewBag.ListaPlataforma = (await _incidentePlataforma.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDPlataforma.ToString(), Text = a.fcDescripcion }).ToList();
            ViewBag.ListaPrioridad = (await _incidentePrioridad.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDPrioridad.ToString(), Text = a.fcNombrePrioridad }).ToList();
            


            if (fiid <= 0)
                return PartialView(new IncidenteMaestroModel());

            var model = await _incidenteMaestro.ObtenerPorIDAsync(fiid);
            if (model is null) return NotFound("Registro no encontrado");


            return PartialView(model);
        }

        public async Task<JsonResult> EdinsertarIncidente(IncidenteMaestroModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0;
            var resp = model.fiIDIncidente == 0 ? await _incidenteMaestro.InsertarAsync(model) : await _incidenteMaestro.EditarAsync(model);
            return Json(resp);
        }

        public async Task<IActionResult> _ModalServiciosAfectados(List<int> seleccionados)
        {
            var lista = await _incidenteServiciosAfectados.ListadoAsync(); // tu catálogo
            
            foreach (var item in lista)
            {
                item.fbChequeado = seleccionados.Contains(item.fiIDServicioAfectado);
            }
            //ViewBag.Seleccionados = seleccionados ?? new List<int>();
            return PartialView("_ModalServiciosAfectados", lista); // model = IEnumerable<ServiciosAfectadosModel>
        }

        public async Task<IActionResult> _ModalConfiguraciondeInfraestructuraCI()
        {
            ViewBag.ClasificacionCI = (await _clasificacionCI.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDCI.ToString(), Text = a.fcCI }).ToList();
            ViewBag.Pais = (await _paises.ListadoPaisesAsync()).Select(a => new SelectListItem { Value = a.fiIDPais.ToString(), Text = a.fcNombrePais }).ToList(); ;

            return PartialView();
        }

        public async Task<JsonResult> CiFiltrado(CIConfiguracionInfraestructuraModel modelo)
        {
            var Listado = await _configuracionInfraestructuraCIS.FiltrarAsync(modelo);
            return Json(Listado);
        }

        //este modal sirce tanto para reasignar area como reasignar usuario
        public async Task<IActionResult> _ModalReasignar(int fiIdIncidente, int fiIdEstado,int fiIdArea = 0)
        {
            ViewBag.ListadoAreas = (await _areas.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIdArea.ToString(), Text = a.fcNombreArea }).ToList();
            ViewBag.ListadoUsuarios = (await _areas.ObtenerUsuariosPorArea(fiIdArea)).Select(a => new SelectListItem { Value = a.fiIDUsuario.ToString(), Text = a.fcPrimerNombre + " " + a.fcPrimerApellido + " (" + a.fcNombreCorto + ")" }).ToList();
            
            return PartialView(new IncidenteMaestroModel { fiIDIncidente = fiIdIncidente , fiIDEstado = fiIdEstado });
        }

        public async Task<JsonResult> Reasignacion([FromBody] IncidenteMaestroModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0;
            var ReasignarArea = (model.fiIDUsuarioAsignado != 0) ?  await _incidenteMaestro.AsignarUsuario(model) : await _incidenteMaestro.ReasignarArea(model);
            return Json(ReasignarArea);
        }

        public async Task<IActionResult> __ModalGestionEstado(int fiIdIncidente, int fiIdEstado)
        {
            ViewBag.ListaMotivos = (await _MotivoEstado.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDMotivo.ToString(), Text = a.fcNombreMotivo }).ToList();
            ViewBag.CategoriaResolusion  = (await _incidenteCategoriaResolucion.ListadoAsync()).Select(a => new SelectListItem { Value = a.fiIDCategoriaResolucion.ToString(), Text = a.fcNombreCategoria }).ToList();

            return PartialView(new IncidenteMaestroModel { fiIDIncidente = fiIdIncidente, fiIDEstado = fiIdEstado });
        }

        public async Task<JsonResult> GestionEstado(IncidenteMaestroModel model)
        {
            model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0; //de momento se quedara asi para saber el ID de Usuario, se que hay otra mejor forma de hacerlo pero el tiempo ya no da :,v Edgardo 10/09/2025;
            dynamic respuesta;
            try
            {
                switch (model.fiIDEstado)
                {
                    case 11: // Pausado
                        respuesta = await _incidenteMaestro.PonerEnPausa(model);
                        break;

                    case 3: // En Proceso
                        respuesta = await _incidenteMaestro.PonerEnAtencion(model);
                        break;

                    case 4: // Resuelto
                        respuesta = await _incidenteMaestro.PonerEnResolver(model);
                        break;

                    case 5: // Cerrado
                        respuesta = await _incidenteMaestro.CerrarIncidente(model);
                        break;

                    default:
                        respuesta = new
                        {
                            fiCodigo = 400,
                            fbSucces = false,
                            fcMensaje = "El estado recibido no está configurado en el controlador.",
                            //fjData = null
                        };
                        break;
                }
            }
            catch (Exception ex)
            {
                respuesta = new
                {
                    fiCodigo = 500,
                    fbSucces = false,
                    fcMensaje = $"Error al gestionar el estado del incidente: {ex.Message}",
                    //fjData = (object)null
                };
            }

            return Json(respuesta);
        }

        public async Task<IActionResult> BitacoraIncidente(int fiIdIncidente)
        {
            var bitacora = (await _incidenteMaestro.Bitacora(fiIdIncidente));
            return PartialView(bitacora);
        }


        public async Task<IActionResult> IncidentesPorUsuario([FromBody] List<int> flIDs)
        {
            var flIncidentes = (await _incidenteMaestro.ListadoAsync()).Where(a => flIDs.Contains(a.fiIDIncidente)).ToList();
            int fiMaxId = flIncidentes.Max(a => a.fiIDIncidente);
            int fiLength = fiMaxId.ToString().Length;
            foreach (var item in flIncidentes)
            {
                item.fcCodigoIncidente = item.fiIDIncidente.ToString().PadLeft(fiLength, '0');
            }
            return PartialView(flIncidentes);
        } 


        //public async Task<JsonResult> IncidentesPorUsuarios()
        //{

        //}

        //Metodos para Ediciones Especificas del Incidente 
        #region
        public async Task<JsonResult> EdicionesEspecificas(IncidenteMaestroModel model,int fiEditar)
        {
            try
            {
                model.fiIdUsuarioCreador = int.TryParse(User.FindFirstValue("fiIDUsuario"), out var id) ? id : 0;
                dynamic respuesta;
                switch (fiEditar)
                {
                    case 1: //opcion 1 que es la de editar los Servicios Afectados
                        respuesta = (await _incidenteMaestro.EditarServiciosAfectados(model));
                        break;
                    case 2: //Opcion 2 que es editar los Cis especificos 
                        respuesta = (await _incidenteMaestro.EditarCIS(model));
                        break;
                    case 3: // opcion 3 que es la de Editar los documentos
                        respuesta = (await _incidenteMaestro.EditarDocumentos(model));
                        break;
                    default:
                        respuesta = new RespuestaModel { fiCodigo = 400, fcMensaje = "Error al querer Editar Incidente", fbSucces = false };
                        break;
                }
                
                return Json(respuesta);
            }
            catch (Exception ex )
            {

                throw;
            }
        }

        

        #endregion


    }
}
