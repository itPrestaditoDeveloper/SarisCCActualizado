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
    public class ClasificacionCIService
    {
        private readonly ClasificacionCIRepository _repo;
        public ClasificacionCIService(ClasificacionCIRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<ClasificacionCIModel>> ListadoAsync(CancellationToken ct = default)
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<ClasificacionCIModel>(); 
            }
            catch(Exception ex)
            { 
                return Array.Empty<ClasificacionCIModel>(); 
            }
        }

        public async Task<ClasificacionCIModel?> ObtenerPorIDAsync(int fiIDClasificacionCI)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDClasificacionCI); 
            }
            catch (Exception ex)
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(ClasificacionCIModel model)
        {
            try
            {
                //model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch(Exception ex) 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Clasificación CI" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(ClasificacionCIModel model)
        {
            try
            {
                //model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch (Exception ex)
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Clasificación CI" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDClasificacionCI, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDClasificacionCI, fiIDUsuarioAccion); 
            }
            
            catch (Exception ex)
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Clasificación CI" }; 
            }
        }
    }
}
