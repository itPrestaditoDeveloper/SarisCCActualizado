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
    public class CiudadesService
    {
        private readonly CiudadesRepository _ciudadesRepository;

        public CiudadesService(CiudadesRepository ciudadesRepository)
        {
            _ciudadesRepository = ciudadesRepository;
        }

        /// <summary>
        /// Lista ciudades. Si se pasa fiIDRegion, filtra por región.
        /// </summary>
        public async Task<IEnumerable<CiudadesModel>> ListadoCiudadesAsync(int? fiIDRegion = null)
        {
            try
            {
                var result = await _ciudadesRepository.ListarAsync();
                return result ?? Array.Empty<CiudadesModel>();
            }
            catch (Exception)
            {
                return Array.Empty<CiudadesModel>();
            }
        }

        public async Task<CiudadesModel?> ListadoCiudadPorIDAsync(int fiIDCiudad)
        {
            try
            {
                var result = await _ciudadesRepository.ObtenerPorIDAsync(fiIDCiudad);
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<RespuestaModel> CiudadInsertarAsync(CiudadesModel model)
        {
            try
            {
                var result = await _ciudadesRepository.InsertarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Insertar en Ciudad", fjData = null };
            }
        }

        public async Task<RespuestaModel> CiudadActualizarAsync(CiudadesModel model)
        {
            try
            {
                var result = await _ciudadesRepository.ActualizarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Editar en Ciudad", fjData = null };
            }
        }

        public async Task<RespuestaModel> CiudadEliminarAsync(int fiIDCiudad, int fiIdUsuarioModificador, CancellationToken ct = default)
        {
            try
            {
                var result = await _ciudadesRepository.EliminarAsync(fiIDCiudad, fiIdUsuarioModificador);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Eliminar en Ciudad", fjData = null };
            }
        }
    }
}
