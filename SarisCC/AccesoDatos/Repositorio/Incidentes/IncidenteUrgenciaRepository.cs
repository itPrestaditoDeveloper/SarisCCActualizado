using AccesoDatos;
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

namespace SarisCC.AccesoDatos.Repositorio.Incidentes
{
    public class IncidenteUrgenciaRepository
    {
        private readonly IConfiguration _config;

        public IncidenteUrgenciaRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteUrgenciaModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreUrgencia", modelo.fcNombreUrgencia);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piTiempo", modelo.fiTiempo);
            p.Add("@piNivel", modelo.fiNivel);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Urgencia_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteUrgenciaModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDUrgencia", modelo.fiIDUrgencia);
            p.Add("@pcNombreUrgencia", modelo.fcNombreUrgencia);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piTiempo", modelo.fiTiempo);
            p.Add("@piNivel", modelo.fiNivel);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Urgencia_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDUrgencia, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDUrgencia", fiIDUrgencia);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Urgencia_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidenteUrgenciaModel> ObtenerPorIDAsync(int fiIDUrgencia)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDUrgencia", fiIDUrgencia);
            var result = await db.QueryFirstOrDefaultAsync<IncidenteUrgenciaModel>(NombreProcedimientos.sp_Incidente_Urgencia_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidenteUrgenciaModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidenteUrgenciaModel>(NombreProcedimientos.sp_Incidente_Urgencia_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
