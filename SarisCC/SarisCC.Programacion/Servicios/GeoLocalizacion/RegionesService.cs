using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Repositorio.GeoLocalizacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.GeoLocalizacion
{
    public class RegionesService
    {
        private readonly RegionesRepository _regionesRepository;

        public RegionesService(RegionesRepository regionesRepository)
        {
            _regionesRepository = regionesRepository;
        }

        /// <summary>
        /// Lista regiones. Si se pasa fiIDPais, filtra por país.
        /// </summary>
        public async Task<IEnumerable<RegionesModel>> ListadoRegionesAsync()
        {
            try
            {
                var result = await _regionesRepository.ListarAsync();
                return result ?? Array.Empty<RegionesModel>();
            }
            catch (Exception)
            {
                return Array.Empty<RegionesModel>();
            }
        }

        public async Task<RegionesModel?> ListadoRegionPorIDAsync(int fiIDRegion)
        {
            try
            {
                if (fiIDRegion <= 0) return null;
                var result = await _regionesRepository.ObtenerPorIDAsync(fiIDRegion);
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<IEnumerable<RegionesModel>> ListadoRegionPorIDPaisesAsync(int fiIDPais)
        {
            try
            {
                var result = await _regionesRepository.ObtenerPorIDPaisAsync(fiIDPais);
                return result;
            }
            catch (Exception)
            {
                return [];
            }
        }

        public async Task<RespuestaModel> RegionInsertarAsync(RegionesModel model)
        {
            try
            {
                var result = await _regionesRepository.InsertarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Insertar en Región", fjData = null };
            }
        }

        public async Task<RespuestaModel> RegionActualizarAsync(RegionesModel model)
        {
            try
            {                
                var result = await _regionesRepository.ActualizarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Editar en Región", fjData = null };
            }
        }

        public async Task<RespuestaModel> RegionEliminarAsync(int fiIDRegion, int fiIdUsuarioModificador)
        {
            try
            {
                var result = await _regionesRepository.EliminarAsync(fiIDRegion, fiIdUsuarioModificador);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Eliminar en Región", fjData = null };
            }
        }
    }
}
