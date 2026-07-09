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
    public class ConfiguracionInfraestructuraCIRepository
    {
        //sp_ConfiguracionesDeInfraestructuraCi_Filtro
        private readonly IConfiguration _confi;
        public ConfiguracionInfraestructuraCIRepository(IConfiguration confi)
        {
            _confi = confi;
        }

        public async Task<IEnumerable<CIConfiguracionInfraestructuraModel>> ListarAsync()
        {
            using var db = new SqlConnection(_confi.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            var result = await db.QueryAsync<CIConfiguracionInfraestructuraModel>(NombreProcedimientos.sp_ConfiguracionesDeInfraestructuraCi_Filtro, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;
        }

        public async Task<IEnumerable<CIConfiguracionInfraestructuraModel>> ConfiguracionFiltro(CIConfiguracionInfraestructuraModel modelo)
        {
            await using var db = new SqlConnection(_confi.GetConnectionString(AccesosDatos.SarrisConeccion));
            await db.OpenAsync();
            var p = new DynamicParameters();
            p.Add("@piIDCI", modelo.fiIDCI);
            p.Add("@piIDPais", modelo.fiIDPais);
            p.Add("@piIDRegion", modelo.fiIDRegion);
            p.Add("@piIDCiudad", modelo.fiIDCiudad);
            var result = await db.QueryAsync<CIConfiguracionInfraestructuraModel>(NombreProcedimientos.sp_ConfiguracionesDeInfraestructuraCi_Filtro, p, commandType: CommandType.StoredProcedure);
            await db.CloseAsync();
            return result;            

        }
    }
}
