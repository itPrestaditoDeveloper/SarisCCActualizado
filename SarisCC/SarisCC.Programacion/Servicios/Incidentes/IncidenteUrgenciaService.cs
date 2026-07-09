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
    public class IncidenteUrgenciaService
    {
        private readonly IncidenteUrgenciaRepository _repo;
        public IncidenteUrgenciaService(IncidenteUrgenciaRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<IncidenteUrgenciaModel>> ListadoAsync()
        {
            try
            {
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteUrgenciaModel>();
            }
            catch
            {
                return Array.Empty<IncidenteUrgenciaModel>();
            }
        }

        public async Task<IncidenteUrgenciaModel?> ObtenerPorIDAsync(int fiIDUrgencia)
        {
            try
            {
                if (fiIDUrgencia <= 0) return null; return await _repo.ObtenerPorIDAsync(fiIDUrgencia);
            }
            catch
            {
                return null;
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteUrgenciaModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Urgencia" };
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteUrgenciaModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Urgencia" };
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDUrgencia, int fiIDUsuarioAccion)
        {
            try
            {
                return await _repo.EliminarAsync(fiIDUrgencia, fiIDUsuarioAccion);
            }
            catch
            {
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Urgencia" };
            }
        }
    }
}
