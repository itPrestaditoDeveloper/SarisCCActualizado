using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SarisCC.AccesoDatos.Repositorio.Incidentes;

namespace SarisCC.Programacion.Servicios.Incidentes
{
    public class IncidenteTipoIncidenteSolucionService
    {
        private readonly IncidenteTipoIncidenteSolucionRepository _repo;
        public IncidenteTipoIncidenteSolucionService(IncidenteTipoIncidenteSolucionRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<TipoIncidenteSolucionModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<TipoIncidenteSolucionModel>(); 
            }
            catch 
            { 
                return Array.Empty<TipoIncidenteSolucionModel>(); 
            }
        }

        public async Task<TipoIncidenteSolucionModel?> ObtenerPorIDAsync(int fiIDTipoIncidenteSolucion)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDTipoIncidenteSolucion); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(TipoIncidenteSolucionModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Tipo de Incidente Solución" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoIncidenteSolucionModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Tipo de Incidente Solución" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDTipoIncidenteSolucion, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDTipoIncidenteSolucion, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Tipo de Incidente Solución" }; 
            }
        }
    }
}
