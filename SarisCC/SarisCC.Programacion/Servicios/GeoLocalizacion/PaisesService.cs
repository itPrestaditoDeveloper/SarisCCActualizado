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
    public class PaisesService
    {
        private readonly PaisesRepository _paisesRepository;

        public PaisesService(PaisesRepository paisesRepository)
        {
            _paisesRepository = paisesRepository;
        }

        public async Task<IEnumerable<PaisesModel>> ListadoPaisesAsync()
        {
            try
            {
                var result = await _paisesRepository.ListarAsync();
                return result ?? Array.Empty<PaisesModel>();
            }
            catch (Exception)
            {
                return Array.Empty<PaisesModel>();
            }
        }

        public async Task<PaisesModel?> ListadoPaisPorIDAsync(int fiIDPais)
        {
            try
            {
                if (fiIDPais <= 0) return null;
                var result = await _paisesRepository.ObtenerPorIDAsync(fiIDPais);
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<RespuestaModel> PaisInsertarAsync(PaisesModel model)
        {
            try
            {
                var result = await _paisesRepository.InsertarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Insertar en País", fjData = null };
            }
        }

        public async Task<RespuestaModel> PaisActualizarAsync(PaisesModel model)
        {
            try
            {
                var result = await _paisesRepository.ActualizarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Editar en País", fjData = null };
            }
        }

        public async Task<RespuestaModel> PaisEliminarAsync(int fiIDPais, int fiIdUsuarioModificador)
        {
            try
            {
                var result = await _paisesRepository.EliminarAsync(fiIDPais, fiIdUsuarioModificador);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Eliminar en País", fjData = null };
            }
        }
    }
}
