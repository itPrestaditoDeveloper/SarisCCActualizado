using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Administracion
{
    public class UsuariosMaestroRepository
    {
        private readonly IConfiguration _config;

        public UsuariosMaestroRepository(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Inserta un usuario maestro.
        /// Proc: sp_UsuariosMaestro_Insertar
        /// </summary>
        public async Task<RespuestaModel> InsertarAsync(UsuariosMaestroModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();   
            //13
            var p = new DynamicParameters();
            p.Add("@pcIdAspNetUser", modelo.fcIdAspNetUser);
            p.Add("@pcIdRol", modelo.fcIdRol);
            p.Add("@pcPrimerNombre", modelo.fcPrimerNombre);
            p.Add("@pcSegundoNombre", modelo.fcSegundoNombre);
            p.Add("@pcPrimerApellido", modelo.fcPrimerApellido);
            p.Add("@pcSegundoApellido", modelo.fcSegundoApellido);
            p.Add("@pcNombreCorto", modelo.fcNombreCorto);
            p.Add("@pcCorreo", modelo.fcCorreo);
            p.Add("@piIdAreaAsignada", modelo.fiIdAreaAsignada);
            p.Add("@piIDPuesto", modelo.fiIDPuesto);
            p.Add("@piIDJefeInmediato", modelo.fiIDJefeInmediato);
            p.Add("@pcDocumentoIdentificacion", modelo.fcDocumentoIdentificacion);
            p.Add("@pcTelefonoMovil", modelo.fcTelefonoMovil);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosMaestro_Insertar,p,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(UsuariosMaestroModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDUsuario", modelo.fiIDUsuario);
            p.Add("@pcIdAspNetUser", modelo.fcIdAspNetUser);
            p.Add("@pcPrimerNombre", modelo.fcPrimerNombre);
            p.Add("@pcSegundoNombre", modelo.fcSegundoNombre);
            p.Add("@pcPrimerApellido", modelo.fcPrimerApellido);
            p.Add("@pcSegundoApellido", modelo.fcSegundoApellido);
            p.Add("@pcNombreCorto", modelo.fcNombreCorto);
            p.Add("@pcCorreo", modelo.fcCorreo);
            p.Add("@piIdAreaAsignada", modelo.fiIdAreaAsignada);
            p.Add("@piIDPuesto", modelo.fiIDPuesto);
            p.Add("@piIDJefeInmediato", modelo.fiIDJefeInmediato);
            p.Add("@pcDocumentoIdentificacion", modelo.fcDocumentoIdentificacion);
            p.Add("@pcTelefonoMovil", modelo.fcTelefonoMovil);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosMaestro_Actualizar,p,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDUsuario, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDUsuario", fiIDUsuario, DbType.Int32);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador, DbType.Int32);

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosMaestro_Eliminar,p,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();

            var respuesta = new RespuestaModel<UsuariosIncidentes>
            {
                fiCodigo = result.fiCodigo,
                fcMensaje = result.fcMensaje,
                fjData = result.fjData,
                fbSucces = result.fbSucces
            };

            if (!respuesta.fbSucces && !string.IsNullOrWhiteSpace(respuesta.fjData))
            {
                respuesta.ModeloData = respuesta.Modelo<UsuariosIncidentes>();
            }

            return respuesta;
        }

        public async Task<UsuariosMaestroModel?> ObtenerPorIDAsync(int fiIDUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDUsuario", fiIDUsuario, DbType.Int32);

            var result = await db.QueryFirstOrDefaultAsync<UsuariosMaestroModel>(NombreProcedimientos.sp_UsuariosMaestro_ObtenerPorID,p,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<UsuariosMaestroModel?> ObtenerPorIDAspAsync(string fcIDUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@pcIDUsuario", fcIDUsuario);

            var result = await db.QueryFirstOrDefaultAsync<UsuariosMaestroModel>(NombreProcedimientos.sp_UsuariosMaestro_ObtenerPorID_ASP, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }


        public async Task<IEnumerable<UsuariosMaestroModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var result = await db.QueryAsync<UsuariosMaestroModel>(NombreProcedimientos.sp_UsuariosMaestro_Listar,commandType: CommandType.StoredProcedure);

            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> Cambiar_Rol(UsuariosMaestroModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDUsuario", modelo.fiIDUsuario);
            p.Add("@pcIdRol", modelo.fcIdRol);
            
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosMaestro_Cambiar_Rol, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

    }
}
