using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes.ModelosTipoTablaSQL
{
    public class IncidenteMaestroTVP
    {
        public string? fcTituloIncidente { get; set; }
        public string? fcDescripcionIncidente { get; set; }
        public int? fiIDIncidentePadre { get; set; }
        public int? fiIDEstado { get; set; }
        public int? fiMotivoEstado { get; set; }
        public int? fiIDCategoria { get; set; }
        public int? fiIDTipoIncidente { get; set; }
        public int? fiIDImpacto { get; set; }
        public int? fiIDUrgencia { get; set; }
        public int? fiIDPrioridad { get; set; }
        public int? fiIDPlataforma { get; set; }
        public int? fiIDAreaAsignada { get; set; }
        public int? fiIDAreaSolicitante { get; set; }
        public int? fiIDUsuarioSolicitante { get; set; }
        public int? fiIDUsuarioAsignado { get; set; }
        public DateTime? fdFechaIncidente { get; set; }
        public DateTime? fdFechaSolucion { get; set; }
        public DateTime? fdFechadeCierre { get; set; }
        public int? fiCategoriaResolucion { get; set; }
        public int? fiSubCategoriaResolucion { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public DateTime? fdFechaAlarmaDeteccion { get; set; }
    }
}
