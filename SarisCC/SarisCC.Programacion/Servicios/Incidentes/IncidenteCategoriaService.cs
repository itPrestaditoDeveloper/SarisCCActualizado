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
    public class IncidenteCategoriaService
    {
        private readonly IncidenteCategoriasRepository _repo;
        public IncidenteCategoriaService(IncidenteCategoriasRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<IncidenteCategoriasModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteCategoriasModel>(); 
            }
            catch 
            { 
                return Array.Empty<IncidenteCategoriasModel>(); 
            }
        }

        public async Task<IncidenteCategoriasModel?> ObtenerPorIDAsync(int fiIDCategoria)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDCategoria); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidenteCategoriasModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Categoría" }; 
            }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidenteCategoriasModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Categoría" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDCategoria, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDCategoria, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Categoría" }; 
            }
        }
    }
}
