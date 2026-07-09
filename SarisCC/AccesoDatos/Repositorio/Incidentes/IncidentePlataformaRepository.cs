using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos;

namespace SarisCC.AccesoDatos.Repositorio.Incidentes
{
    public class IncidentePlataformaRepository
    {
        private readonly IConfiguration _config;

        public IncidentePlataformaRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidentePlataformasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombrePlataforma", modelo.fcNombrePlataforma);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Plataformas_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidentePlataformasModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPlataforma", modelo.fiIDPlataforma);
            p.Add("@pcNombrePlataforma", modelo.fcNombrePlataforma);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Plataformas_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPlataforma, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPlataforma", fiIDPlataforma);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Plataformas_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidentePlataformasModel> ObtenerPorIDAsync(int fiIDPlataforma)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPlataforma", fiIDPlataforma);
            var result = await db.QueryFirstOrDefaultAsync<IncidentePlataformasModel>(NombreProcedimientos.sp_Incidente_Plataformas_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidentePlataformasModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidentePlataformasModel>(NombreProcedimientos.sp_Incidente_Plataformas_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
