using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using System.Data;

namespace SarisCC.AccesoDatos.Repositorio.Administracion
{
    public class GerenciaRepository
    {
        private readonly IConfiguration _config;
        public GerenciaRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> GerenciaInsertarAsync(GerenciasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreGerencia", modelo.fcNombreGerencia, DbType.String, ParameterDirection.Input);
            p.Add("@pcDescripcion", modelo.fcDescripcion, DbType.String, ParameterDirection.Input);
            p.Add("@piIDUsuarioResponsable", modelo.fiIDUsuarioResponsable, DbType.Int32, ParameterDirection.Input);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador, DbType.Int32, ParameterDirection.Input);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Gerencias_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
        public async Task<RespuestaModel> GerenciaActualizarAsync(GerenciasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDGerencia", modelo.fiIDGerencia, DbType.Int32, ParameterDirection.Input);
            p.Add("@pcNombreGerencia", modelo.fcNombreGerencia, DbType.String, ParameterDirection.Input);
            p.Add("@pcDescripcion", modelo.fcDescripcion, DbType.String, ParameterDirection.Input);
            p.Add("@piIDUsuarioResponsable", modelo.fiIDUsuarioResponsable, DbType.Int32, ParameterDirection.Input);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador, DbType.Int32, ParameterDirection.Input);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Gerencias_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> GerenciaEliminarAsync(int idGerencia, int idUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDGerencia", idGerencia, DbType.Int32, ParameterDirection.Input);
            p.Add("@piIdUsuarioModificador", idUsuarioModificador, DbType.Int32, ParameterDirection.Input);
            var resultado = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Gerencias_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resultado;
        }

        public async Task<GerenciasModel> GerenciaObtenerPorIDAsync(int idGerencia)
        {
            using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            db.Open();
            var p = new DynamicParameters();
            var result = await db.QueryFirstAsync<GerenciasModel>(NombreProcedimientos.sp_Gerencias_ObtenerPorID, new { piIDGerencia = idGerencia }, commandType: CommandType.StoredProcedure);
            db.Close();
            return result;
        }
        public IEnumerable<GerenciasModel> GerenciaListarAsync()
        {
            using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            db.Open();
            var result = db.Query<GerenciasModel>(NombreProcedimientos.sp_Gerencias_Listar, commandType: CommandType.StoredProcedure).ToList();
            db.Close();
            return result;
        }
    }
}
