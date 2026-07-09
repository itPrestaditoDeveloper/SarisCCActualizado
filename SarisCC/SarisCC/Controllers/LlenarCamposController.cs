using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SarisCC.Programacion.Servicios.GeoLocalizacion;
using SarisCC.Programacion.Servicios.Incidentes;
using SarisCC.Programacion.Servicios.Seguridad;

namespace SarisCC.Controllers
{
    public class LlenarCamposController : Controller
    {
        private readonly CiudadesService _ciudades;
        private readonly PaisesService _paises;
        private readonly RegionesService _regiones;
        private readonly IncidenteTipoIncidenteService _subCategoria;
        private readonly RolesService _roles;
        private readonly IncidenteTipoIncidenteSolucionService _subCategoriaResolucion;
        public LlenarCamposController(CiudadesService ciudades, PaisesService paises, RegionesService regiones, IncidenteTipoIncidenteService subCategoria, RolesService roles, IncidenteTipoIncidenteSolucionService subCategoriaResolucion)
        {
            _ciudades = ciudades;
            _paises = paises;
            _regiones = regiones;
            _subCategoria = subCategoria;
            _roles = roles;
            _subCategoriaResolucion = subCategoriaResolucion;
        }
        
        public async Task<List<SelectListItem>> SelectRegionesPorPais(int fiIdPais)
        {
            return (await _regiones.ListadoRegionPorIDPaisesAsync(fiIdPais)).Select(a => new SelectListItem { Value = a.fiIDRegion.ToString(), Text = a.fcNombreRegion }).ToList();
        } 

        public async Task<List<SelectListItem>> Paises()
        {
            return (await _paises.ListadoPaisesAsync()).Select(a => new SelectListItem { Value = a.fiIDPais.ToString(), Text = a.fcNombrePais }).ToList();
        }
        public async Task<List<SelectListItem>> SelectCiudadesPorRegiones(int fiIdRegion)
        {
            return (await _ciudades.ListadoCiudadesAsync()).Where(a => a.fiIDRegion == fiIdRegion).Select(a => new SelectListItem { Value = a.fiIDCiudad.ToString(), Text = a.fcNombreCiudad }).ToList();
        }
        public async Task<List<SelectListItem>> SelectSubCategoria(int fiIdCategoria)
        {
            return (await _subCategoria.ListadoAsync()).Where(a => a.fiIDCategoria == fiIdCategoria).Select(a => new SelectListItem { Value = a.fiIDTipoIncidente.ToString(), Text = a.fcNombreTipo }).ToList();
        }

        public async Task<JsonResult> ObtenerPermisosPorRol(string fcIdRol)
        {
            try
            {
                var modelo = await _roles.ObtenerPorIDAsync(fcIdRol);

                return Json(new
                {
                    fbSucces = true,
                    fjData = modelo.flPermisos // aquí está la lista de permisos
                });
            }
            catch (Exception ex)
            {
                return Json(new { fbSucces = false, fcMensaje = ex.Message });
            }
            
        }

        public async Task<List<SelectListItem>> SelectSubCategoriaResolucion(int fiIdCategoriaResolucion)
        {
            return (await _subCategoriaResolucion.ListadoAsync()).Where(a => a.fiIDCategoriaResolucion== fiIdCategoriaResolucion).Select(a => new SelectListItem { Value = a.fiIDTipoIncidenteSolucion.ToString(), Text = a.fcNombreTipo }).ToList();
        }

    }
}
