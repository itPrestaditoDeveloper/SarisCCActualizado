using Azure;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using SarisCC.AccesoDatos.Repositorio.GeoLocalizacion;
using SarisCC.AccesoDatos.Repositorio.Seguridad;
using SarisCC.AccesoDatos.Tablas_Puras;
using SarisCC.Programacion.Servicios.Administracion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Seguridad
{
    public class UsuariosService
    {
        private readonly AspIdentityUsuariosRepository _aspIdentityUsuarios;
        private readonly UsuariosMaestroRepository _usuariosMaestro;
        private readonly PermisosRepository _permisos;

        public UsuariosService(UsuariosMaestroRepository usuariosMaestro, AspIdentityUsuariosRepository aspIdentityUsuariosRepository, PermisosRepository permisos)
        {
            
            _usuariosMaestro = usuariosMaestro;
            _aspIdentityUsuarios = aspIdentityUsuariosRepository;
            _permisos = permisos;
        }

        public async Task<IEnumerable<UsuariosMaestroModel>> ListadoAsync()
        {
            try
            {
                var result = await _usuariosMaestro.ListarAsync();
                return result ?? Array.Empty<UsuariosMaestroModel>();
            }
            catch (Exception)
            {
                return Array.Empty<UsuariosMaestroModel>();
            }
        }

        public async Task<UsuariosMaestroModel?> ObtenerPorIDAsync(int fiId)
        {
            try
            {
                if (fiId <= 0) { return new UsuariosMaestroModel(); }

                var modelo = await _usuariosMaestro.ObtenerPorIDAsync(fiId);
                var permisos = await _permisos.Listado_Permisos_Por_Rol(new PermisosModel { fcRoleId = modelo.fcIdRol });
                modelo.fjPermisos = JsonConvert.SerializeObject(permisos);
                return modelo;
            }
            catch
            {
                return new UsuariosMaestroModel();
            }
        }

        public async Task<RespuestaModel> InsertarAsync(UsuariosMaestroModel model, int fiIDUsuarioAccion)
        {
            var respusta = new RespuestaModel();
            
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                var aspUsuario = await _aspIdentityUsuarios.InsertarAsync(model);
                if (aspUsuario.fbSucces)
                {
                    model.fcIdAspNetUser = aspUsuario.ModeloData?.fcIdAspNetUser;
                    respusta = await _usuariosMaestro.InsertarAsync(model);

                }else
                {
                    respusta = new RespuestaModel { fiCodigo = -1, fcMensaje = aspUsuario.fcMensaje, fjData = aspUsuario.fjData };
                }

                return respusta;
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Usuarios" };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(UsuariosMaestroModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _usuariosMaestro.ActualizarAsync(model);
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Urgencia" };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiId, int fiIDUsuarioAccion)
        {
            try
            {
                var respuesta = await _usuariosMaestro.EliminarAsync(fiId, fiIDUsuarioAccion);
                return respuesta;
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Urgencia" };
            }
        }
        public async Task<RespuestaModel> CambiarContraseña(UsuariosMaestroModel model)
        {
            var respusta = new RespuestaModel();
            try
            {
                
                var respuesta = await _aspIdentityUsuarios.CambiarContraseniaAsync(model);
                //if (respuesta.fbSucces) 
                //{
                //    respuesta = new RespuestaModel { fiCodigo = respuesta.fiCodigo, fcMensaje = respuesta.fcMensaje, fjData = respuesta.fjData,fbSucces = true };
                //}

                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al Cambiar Contraseña",fbSucces = false };
            }
        }

        public async Task<RespuestaModel> Cambiar_Rol(UsuariosMaestroModel model)
        {
            try
            {
                return await _usuariosMaestro.Cambiar_Rol(model);
            }
            catch (Exception ex)
            {

                return new RespuestaModel { fiCodigo = 500, fcMensaje = "Error al querer cambiar Rol", fbSucces = false };
            }
        }


    }
}
