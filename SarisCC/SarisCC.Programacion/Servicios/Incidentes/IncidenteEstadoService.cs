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
    public class IncidenteEstadoService
    {
        //IncidenteEstadosRepository
        private readonly IncidenteEstadosRepository _repo;
        public IncidenteEstadoService(IncidenteEstadosRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<IncidenteEstadosModel>> ListadoAsync()
        {
            try
            {
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteEstadosModel>();
            }
            catch
            {
                return Array.Empty<IncidenteEstadosModel>();
            }
        }

        public async Task<IncidenteEstadosModel?> ObtenerPorIDAsync(int fiIDEstado)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDEstado); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteEstadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Estado" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteEstadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Estado" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDEstado, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDEstado, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Estado" }; 
            }
        }
    }
}
