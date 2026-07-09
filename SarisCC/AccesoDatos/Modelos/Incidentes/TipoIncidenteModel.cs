using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes
{
    public class TipoIncidenteModel
    {
        public int fiIDTipoIncidente { get; set; }
        public string fcNombreTipo { get; set; }
        public string fcDescripcion { get; set; }
        public int fiIDCategoria { get; set; }
        public string fcNombreCategoria { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string fcUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }
    }
}
