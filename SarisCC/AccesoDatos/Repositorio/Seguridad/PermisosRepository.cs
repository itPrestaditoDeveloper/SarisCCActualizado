using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos.Localizacion;
using SarisCC.AccesoDatos.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SarisCC.AccesoDatos.Modelos.Seguridad;
using SarisCC.AccesoDatos.Propiedades;

namespace SarisCC.AccesoDatos.Repositorio.Seguridad
{
    public class PermisosRepository
    {
        private readonly IConfiguration _config;
        public PermisosRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            
            p.Add("@pcTipo", modelo.fcTipo);
            p.Add("@pcValor", modelo.fcValor);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosCatalogo_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcTipo", modelo.fcTipo);
            p.Add("@pcValor", modelo.fcValor);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosCatalogo_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

        public async Task<RespuestaModel> EliminarAsync(int FiId, int fiIdUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", FiId);
            p.Add("@piIdUsuarioModificador", fiIdUsuario);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosCatalogo_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

        public async Task<PermisosModel> ObtenerPorIDAsync(int fiId)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", fiId);
            var result = await db.QueryFirstOrDefaultAsync<PermisosModel>(NombreProcedimientos.sp_PermisosCatalogo_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<PermisosModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var resul = await db.QueryAsync<PermisosModel>(NombreProcedimientos.sp_PermisosCatalogo_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resul;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///

        public async Task<RespuestaModel> Asignar_Permisos_Al_Rol_Masivo(string fcIdRol,List<PermisosModel> modelo)
        {

            var ftPermisos = MapeadorGlobal.Mapper.Map<List<PermisosTVP>>(modelo);

            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcRoleId", fcIdRol);
            p.Add("@ptPermisos", ftPermisos.ToDataTable().AsTableValuedParameter("tt_Permisos"));
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_AspNetRoleClaims_InsertarDesdePermisosTVP, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

        public async Task<RespuestaModel> Asignar_Permiso_Al_Rol(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcRoleId", modelo.fcRoleId);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosRol_Asignar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

        public async Task<RespuestaModel> Quitar_Permiso_Al_Rol(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcRoleId", modelo.fcRoleId);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosRol_Quitar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }
        public async Task<IEnumerable<PermisosModel>> Listado_Permisos_Por_Rol(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcRoleId", modelo.fcRoleId);
            var resutl = await db.QueryAsync<PermisosModel>(NombreProcedimientos.sp_PermisosRol_Listar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }
        ////--------------
        public async Task<RespuestaModel> Asignar_Permiso_Al_Usuario(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcUserId", modelo.fcRoleId);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosUsuario_Asignar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }
        public async Task<RespuestaModel> Quitar_Permiso_Al_Usuario(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcUserId", modelo.fcRoleId);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_PermisosUsuario_Quitar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }
        public async Task<IEnumerable<PermisosModel>> Listado_Permiso_Por_Usuario(PermisosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPermiso", modelo.fiIDPermiso);
            p.Add("@pcUserId", modelo.fcRoleId);
            p.Add("@piIdUsuarioAccion", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryAsync<PermisosModel>(NombreProcedimientos.sp_PermisosUsuario_Listar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }


    }
}
