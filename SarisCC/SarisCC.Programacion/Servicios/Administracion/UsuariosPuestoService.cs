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
    public class UsuariosPuestoService
    {
        private readonly UsuariosPuestoRepository _repo;

        public UsuariosPuestoService(UsuariosPuestoRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PuestosModel>> ListadoAsync()
        {
            try
            {
                return await _repo.ListarAsync() ?? Array.Empty<PuestosModel>();
            }
            catch
            {
                return Array.Empty<PuestosModel>();
            }
        }

        public async Task<PuestosModel?> ObtenerPorIDAsync(int fiIDPuesto)
        {
            try
            {
                if (fiIDPuesto <= 0) return null;
                return await _repo.ObtenerPorIDAsync(fiIDPuesto);
            }
            catch
            {
                return null;
            }
        }

        public async Task<RespuestaModel> InsertarAsync(PuestosModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar Puesto: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(PuestosModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al actualizar Puesto: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPuesto, int fiIDUsuarioAccion)
        {
            try
            {
                return await _repo.EliminarAsync(fiIDPuesto, fiIDUsuarioAccion);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al eliminar Puesto: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        
    }
}
