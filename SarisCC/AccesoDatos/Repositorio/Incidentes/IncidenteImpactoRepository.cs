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
    public class IncidenteImpactoRepository
    {
        private readonly IConfiguration _config;

        public IncidenteImpactoRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteImpactoModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreImpacto", modelo.fcNombreImpacto);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piValor", modelo.fiValor);
            p.Add("@piNivel", modelo.fiNivel);

            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Impacto_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteImpactoModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDImpacto", modelo.fiIDImpacto);
            p.Add("@pcNombreImpacto", modelo.fcNombreImpacto);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piValor", modelo.fiValor);
            p.Add("@piNivel", modelo.fiNivel);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Impacto_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDImpacto, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDImpacto", fiIDImpacto);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Impacto_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidenteImpactoModel> ObtenerPorIDAsync(int fiIDImpacto)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDImpacto", fiIDImpacto);
            var result = await db.QueryFirstOrDefaultAsync<IncidenteImpactoModel>(NombreProcedimientos.sp_Incidente_Impacto_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidenteImpactoModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidenteImpactoModel>(NombreProcedimientos.sp_Incidente_Impacto_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
