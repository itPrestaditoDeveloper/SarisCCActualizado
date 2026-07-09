using AccesoDatos;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Administracion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Repositorio.Administracion
{
    public class UsuariosPuestoRepository
    {
        private readonly IConfiguration _config;

        public UsuariosPuestoRepository(IConfiguration config)
        {
            _config = config;
        }


        public async Task<RespuestaModel> InsertarAsync(PuestosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombrePuesto", modelo.fcNombrePuesto);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosPuestos_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(PuestosModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPuesto", modelo.fiIDPuesto);
            p.Add("@pcNombrePuesto", modelo.fcNombrePuesto);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosPuestos_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int idPuesto, int idUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDPuesto", idPuesto);
            p.Add("@piIdUsuarioModificador", idUsuario);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosPuestos_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<PuestosModel> ObtenerPorIDAsync(int id)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryFirstOrDefaultAsync<PuestosModel>(NombreProcedimientos.sp_UsuariosPuestos_ObtenerPorID,new { piIDPuesto = id },commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<PuestosModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var resutl = await db.QueryAsync<PuestosModel>(NombreProcedimientos.sp_UsuariosPuestos_Listar,commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return resutl;
        }

    }
}
