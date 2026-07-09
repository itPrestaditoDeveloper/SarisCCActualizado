using SarisCC.AccesoDatos.Modelos.Administracion;
using SarisCC.AccesoDatos.Modelos.DashBoard;
using SarisCC.AccesoDatos.Repositorio.Administracion;
using SarisCC.AccesoDatos.Repositorio.DashBoard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.Programacion.Servicios.DashBoard
{
    public class DashBoardService
    {
        private readonly DashBoardPrincipalRepository _reporteria;
        public DashBoardService(DashBoardPrincipalRepository reporteria)
        {
            _reporteria = reporteria;
        }

        public async Task<DashboardPrincipalModel> DashBoardPrincipal(int? idPais = null)
        {
            try { return await _reporteria.DashBoardPrincipalAsync(idPais); }
            catch { return new DashboardPrincipalModel(); }
        }

        public async Task<IEnumerable<DashboardPorEstadoModel>> PorEstado(int? idPais = null)
        {
            try { return await _reporteria.PorEstadoAsync(idPais); }
            catch { return Array.Empty<DashboardPorEstadoModel>(); }
        }

        public async Task<IEnumerable<DashboardPorPrioridadModel>> PorPrioridad(int? idPais = null)
        {
            try { return await _reporteria.PorPrioridadAsync(idPais); }
            catch { return Array.Empty<DashboardPorPrioridadModel>(); }
        }

        public async Task<IEnumerable<DashboardPorAreaModel>> PorArea(int? idPais = null)
        {
            try { return await _reporteria.PorAreaAsync(idPais); }
            catch { return Array.Empty<DashboardPorAreaModel>(); }
        }

        public async Task<IEnumerable<DashboardTendenciaModel>> Tendencia30d(int? idPais = null)
        {
            try { return await _reporteria.Tendencia30dAsync(idPais); }
            catch { return Array.Empty<DashboardTendenciaModel>(); }
        }

        public async Task<IEnumerable<DashboardPorFechaEstadoModel>> PorFechaEstado(int? idPais = null)
        {
            try { return await _reporteria.PorFechaEstadoAsync(idPais); }
            catch { return Array.Empty<DashboardPorFechaEstadoModel>(); }
        }

        public async Task<IEnumerable<DashboardPorFechaPrioridadModel>> PorFechaPrioridad(int? idPais = null)
        {
            try { return await _reporteria.PorFechaPrioridadAsync(idPais); }
            catch { return Array.Empty<DashboardPorFechaPrioridadModel>(); }
        }

        public async Task<IEnumerable<DashboardPorRegionModel>> PorRegion(int? idPais = null)
        {
            try { return await _reporteria.PorRegionAsync(idPais); }
            catch { return Array.Empty<DashboardPorRegionModel>(); }
        }

        public async Task<IEnumerable<DashboardPorAreaEstadoModel>> PorAreaEstado(int? idPais = null)
        {
            try { return await _reporteria.PorAreaEstadoAsync(idPais); }
            catch { return Array.Empty<DashboardPorAreaEstadoModel>(); }
        }

        public async Task<IEnumerable<DashboardPaisModel>> PaisesActivos()
        {
            try { return await _reporteria.PaisesActivosAsync(); }
            catch { return Array.Empty<DashboardPaisModel>(); }
        }


    }
}
