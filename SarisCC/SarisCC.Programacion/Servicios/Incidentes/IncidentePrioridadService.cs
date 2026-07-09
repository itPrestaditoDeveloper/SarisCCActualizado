using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Incidentes
{
    public class IncidentePrioridadService
    {
        //IncidentePrioridadRepository
        private readonly IncidentePrioridadRepository _repo;
        public IncidentePrioridadService(IncidentePrioridadRepository repo) 
        { 
            _repo = repo; 
        }
        public async Task<IEnumerable<IncidentePrioridadModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<IncidentePrioridadModel>(); 
            }
            catch 
            { 
                return Array.Empty<IncidentePrioridadModel>(); 
            }
        }

        public async Task<IncidentePrioridadModel?> ObtenerPorIDAsync(int fiIDPrioridad)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDPrioridad); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidentePrioridadModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Prioridad" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidentePrioridadModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Prioridad" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPrioridad, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDPrioridad, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Prioridad" }; 
            }
        }
    }
}
