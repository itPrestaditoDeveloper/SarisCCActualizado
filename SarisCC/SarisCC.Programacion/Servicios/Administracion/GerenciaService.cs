using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Administracion
{
    public class GerenciaService
    {
        private readonly GerenciaRepository _gerenciaRepository;
        public GerenciaService(GerenciaRepository gerenciaRepository)
        {
            _gerenciaRepository = gerenciaRepository;
        }

        public async Task<IEnumerable<GerenciasModel>>ListadoGerencia()
        {
            try
            {
                var result = _gerenciaRepository.GerenciaListarAsync();
                return result;
            }
            catch (Exception ex )
            {
                return [];
            }
        }

        public async Task<GerenciasModel> ListadoGerenciaPorID(int fiIdArea)
        {
            try
            {
                var result = await _gerenciaRepository.GerenciaObtenerPorIDAsync(fiIdArea);
                return result;
            }
            catch (Exception ex)
            {
                return new GerenciasModel();
            }
        }

        public async Task<RespuestaModel> GerenciaInsertar(GerenciasModel model)
        {
            try
            {
                var result = await _gerenciaRepository.GerenciaInsertarAsync(model);
                return result;
            }
            catch (Exception ex)
            {
                return (new RespuestaModel { fiCodigo= -1, fcMensaje = "Error Desconocido al Insertar en Gerencia", fjData = null });
            }
        }

        public async Task<RespuestaModel> GerenciaActualizar(GerenciasModel model)
        {
            try
            {
                var result = await _gerenciaRepository.GerenciaActualizarAsync(model);
                return result;
            }
            catch (Exception ex)
            {
                return (new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Editar en Gerencia", fjData = null });
            }
        }

        public async Task<RespuestaModel> GerenciaEliminar(GerenciasModel model)
        {
            try
            {
                var result = await _gerenciaRepository.GerenciaEliminarAsync(model.fiIDGerencia,model.fiIdUsuarioCreador);
                return result;
            }
            catch (Exception ex)
            {
                return (new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Eliminar en Gerencia", fjData = null });
            }
        }

    }
}
