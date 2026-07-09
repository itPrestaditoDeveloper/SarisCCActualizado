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
    public class IncidenteTipoIncidenteService
    {
        private readonly IncidenteTipoIncidenteRepository _repo;
        public IncidenteTipoIncidenteService(IncidenteTipoIncidenteRepository repo) 
        {
            _repo = repo; 
        }

        public async Task<IEnumerable<TipoIncidenteModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<TipoIncidenteModel>(); 
            }
            catch 
            { 
                return Array.Empty<TipoIncidenteModel>(); 
            }
        }

        public async Task<TipoIncidenteModel?> ObtenerPorIDAsync(int fiIDTipoIncidente)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDTipoIncidente); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(TipoIncidenteModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Tipo de Incidente" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoIncidenteModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Tipo de Incidente" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDTipoIncidente, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDTipoIncidente, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Tipo de Incidente" }; 
            }
        }
    }
}
