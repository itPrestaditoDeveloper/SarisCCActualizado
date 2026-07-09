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
    public class IncidenteImpactoService
    {
        //
        private readonly IncidenteImpactoRepository _repo;
        public IncidenteImpactoService(IncidenteImpactoRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<IncidenteImpactoModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteImpactoModel>(); 
            }
            catch 
            { 
                return Array.Empty<IncidenteImpactoModel>(); 
            }
        }

        public async Task<IncidenteImpactoModel?> ObtenerPorIDAsync(int fiIDImpacto)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDImpacto); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteImpactoModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Impacto" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteImpactoModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Impacto" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDImpacto, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDImpacto, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Impacto" }; 
            }
        }
    }
}
