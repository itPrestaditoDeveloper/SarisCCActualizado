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
    public class IncidenteCategoriasResolucionRepository
    {
        private readonly IConfiguration _config;

        public IncidenteCategoriasResolucionRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteCategoriasResolucionModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreCategoria", modelo.fcNombreCategoria);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Categorias_Resolucion_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteCategoriasResolucionModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDCategoriaResolucion", modelo.fiIDCategoriaResolucion);
            p.Add("@pcNombreCategoria", modelo.fcNombreCategoria);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Categorias_Resolucion_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDCategoriaResolucion, int fiIdUsuarioModificador)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDCategoriaResolucion", fiIDCategoriaResolucion);
            p.Add("@piIdUsuarioModificador", fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_Incidente_Categorias_Resolucion_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IncidenteCategoriasResolucionModel> ObtenerPorIDAsync(int fiIDCategoriaResolucion)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDCategoriaResolucion", fiIDCategoriaResolucion);
            var result = await db.QueryFirstOrDefaultAsync<IncidenteCategoriasResolucionModel>(NombreProcedimientos.sp_Incidente_Categorias_Resolucion_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<IncidenteCategoriasResolucionModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<IncidenteCategoriasResolucionModel>(NombreProcedimientos.sp_Incidente_Categorias_Resolucion_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }
    }
}
