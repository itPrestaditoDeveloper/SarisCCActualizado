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
    public class IncidenteTipoIncidenteSolucionRepository
    {
        private readonly IConfiguration _config;

        public IncidenteTipoIncidenteSolucionRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(TipoIncidenteSolucionModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreTipoSolucion", modelo.fcNombreTipo);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIDCategoriaResolucion", modelo.fiIDCategoriaResolucion);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Solucion_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoIncidenteSolucionModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoSolucion", modelo.fiIDTipoIncidenteSolucion);
            p.Add("@pcNombreTipoSolucion", modelo.fcNombreTipo);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIDCategoriaResolucion", modelo.fiIDCategoriaResolucion);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Solucion_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDSolucion, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoSolucion", fiIDSolucion);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Tipo_Incidente_Solucion_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<TipoIncidenteSolucionModel> ObtenerPorIDAsync(int fiIDSolucion)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDTipoSolucion", fiIDSolucion);
            var result = await db.QueryFirstOrDefaultAsync<TipoIncidenteSolucionModel>(NombreProcedimientos.sp_Tipo_Incidente_Solucion_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<TipoIncidenteSolucionModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<TipoIncidenteSolucionModel>(NombreProcedimientos.sp_Tipo_Incidente_Solucion_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
