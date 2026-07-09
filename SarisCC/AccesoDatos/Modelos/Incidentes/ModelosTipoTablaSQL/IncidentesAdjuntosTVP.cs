using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes.ModelosTipoTablaSQL
{
    public class IncidentesAdjuntosTVP
    {
        public int fiIDIncidente { get; set; }
        public string? fcNombreArchivo { get; set; }
        public string? fcTipoArchivo { get; set; }
        //public string? fcRutaArchivo { get; set; }
        public string? fcDescripcion { get; set; }
    }
}
