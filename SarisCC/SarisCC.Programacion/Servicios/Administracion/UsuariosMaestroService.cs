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
    public class UsuariosMaestroService
    {
        //me estoy dando cuenta que este apartado no se usa mucho o casi nada, solo el listado que ni me acuerdo donde se usa XD 
        private readonly UsuariosMaestroRepository _repo;
        public UsuariosMaestroService(UsuariosMaestroRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<UsuariosMaestroModel>> ListadoAsync()
        {
            try
            {
                return await _repo.ListarAsync() ?? Array.Empty<UsuariosMaestroModel>();
            }
            catch
            {
                return Array.Empty<UsuariosMaestroModel>();
            }
        }

        public async Task<UsuariosMaestroModel?> ObtenerPorIDAsync(int fiIDUsuario)
        {
            try
            {
                if (fiIDUsuario <= 0) return null;
                return await _repo.ObtenerPorIDAsync(fiIDUsuario);
            }
            catch
            {
                return null;
            }
        }

        public async Task<RespuestaModel> InsertarAsync(UsuariosMaestroModel modelo, int fiIDUsuarioAccion)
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
                    fcMensaje = $"Error al insertar Usuario: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(UsuariosMaestroModel modelo, int fiIDUsuarioAccion)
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
                    fcMensaje = $"Error al actualizar Usuario: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDUsuario, int fiIDUsuarioAccion)
        {
            try
            {
                if (fiIDUsuario <= 0)
                {
                    return new RespuestaModel
                    {
                        fiCodigo = 400,
                        fcMensaje = "El parámetro fiIDUsuario debe ser mayor a 0.",
                        fbSucces = false,
                        fjData = null
                    };
                }

                return await _repo.EliminarAsync(fiIDUsuario, fiIDUsuarioAccion);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al eliminar Usuario: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        
    }
}
