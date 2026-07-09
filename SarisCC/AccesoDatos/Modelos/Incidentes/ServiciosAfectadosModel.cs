using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SarisCC.AccesoDatos.Modelos.Incidentes
{
    public class ServiciosAfectadosModel
    {
        public int fiIDServicioAfectado { get; set; }
        public string fcNombreServicio { get; set; }
        public string fcDescripcion { get; set; }
        public bool fbActivo { get; set; }
        public int fiIdUsuarioCreador { get; set; }
        public string fcUsuarioCreador { get; set; }
        public DateTime fdFechaCreacion { get; set; }
        public int fiIdUsuarioModificador { get; set; }
        public string fcUsuarioModificador { get; set; }
        public DateTime fdFechaModificacion { get; set; }

        // Nuevo campo solo para marcar seleccionados
        public bool fbChequeado { get; set; }
    }
}
