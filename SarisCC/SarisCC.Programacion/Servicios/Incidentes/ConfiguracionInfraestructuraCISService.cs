using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Incidentes
{
    public class ConfiguracionInfraestructuraCISService
    {
        private readonly ConfiguracionInfraestructuraCIRepository _configuracionInfraestructuraCI;
        public ConfiguracionInfraestructuraCISService(ConfiguracionInfraestructuraCIRepository configuracionInfraestructuraCI)
        {
            _configuracionInfraestructuraCI = configuracionInfraestructuraCI;
        }

        public async Task<IEnumerable<CIConfiguracionInfraestructuraModel>> FiltrarAsync(CIConfiguracionInfraestructuraModel modal)
        {
            try
            {
                return await _configuracionInfraestructuraCI.ConfiguracionFiltro(modal) ?? Array.Empty<CIConfiguracionInfraestructuraModel>();
            }
            catch (Exception ex)
            {
                return Array.Empty<CIConfiguracionInfraestructuraModel>();
            }
        } 
    }
}
