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
    public class IncidentePlataformaService
    {
        private readonly IncidentePlataformaRepository _repo;
        public IncidentePlataformaService(IncidentePlataformaRepository repo) 
        { 
            _repo = repo; 
        }

        public async Task<IEnumerable<IncidentePlataformasModel>> ListadoAsync()
        {
            try 
            { 
                return await _repo.ListarAsync() ?? Array.Empty<IncidentePlataformasModel>(); 
            }
            catch 
            { 
                return Array.Empty<IncidentePlataformasModel>(); 
            }
        }

        public async Task<IncidentePlataformasModel?> ObtenerPorIDAsync(int fiIDPlataforma)
        {
            try 
            { 
                return await _repo.ObtenerPorIDAsync(fiIDPlataforma); 
            }
            catch 
            { 
                return null; 
            }
        }

        public async Task<RespuestaModel> InsertarAsync(IncidentePlataformasModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioCreador = fiIDUsuarioAccion;
                return await _repo.InsertarAsync(model);
            }
            catch { return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al insertar en Plataforma" }; }
        }

        public async Task<RespuestaModel> ActualizarAsync(IncidentePlataformasModel model, int fiIDUsuarioAccion)
        {
            try
            {
                model.fiIdUsuarioModificador = fiIDUsuarioAccion;
                return await _repo.ActualizarAsync(model);
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al editar en Plataforma" }; 
            }
        }

        public async Task<RespuestaModel> EliminarAsync(int fiIDPlataforma, int fiIDUsuarioAccion)
        {
            try 
            { 
                return await _repo.EliminarAsync(fiIDPlataforma, fiIDUsuarioAccion); 
            }
            catch 
            { 
                return new RespuestaModel { fiCodigo = -1, fcMensaje = "Error al eliminar en Plataforma" }; 
            }
        }
    }
}
