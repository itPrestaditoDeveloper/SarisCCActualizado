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
    public class RegionesRepository
    {
        private readonly IConfiguration _config;
        public RegionesRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(RegionesModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreRegion", modelo.fcNombreRegion);
            p.Add("@piIDPais", modelo.fiIDPais);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Regiones_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(RegionesModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDRegion", modelo.fiIDRegion);
            p.Add("@pcNombreRegion", modelo.fcNombreRegion);
            p.Add("@piIDPais", modelo.fiIDPais);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Regiones_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int id, int idUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDRegion", id);
            p.Add("@piIdUsuarioModificador", idUsuario);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Regiones_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RegionesModel> ObtenerPorIDAsync(int id)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryFirstOrDefaultAsync<RegionesModel>(NombreProcedimientos.sp_Regiones_ObtenerPorID, new { piIDRegion = id }, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<RegionesModel>> ObtenerPorIDPaisAsync(int fiIdPais)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIdPais", fiIdPais);
            var result = await db.QueryAsync<RegionesModel>(NombreProcedimientos.sp_Regiones_Listar_Por_Paises, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<RegionesModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<RegionesModel>(NombreProcedimientos.sp_Regiones_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
