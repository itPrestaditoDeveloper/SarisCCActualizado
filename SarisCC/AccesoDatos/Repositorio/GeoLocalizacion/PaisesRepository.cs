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
using AccesoDatos;

namespace SarisCC.AccesoDatos.Repositorio.GeoLocalizacion
{
    public class PaisesRepository
    {
        private readonly IConfiguration _config;
        public PaisesRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(PaisesModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombrePais", modelo.fcNombrePais, DbType.String, ParameterDirection.Input);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador, DbType.String, ParameterDirection.Input);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Paises_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(PaisesModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPais", modelo.fiIDPais);
            p.Add("@pcNombrePais", modelo.fcNombrePais);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Paises_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

        public async Task<RespuestaModel> EliminarAsync(int id, int idUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPais", id);
            p.Add("@piIdUsuarioModificador", idUsuario);
            var resutl = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Paises_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl; 
        }

        public async Task<PaisesModel> ObtenerPorIDAsync(int id)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryFirstOrDefaultAsync<PaisesModel>(NombreProcedimientos.sp_Paises_ObtenerPorID, new { piIDPais = id }, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<PaisesModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var resul = await db.QueryAsync<PaisesModel>(NombreProcedimientos.sp_Paises_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resul;
        }
    }
}
