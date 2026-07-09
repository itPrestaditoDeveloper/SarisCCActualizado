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
    public class IncidenteTipoIncidenteRepository
    {
        private readonly IConfiguration _config;

        public IncidenteTipoIncidenteRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(TipoIncidenteModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreTipo", modelo.fcNombreTipo);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIDCategoria", modelo.fiIDCategoria);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoIncidenteModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoIncidente", modelo.fiIDTipoIncidente);
            p.Add("@pcNombreTipo", modelo.fcNombreTipo);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIDCategoria", modelo.fiIDCategoria);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDTipoIncidente, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoIncidente", fiIDTipoIncidente);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<TipoIncidenteModel> ObtenerPorIDAsync(int fiIDTipoIncidente)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoIncidente", fiIDTipoIncidente);
            var result = await db.QueryFirstOrDefaultAsync<TipoIncidenteModel>(NombreProcedimientos.sp_Tipo_Incidente_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<TipoIncidenteModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<TipoIncidenteModel>(NombreProcedimientos.sp_Tipo_Incidente_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
