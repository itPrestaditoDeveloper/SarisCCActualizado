using Microsoft.AspNetCore.Identity;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using SarisCC.AccesoDatos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Text.Json.Nodes;
using Newtonsoft.Json;
using SarisCC.AccesoDatos.Repositorio.Seguridad;
using SarisCC.AccesoDatos.Modelos.Administracion;

namespace SarisCC.Programacion.Servicios.Seguridad
{
    public class RolesService
    {
        private readonly RolesRepository _roles;
        private readonly PermisosRepository _permisos;
        public RolesService(RolesRepository roles, PermisosRepository permisos)
        {
            _roles = roles;
            _permisos = permisos;
        }

        public async Task<IEnumerable<RolViewModel>> ListadoAsync()
        {
            try
            {
                return await _roles.ListadoAsync() ?? Array.Empty<RolViewModel>();
            }
            catch
            {
                return Array.Empty<RolViewModel>();
            }
        }
        public async Task<RolViewModel?> ObtenerPorIDAsync(string fcIdRol)
        {
            try
            {
                var roles = await _roles.ObtenerPorIDAsync(fcIdRol);
                var permisos = await _permisos.Listado_Permisos_Por_Rol(new PermisosModel { fcRoleId = fcIdRol });
                roles.fjPermisos = JsonConvert.SerializeObject(permisos);

                return roles;
            }
            catch (Exception ex)
            {
                return new RolViewModel();
            }
        }

        public async Task<RespuestaModel> InsertarAsync(RolViewModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioCreacion = fiIDUsuarioAccion;
                var rol = await _roles.InsertarAsync(modelo.fcNombreRol);
                if (rol.fbSucces)
                {
                    modelo.fcIdRol = rol.ModeloData?.fcIdRol;
                }

                var flPermisos = (await _permisos.ListarAsync()).Where(a => modelo.fliIdPermisos.Contains(a.fiIDPermiso)).ToList();
                var Permisos = await _permisos.Asignar_Permisos_Al_Rol_Masivo(modelo.fcIdRol, flPermisos);
                return new RespuestaModel { fiCodigo = 200, fcMensaje = rol.fcMensaje, fbSucces = true, fjData = rol.fjData };
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al insertar Rol: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(RolViewModel modelo, int fiIDUsuarioAccion)
        {
            try
            {
                modelo.fiIdUsuarioModificacion = fiIDUsuarioAccion;

                var rol = await _roles.ActualizarAsync(modelo.fcIdRol, modelo.fcNombreRol);
                if (rol.fbSucces) 
                {
                    var flPermisos = (await _permisos.ListarAsync()).Where(a => modelo.fliIdPermisos.Contains(a.fiIDPermiso)).ToList();
                    var Permisos = await _permisos.Asignar_Permisos_Al_Rol_Masivo(modelo.fcIdRol, flPermisos);
                }
                return new RespuestaModel { fiCodigo = 200, fcMensaje = rol.fcMensaje, fbSucces = true, fjData = rol.fjData };

            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al actualizar Rol: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(string fcIdRol)
        {
            try
            {
                return await _roles.EliminarAsync(fcIdRol);
            }
            catch (Exception ex)
            {
                return new RespuestaModel
                {
                    fiCodigo = 500,
                    fcMensaje = $"Error al eliminar Rol: {ex.Message}",
                    fbSucces = false,
                    fjData = null
                };
            }
        }


    }
}
