using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos.DashBoard;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.DashBoard
{
    public class DashBoardPrincipalRepository
    {
        private readonly IConfiguration _config;
        public DashBoardPrincipalRepository(IConfiguration config)
        {
            _config = config;
        }
        // Helper privado para armar el parametro @piIdPais.
        // Si idPais es null o <= 0 lo enviamos como NULL al SP.
        private static DynamicParameters BuildParams(int? idPais)
        {
            var p = new DynamicParameters();
            p.Add("@piIdPais",
                  (idPais.HasValue && idPais.Value > 0) ? (object)idPais.Value : DBNull.Value,
                  DbType.Int32);
            return p;
        }

        public async Task<DashboardPrincipalModel> DashBoardPrincipalAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryFirstAsync<DashboardPrincipalModel>(
                NombreProcedimientos.sp_Dashboard_Principal,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorEstadoModel>> PorEstadoAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorEstadoModel>(
                NombreProcedimientos.sp_Dashboard_PorEstado,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorPrioridadModel>> PorPrioridadAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorPrioridadModel>(
                NombreProcedimientos.sp_Dashboard_PorPrioridad,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorAreaModel>> PorAreaAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorAreaModel>(
                NombreProcedimientos.sp_Dashboard_PorArea,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardTendenciaModel>> Tendencia30dAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardTendenciaModel>(
                NombreProcedimientos.sp_Dashboard_Tendencia30d,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorFechaEstadoModel>> PorFechaEstadoAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorFechaEstadoModel>(
                NombreProcedimientos.sp_Dashboard_PorFechaEstado,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorFechaPrioridadModel>> PorFechaPrioridadAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorFechaPrioridadModel>(
                NombreProcedimientos.sp_Dashboard_PorFechaPrioridad,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorRegionModel>> PorRegionAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorRegionModel>(
                NombreProcedimientos.sp_Dashboard_PorRegion,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<DashboardPorAreaEstadoModel>> PorAreaEstadoAsync(int? idPais = null)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPorAreaEstadoModel>(
                NombreProcedimientos.sp_Dashboard_PorAreaEstado,
                BuildParams(idPais),
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        // Nuevo: catalogo de paises para llenar el <select> del dashboard
        public async Task<IEnumerable<DashboardPaisModel>> PaisesActivosAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<DashboardPaisModel>(
                NombreProcedimientos.sp_Dashboard_Paises_Activos,
                commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }


    }
}
