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
    public class IncidenteCategoriaResolucionService
    {
        private readonly IncidenteCategoriasResolucionRepository _repo;
        public IncidenteCategoriaResolucionService(IncidenteCategoriasResolucionRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<IncidenteCategoriasResolucionModel>> ListadoAsync()
        {
            try
            {
                return await _repo.ListarAsync() ?? Array.Empty<IncidenteCategoriasResolucionModel>();
            }
            catch
            {
                return Array.Empty<IncidenteCategoriasResolucionModel>();
            }
        }

        public async Task<IncidenteCategoriasResolucionModel?> ObtenerPorIDAsync(int fiIDCategoria)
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

        public async Task<RespuestaModel> InsertarAsync(IncidenteCategoriasResolucionModel model, int fiIDUsuarioAccion)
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

        public async Task<RespuestaModel> ActualizarAsync(IncidenteCategoriasResolucionModel model, int fiIDUsuarioAccion)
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
