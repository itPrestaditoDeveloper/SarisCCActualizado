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
    public class IncidentePrioridadRepository
    {
        private readonly IConfiguration _config;

        public IncidentePrioridadRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidentePrioridadModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombrePrioridad", modelo.fcNombrePrioridad);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);

            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piTiempo", modelo.fiTiempo);
            p.Add("@piNivel", modelo.fiNivel);


            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Prioridad_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidentePrioridadModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPrioridad", modelo.fiIDPrioridad);
            p.Add("@pcNombrePrioridad", modelo.fcNombrePrioridad);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piTiempo", modelo.fiTiempo);
            p.Add("@piNivel", modelo.fiNivel);

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Prioridad_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPrioridad, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPrioridad", fiIDPrioridad);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Prioridad_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidentePrioridadModel> ObtenerPorIDAsync(int fiIDPrioridad)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPrioridad", fiIDPrioridad);
            var result = await db.QueryFirstOrDefaultAsync<IncidentePrioridadModel>(NombreProcedimientos.sp_Incidente_Prioridad_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidentePrioridadModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidentePrioridadModel>(NombreProcedimientos.sp_Incidente_Prioridad_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
