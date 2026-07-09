using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos;

namespace SarisCC.AccesoDatos.Repositorio.Administracion
{
    public class UsuariosNivelSoporteRepository
    {
        private readonly IConfiguration _config;

        public UsuariosNivelSoporteRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<RespuestaModel> InsertarAsync(UsuariosNivelesSoporteModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@pcNombreNivel", modelo.fcNombreNivel);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioCreador", modelo.fiIdUsuarioCreador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosNivelesSoporte_Insertar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> ActualizarAsync(UsuariosNivelesSoporteModel modelo)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDNivel", modelo.fiIDNivel);
            p.Add("@pcNombreNivel", modelo.fcNombreNivel);
            p.Add("@pcDescripcion", modelo.fcDescripcion);
            p.Add("@piIdUsuarioModificador", modelo.fiIdUsuarioModificador);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosNivelesSoporte_Actualizar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIdNivel, int fiIdUsuario)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDNivel", fiIdNivel);
            p.Add("@piIdUsuarioModificador", fiIdUsuario);
            var result = await db.QueryFirstAsync<RespuestaModel>(NombreProcedimientos.sp_UsuariosNivelesSoporte_Eliminar, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<UsuariosNivelesSoporteModel> ObtenerPorIDAsync(int fiid)
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            var p = new DynamicParameters();
            p.Add("piIDNivel", fiid);
            await db.OpenAsync();
            var result = await db.QueryFirstOrDefaultAsync<UsuariosNivelesSoporteModel>(NombreProcedimientos.sp_UsuariosNivelesSoporte_ObtenerPorID, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<UsuariosNivelesSoporteModel>> ListarAsync()
        {
            await using var db = new SqlConnection(_config.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var result = await db.QueryAsync<UsuariosNivelesSoporteModel>(NombreProcedimientos.sp_UsuariosNivelesSoporte_Listar, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }


    }
}
