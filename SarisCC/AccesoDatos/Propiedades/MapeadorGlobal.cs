using AutoMapper;
using SarisCC.AccesoDatos.Modelos.Incidentes.ModelosTipoTablaSQL;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SarisCC.AccesoDatos.Modelos.Seguridad;

namespace SarisCC.AccesoDatos.Propiedades
{
    public class MapeadorGlobal
    {
        private static IMapper _mapper;

        public static IMapper Mapper => _mapper ?? throw new InvalidOperationException("El mapeador no ha sido inicializado. Llama a InyeccionDependencia.MapeodeModelos() al iniciar la app.");

        public static void Inicializar()
        {
            var expression = new MapperConfigurationExpression();

            // 🔹 Aquí defines todos tus mapeos
            expression.CreateMap<IncidenteMaestroModel, IncidenteMaestroTVP>();
            expression.CreateMap<IncidenteAdjunto, IncidentesAdjuntosTVP>();
            expression.CreateMap<ServiciosAfectadosModel, IncidenteServiciosAfectadosTVP>();
            expression.CreateMap<CIConfiguracionInfraestructuraModel, IncidenteCISTVP>();
            expression.CreateMap<PermisosModel, PermisosTVP>();

            

            // 🟢 Crear LoggerFactory vacío (no es obligatorio registrar logs)
            ILoggerFactory loggerFactory = LoggerFactory.Create(builder => { });

            // 🟢 Crear configuración con loggerFactory (nuevo en AutoMapper 15)
            var config = new MapperConfiguration(expression, loggerFactory);

            // 🟢 Crear instancia del mapper global
            _mapper = new Mapper(config);
        }
    }
}
