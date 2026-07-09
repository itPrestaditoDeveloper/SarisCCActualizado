using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Repositorio.GeoLocalizacion;
using SarisCC.AccesoDatos.Repositorio.Seguridad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SarisCC.AccesoDatos.Modelos.Seguridad;

namespace SarisCC.Programacion.Servicios.Seguridad
{
    public class PermisosService
    {
        private readonly PermisosRepository _permisosRepository;
        public PermisosService(PermisosRepository permisosRepository)
        {
            _permisosRepository = permisosRepository;
        }

        public async Task<IEnumerable<PermisosModel>> ListarAsync()
        {
            try
            {
                var result = await _permisosRepository.ListarAsync();
                return result ?? Array.Empty<PermisosModel>();
            }
            catch (Exception)
            {
                return Array.Empty<PermisosModel>();
            }
        }

        public async Task<PermisosModel?> ObtenerPorIDAsync(int fiID)
        {
            try
            {
                if (fiID <= 0) return null;
                var result = await _permisosRepository.ObtenerPorIDAsync(fiID);
                return result;
            }
            catch (Exception)
            {
                return new PermisosModel();
            }
        }

        public async Task<RespuestaModel> InsertarAsync(PermisosModel model)
        {
            try
            {
                var result = await _permisosRepository.InsertarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Insertar en País", fjData = null };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(PermisosModel model)
        {
            try
            {
                var result = await _permisosRepository.ActualizarAsync(model);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Editar en País", fjData = null };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPais, int fiIdUsuarioModificador)
        {
            try
            {
                var result = await _permisosRepository.EliminarAsync(fiIDPais, fiIdUsuarioModificador);
                return result;
            }
            catch (Exception)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Desconocido al Eliminar en País", fjData = null };
            }
        }




        ////////////////
        ///
        public async Task<RespuestaModel> Asignar_Permiso_Al_Rol(PermisosModel modelo)
        {
            try
            {
                var respuesta = await _permisosRepository.Asignar_Permiso_Al_Rol(modelo);
                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel { fiCodigo = -1,fcMensaje= "Error Al asingar Permisos al Rol",fbSucces = false };
            }
        }
        public async Task<RespuestaModel> Quitar_Permiso_Al_Rol(PermisosModel modelo)
        {
            try
            {
                var respuesta = await _permisosRepository.Quitar_Permiso_Al_Rol(modelo);
                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel { fiCodigo = -1,fcMensaje= "Error Al asingar Permisos al Rol",fbSucces = false };
            }
        }

        public async Task<IEnumerable<PermisosModel>> Listado_Permisos_Por_RolAsync(PermisosModel modelo)
        {
            try
            {
                var result = await _permisosRepository.Listado_Permisos_Por_Rol(modelo);
                return result ?? Array.Empty<PermisosModel>();
            }
            catch (Exception)
            {
                return Array.Empty<PermisosModel>();
            }
        }

        ///

        public async Task<RespuestaModel> Asignar_Permiso_Al_Usuario(PermisosModel modelo)
        {
            try
            {
                var respuesta = await _permisosRepository.Asignar_Permiso_Al_Usuario(modelo);
                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Al asingar Permisos al Rol", fbSucces = false };
            }
        }
        public async Task<RespuestaModel> Quitar_Permiso_Al_Usuario(PermisosModel modelo)
        {
            try
            {
                var respuesta = await _permisosRepository.Quitar_Permiso_Al_Usuario(modelo);
                return respuesta;
            }
            catch (Exception ex)
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error Al asingar Permisos al Rol", fbSucces = false };
            }
        }
        public async Task<IEnumerable<PermisosModel>> Listado_Permisos_Por_UsuarioAsync(PermisosModel modelo)
        {
            try
            {
                var result = await _permisosRepository.Listado_Permiso_Por_Usuario(modelo);
                return result ?? Array.Empty<PermisosModel>();
            }
            catch (Exception)
            {
                return Array.Empty<PermisosModel>();
            }
        }

    }
}
