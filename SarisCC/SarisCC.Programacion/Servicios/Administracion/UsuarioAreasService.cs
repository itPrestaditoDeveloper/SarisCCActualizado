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
    public class UsuarioAreasService
    {
        private readonly UsuariosAreasRepository _usuariosAreas;
        public UsuarioAreasService(UsuariosAreasRepository usuariosAreas)
        {
            _usuariosAreas = usuariosAreas;
        }

        public async Task<IEnumerable<AreasModel>> ListadoAsync()
        {
            try
            {
                return await _usuariosAreas.UsuariosAreasListarAsync() ?? Array.Empty<AreasModel>();
            }
            catch
            {
                return Array.Empty<AreasModel>();
            }
        }

        public async Task<AreasModel?> ObtenerPorIDAsync(int fiIdArea)
        {
            try
            {
                if (fiIdArea <= 0) return new AreasModel();
                return await _usuariosAreas.UsuariosAreasObtenerPorIDAsync(fiIdArea);
            }
            catch
            {
                return null;
            }
        }
        public async Task<IEnumerable<UsuariosMaestroModel>?> ObtenerUsuariosPorArea(int fiIdArea)
        {
            try
            {
                if (fiIdArea <= 0) return Array.Empty<UsuariosMaestroModel>();
                return await _usuariosAreas.ObtenerUsuariosPorArea(fiIdArea);
            }
            catch
            {
                return Array.Empty<UsuariosMaestroModel>();
            }
        }

        public async Task<RespuestaModel> InsertarAsync(AreasModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _usuariosAreas.UsuariosAreasInsertarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar Área: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        /// <summary>
        /// Actualiza un Área. Estampa fiIdUsuarioModificador con fiIDUsuarioAccion.
        /// </summary>
        public async Task<RespuestaModel> ActualizarAsync(AreasModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _usuariosAreas.UsuariosAreasActualizarAsync(modelo);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al actualizar Área: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        /// <summary>
        /// Elimina (lógico o físico según SP) un Área.
        /// </summary>
        public async Task<RespuestaModel> EliminarAsync(int fiIdArea, int fiIDUsuarioAccion)
        {
            try
            {
                if (fiIdArea <= 0)
                {
                    return new RespuestaModel
                    {
                        fiCodigo = 400,
                        fcMensaje = "El parámetro fiIdArea debe ser mayor a 0.",
                        fbSucces = false,
                        fjData = null
                    };
                }

                return await _usuariosAreas.UsuariosAreasEliminarAsync(fiIdArea, fiIDUsuarioAccion);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al eliminar Área: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        

    }
}
