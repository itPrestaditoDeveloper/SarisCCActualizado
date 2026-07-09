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
    public class IncidenteMotivoEstadoService
    {
        private readonly IncidenteMotivosEstadosRepository _repo;
        public IncidenteMotivoEstadoService(IncidenteMotivosEstadosRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<IncidenteMotivosEstadosModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteMotivosEstadosModel>(); 
            }
            catch 
            {
                return Array.Empty<IncidenteMotivosEstadosModel>(); 
            }
        }

        public async Task<IncidenteMotivosEstadosModel?> ObtenerPorIDAsync(int fiIDMotivoEstado)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDMotivoEstado); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteMotivosEstadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Motivo Estado" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteMotivosEstadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Motivo Estado" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDMotivoEstado, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDMotivoEstado, fiIDUsuarioAccion); 
            }
            catch 
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Motivo Estado" }; 
            }
        }
    }
}
