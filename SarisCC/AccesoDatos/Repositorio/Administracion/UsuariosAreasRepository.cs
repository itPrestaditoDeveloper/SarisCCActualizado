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
    public class UsuariosAreasRepository
    {
        private readonly IConfiguration _config;

        public UsuariosAreasRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> UsuariosAreasInsertarAsync(AreasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@pcNombreArea", modelo.fcNombreArea);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@pcCorreoElectronico", modelo.fcCorreoElectronico);
            p.Add("@piUsuarioResponsable", modelo.fiUsuarioResponsable);
            p.Add("@piNivel", modelo.fiNivel);
            p.Add("@piIDGerencia", modelo.fiIDGerencia);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosAreas_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> UsuariosAreasActualizarAsync(AreasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDArea", modelo.fiIdArea);
            p.Add("@pcNombreArea", modelo.fcNombreArea);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@pcCorreoElectronico", modelo.fcCorreoElectronico);
            p.Add("@piUsuarioResponsable", modelo.fiUsuarioResponsable);
            p.Add("@piNivel", modelo.fiNivel);
            p.Add("@piIDGerencia", modelo.fiIDGerencia);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosAreas_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> UsuariosAreasEliminarAsync(int fiIdArea, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();

            var p = new DynamicParameters();
            p.Add("@piIDArea", fiIdArea, DbType.Int32);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador, DbType.Int32);

            return await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosAreas_Eliminar,p,commandType: CommandType.StoredProcedure);
        }

        public async Task<AreasModel> UsuariosAreasObtenerPorIDAsync(int fiIdArea)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDArea", fiIdArea, DbType.Int32);
            var result = await db.QueryFirstOrDefaultAsync<AreasModel>(NombreProcedimientos.sp_UsuariosAreas_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<AreasModel>> UsuariosAreasListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<AreasModel>(NombreProcedimientos.sp_UsuariosAreas_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<UsuariosMaestroModel>> ObtenerUsuariosPorArea(int fiIdArea)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDArea", fiIdArea, DbType.Int32);
            var result = await db.QueryAsync<UsuariosMaestroModel>(NombreProcedimientos.sp_UsuariosAreas_Obtener_Usuarios_Por_Area, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

    }
}
