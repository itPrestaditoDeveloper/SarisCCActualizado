using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Administracion
{
    public class UsuariosNivelesSoporteService
    {
        private readonly UsuariosNivelSoporteRepository _usuariosNivelSoporte;

        public UsuariosNivelesSoporteService(UsuariosNivelSoporteRepository repo)
        {
            _usuariosNivelSoporte = repo;
        }

        public async Task<IEnumerable<UsuariosNivelesSoporteModel>> ListadoAsync()
        {
            try
            {
                return await _usuariosNivelSoporte.ListarAsync() ?? Array.Empty<UsuariosNivelesSoporteModel>();
            }
            catch
            {
                return Array.Empty<UsuariosNivelesSoporteModel>();
            }
        }

        public async Task<UsuariosNivelesSoporteModel?> ObtenerPorIDAsync(int fiIDNivel)
        {
            try
            {
                if (fiIDNivel <= 0) return null;
                return await _usuariosNivelSoporte.ObtenerPorIDAsync(fiIDNivel);
            }
            catch
            {
                return null;
            }
        }

        public async Task<RespuestaModel> InsertarAsync(UsuariosNivelesSoporteModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _usuariosNivelSoporte.InsertarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar Nivel de Soporte: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(UsuariosNivelesSoporteModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _usuariosNivelSoporte.ActualizarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al actualizar Nivel de Soporte: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDNivel, int fiIDUsuarioAccion)
        {
            try
            { 
                return await _usuariosNivelSoporte.EliminarAsync(fiIDNivel, fiIDUsuarioAccion);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al eliminar Nivel de Soporte: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

    }
}
