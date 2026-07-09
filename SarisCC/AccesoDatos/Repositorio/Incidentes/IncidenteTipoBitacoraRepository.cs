using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Incidentes
{
    public class IncidenteTipoBitacoraRepository
    {
        private readonly IConfiguration _config;

        public IncidenteTipoBitacoraRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(TipoBitacoraModel  modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreTipo", modelo.fcNombreTipo);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Bitacora_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoBitacoraModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoBitacora", modelo.fiIDTipoBitacora);
            p.Add("@pcNombreTipo", modelo.fcNombreTipo);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Bitacora_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDTipoBitacora, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoBitacora", fiIDTipoBitacora);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Bitacora_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<TipoBitacoraModel> ObtenerPorIDAsync(int fiIDTipoBitacora)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoBitacora", fiIDTipoBitacora);
            var result = await db.QueryFirstOrDefaultAsync<TipoBitacoraModel>(NombreProcedimientos.sp_Tipo_Bitacora_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<TipoBitacoraModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<TipoBitacoraModel>(NombreProcedimientos.sp_Tipo_Bitacora_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
