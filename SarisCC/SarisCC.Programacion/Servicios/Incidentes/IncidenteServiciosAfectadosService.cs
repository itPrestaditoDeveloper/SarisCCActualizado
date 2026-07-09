using SarisCC.AccesoDatos.Modelos.Incidentes;
using SarisCC.AccesoDatos.Modelos;
using SarisCC.AccesoDatos.Repositorio.Incidentes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.Incidentes
{
    public class IncidenteServiciosAfectadosService
    {
        private readonly IncidenteServiciosAfectadosRepository _repo;
        public IncidenteServiciosAfectadosService(IncidenteServiciosAfectadosRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<ServiciosAfectadosModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<ServiciosAfectadosModel>(); 
            }
            catch 
            { 
                return Array.Empty<ServiciosAfectadosModel>(); 
            }
        }

        public async Task<ServiciosAfectadosModel?> ObtenerPorIDAsync(int fiIDServicioAfectado)
        {
            try 
            { 
                if (fiIDServicioAfectado <= 0) return null; return await _repo.ObtenerPorIDAsync(fiIDServicioAfectado); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(ServiciosAfectadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Servicios Afectados" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(ServiciosAfectadosModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Servicios Afectados" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDServicioAfectado, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDServicioAfectado, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Servicios Afectados" }; 
            }
        }

    }
}
