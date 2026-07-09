using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.DashBoard
{
    public class DashboardPrincipalModel
    {
        public int fiActivos { get; set; }
        public int fiActivos1d { get; set; }
        public int fiActivos7d { get; set; }
        public int fiActivos30d { get; set; }
    }

    // Grafica: incidentes activos por estado (dona)
    public class DashboardPorEstadoModel
    {
        public int fiIDEstado { get; set; }
        public string fcNombreEstado { get; set; }
        public string fcClasseColor { get; set; }
        public int fiTotal { get; set; }
    }

    // Grafica: incidentes activos por prioridad (barras)
    public class DashboardPorPrioridadModel
    {
        public int fiIDPrioridad { get; set; }
        public string fcNombrePrioridad { get; set; }
        public int fiTotal { get; set; }
    }

    // Grafica: incidentes activos por area (barras)
    public class DashboardPorAreaModel
    {
        public int fiIdArea { get; set; }
        public string fcNombreArea { get; set; }
        public int fiTotal { get; set; }
    }

    // Grafica: tendencia de creados ultimos 30 dias (linea)
    public class DashboardTendenciaModel
    {
        public DateTime fdFecha { get; set; }
        public string fcFechaLabel { get; set; }
        public int fiTotal { get; set; }
    }


    /////////////////////////////////////////////
    ///

    // Comparativo: pendientes por rango de fecha y estado
    public class DashboardPorFechaEstadoModel
    {
        public string? fcRango { get; set; }
        public int fiOrden { get; set; }
        public string? fcNombreEstado { get; set; }
        public int fiTotal { get; set; }
    }

    // Comparativo: pendientes por rango de fecha y prioridad
    public class DashboardPorFechaPrioridadModel
    {
        public string? fcRango { get; set; }
        public int fiOrden { get; set; }
        public string? fcNombrePrioridad { get; set; }
        public int fiNivelOrden { get; set; }
        public int fiTotal { get; set; }
    }

    // Comparativo: pendientes por region con desglose
    public class DashboardPorRegionModel
    {
        public int fiIDRegion { get; set; }
        public string? fcNombreRegion { get; set; }
        public int fiMenos24h { get; set; }
        public int fi1a3Dias { get; set; }
        public int fi1Semana { get; set; }
        public int fiMas1Semana { get; set; }
        public int fiMas1Mes { get; set; }
        public int fiTotal { get; set; }
    }

    // Comparativo: pendientes por area asignada y estado
    public class DashboardPorAreaEstadoModel
    {
        public int fiIdArea { get; set; }
        public string? fcNombreArea { get; set; }
        public string? fcNombreEstado { get; set; }
        public int fiTotal { get; set; }
    }

    // Catalogo de paises para el filtro del dashboard
    public class DashboardPaisModel
    {
        public int fiIDPais { get; set; }
        public string? fcNombrePais { get; set; }
    }



}
