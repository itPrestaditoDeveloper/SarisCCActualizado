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
    public class IncidenteTipoBitacoraService
    {
        private readonly IncidenteTipoBitacoraRepository _repo;
        public IncidenteTipoBitacoraService(IncidenteTipoBitacoraRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<TipoBitacoraModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<TipoBitacoraModel>(); 
            }
            catch 
            { 
                return Array.Empty<TipoBitacoraModel>(); 
            }
        }

        public async Task<TipoBitacoraModel?> ObtenerPorIDAsync(int fiIDTipoBitacora)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDTipoBitacora); 
            }
            catch 
            {
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(TipoBitacoraModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Tipo de Bitácora" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(TipoBitacoraModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Tipo de Bitácora" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDTipoBitacora, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDTipoBitacora, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Tipo de Bitácora" }; 
            }
        }
    }
}
